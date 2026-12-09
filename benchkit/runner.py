"""Finds the benchmarks and runs them for each model.

A benchmark is a folder benchmarks/<name>/ with a bench.py that defines:

    NAME = "Short title"
    DESCRIPTION = "One line: what it measures."
    def run(ctx) -> dict:      # ctx: Context below
        return {"score": 0-100, "summary": "one line", "details": {...anything JSON...}}

Raise an exception if the benchmark itself breaks: that's recorded as an error, not a score.
"""
import importlib.util
import json
import time
import traceback
from dataclasses import dataclass, field
from datetime import datetime
from pathlib import Path

from . import agent, hardware
from .config import ROOT, RUNS, Config
from .ollama import Ollama


@dataclass
class Context:
    cfg: Config
    ollama: Ollama
    model: str
    out_dir: Path                       # this benchmark's folder for this model; save anything here
    events: list = field(default_factory=list)

    def log(self, msg: str) -> None:
        line = f"{datetime.now():%H:%M:%S} [{self.model}] {msg}"
        print(line, flush=True)
        self.events.append(line)

    def run_agent(self, task: str, workspace: str = "workspace") -> agent.AgentRun:
        """Runs the OpenHands agent on `task` in out_dir/<workspace>. Put starting files there first."""
        return agent.run_task(self.cfg, self.model, task, self.out_dir / workspace, self.out_dir)


def discover() -> dict[str, object]:
    found = {}
    for path in sorted((ROOT / "benchmarks").glob("*/bench.py")):
        spec = importlib.util.spec_from_file_location(f"benchmarks.{path.parent.name}", path)
        module = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(module)
        found[path.parent.name] = module
    return found


def run(cfg: Config, benchmarks: list[str] | None = None) -> Path:
    available = discover()
    chosen = benchmarks or list(available)
    unknown = [b for b in chosen if b not in available]
    if unknown:
        raise SystemExit(f"Unknown benchmark(s): {', '.join(unknown)}. Available: {', '.join(available)}")

    ollama = Ollama(cfg.ollama_url)
    run_id = datetime.now().strftime("%Y%m%d-%H%M%S")
    run_dir = RUNS / run_id
    run_dir.mkdir(parents=True)
    (run_dir / "run.json").write_text(json.dumps({
        "run_id": run_id, "hardware": hardware.info(), "ollama_version": ollama.version(),
        "context": cfg.context, "agent_image": cfg.agent_image,
        "models": cfg.models, "benchmarks": chosen}, indent=2))
    print(f"Run {run_id}: {len(cfg.models)} model(s) x {len(chosen)} benchmark(s)\n")

    for model in cfg.models:
        for name in chosen:
            module = available[name]
            out_dir = run_dir / model.replace("/", "_").replace(":", "_") / name
            out_dir.mkdir(parents=True)
            ctx = Context(cfg, ollama, model, out_dir)
            ctx.log(f"{module.NAME}: started")
            hw_now = hardware.info()            # this machine's hardware and free memory right now
            start = time.monotonic()
            try:
                result = module.run(ctx)
                result.setdefault("details", {})
                ctx.log(f"{module.NAME}: {result['summary']} (score {result['score']})")
            except Exception as e:
                result = {"score": None, "summary": f"error: {e}", "details": {},
                          "error": traceback.format_exc()}
                ctx.log(f"{module.NAME}: ERROR {e}")
            result.update(model=model, benchmark=name, title=module.NAME, run_id=run_id,
                          minutes=round((time.monotonic() - start) / 60, 1), hardware=hw_now)
            (out_dir / "result.json").write_text(json.dumps(result, indent=2))
            (out_dir / "events.log").write_text("\n".join(ctx.events) + "\n")
        try:
            ollama.unload(model)            # free memory before the next model loads
        except Exception:
            pass
    return run_dir
