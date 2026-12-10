"""Finds the benchmarks and runs them for each model, with repeats, measurements and resume.

A benchmark is a folder benchmarks/<name>/ with a bench.py that defines:

    NAME = "Short title"
    DESCRIPTION = "One line: what it measures."
    def run(ctx) -> dict:      # ctx: Context below
        return {"score": 0-100, "summary": "one line", "details": {...anything JSON...},
                # optional, for the fail-rate measurements:
                "passed": True/False, "first_try": True/False, "attempts": 1}
    def validate(ctx) -> list[str]:   # optional: problems found in the benchmark's own reference data

Raise an exception if the benchmark itself breaks: that's recorded as an error, not a score.

Every model call made through ctx.chat or ctx.run_agent is recorded (calls.jsonl), and the machine
is sampled every second while the benchmark runs (system.jsonl).
"""
import importlib.util
import json
import time
import traceback
from dataclasses import dataclass, field
from datetime import datetime
from pathlib import Path

from . import agent, hardware, metrics, recorder, sampler
from .config import ROOT, RUNS, Config
from .ollama import Ollama, OllamaError
from .proxy import Proxy


@dataclass
class Context:
    cfg: Config
    ollama: Ollama
    model: str
    out_dir: Path                       # this repeat's folder; save anything here
    repeat: int = 1
    events: list = field(default_factory=list)

    def log(self, msg: str) -> None:
        line = f"{datetime.now():%H:%M:%S} [{self.model}] {msg}"
        print(line, flush=True)
        self.events.append(line)

    def chat(self, messages: list[dict], tools: list | None = None, **options) -> dict:
        """A direct (no agent) chat call, recorded. Returns Ollama's native reply:
        reply["message"]["content"], ["thinking"], ["tool_calls"], plus the timing fields."""
        options.setdefault("num_ctx", self.cfg.context)       # same context as the agent's calls
        timer = recorder.CallTimer("direct", self.model)
        content, thinking, calls, last = [], [], [], {}
        try:
            for piece in self.ollama.chat_stream(self.model, messages, tools, **options):
                msg = piece.get("message") or {}
                if msg.get("thinking"):
                    thinking.append(msg["thinking"])
                    timer.thinking()
                if msg.get("content"):
                    content.append(msg["content"])
                    timer.answer()
                if msg.get("tool_calls"):
                    calls += msg["tool_calls"]
                    timer.answer(tool_calls=len(msg["tool_calls"]))
                if piece.get("done"):
                    last = piece
        except OllamaError as e:
            timer.finish(error=str(e))
            raise
        ns = lambda k: last.get(k) or 0
        timer.finish(
            prompt_tokens=last.get("prompt_eval_count"), completion_tokens=last.get("eval_count"),
            prompt_ms=round(ns("prompt_eval_duration") / 1e6), predicted_ms=round(ns("eval_duration") / 1e6),
            reading_tps=round(ns("prompt_eval_count") / ns("prompt_eval_duration") * 1e9, 1) if ns("prompt_eval_duration") else None,
            writing_tps=round(ns("eval_count") / ns("eval_duration") * 1e9, 1) if ns("eval_duration") else None,
            load_s=round(ns("load_duration") / 1e9, 2), think_chars=sum(map(len, thinking)),
            finish_reason=last.get("done_reason"), empty=not content and not calls, bad_tool_args=0)
        reply = dict(last)
        reply["message"] = {"role": "assistant", "content": "".join(content),
                            "thinking": "".join(thinking), "tool_calls": calls}
        return reply

    def run_agent(self, task: str, workspace: str = "workspace", log_dir: Path | None = None) -> agent.AgentRun:
        """Runs the OpenHands agent on `task` in out_dir/<workspace>. Put starting files there first.
        Its model calls go through the recording proxy. The task and agent.log go to log_dir
        (default: out_dir)."""
        return agent.run_task(self.cfg, self.model, task, self.out_dir / workspace, log_dir or self.out_dir)


def discover() -> dict[str, object]:
    found = {}
    for path in sorted((ROOT / "benchmarks").glob("*/bench.py")):
        spec = importlib.util.spec_from_file_location(f"benchmarks.{path.parent.name}", path)
        module = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(module)
        found[path.parent.name] = module
    return found


def model_dir(model: str) -> str:
    return model.replace("/", "_").replace(":", "_")


# ------------------------------------------------------------------ fair start for each model

def _free_gpu(ollama: Ollama, log) -> None:
    """Unloads every model and waits (up to 60 s) for Ollama to report nothing loaded."""
    for m in ollama.loaded():
        ollama.unload(m["name"])
    for _ in range(60):
        if not ollama.loaded():
            return
        time.sleep(1)
    log("warning: a model is still loaded after 60 s")


def _warm_up(ctx: Context) -> dict:
    """Loads the model once before measuring, so loading doesn't count against the first task."""
    start = time.monotonic()
    reply = ctx.ollama.chat(ctx.model, [{"role": "user", "content": "Reply with OK."}],
                            num_ctx=ctx.cfg.context, num_predict=16)
    return {"load_s": round((reply.get("load_duration") or 0) / 1e9, 1),
            "warmup_s": round(time.monotonic() - start, 1)}


# ------------------------------------------------------------------ one repeat of one benchmark

def _run_one(cfg: Config, ollama: Ollama, module, model: str, repeat: int, out_dir: Path) -> dict:
    out_dir.mkdir(parents=True, exist_ok=True)
    for name in ("calls.jsonl", "system.jsonl"):             # a resumed repeat starts clean
        (out_dir / name).unlink(missing_ok=True)
    ctx = Context(cfg, ollama, model, out_dir, repeat)
    before = sampler.snapshot(cfg.ollama_url)
    busy = before["cpu_util"] is not None and before["cpu_util"] > cfg.busy_cpu_percent
    if busy:
        ctx.log(f"warning: machine busy before start ({before['cpu_util']}% CPU)")
    ctx.log(f"{module.NAME} [{repeat}]: started")
    hw_now = hardware.info()
    recorder.set_target(out_dir / "calls.jsonl")
    start = time.monotonic()
    try:
        with sampler.Sampler(cfg.ollama_url, out_dir / "system.jsonl"):
            result = module.run(ctx)
        result.setdefault("details", {})
        ctx.log(f"{module.NAME} [{repeat}]: {result['summary']} (score {result['score']})")
    except Exception as e:
        result = {"score": None, "summary": f"error: {e}", "details": {}, "error": traceback.format_exc()}
        ctx.log(f"{module.NAME} [{repeat}]: ERROR {e}")
    finally:
        recorder.set_target(None)
    result.update(model=model, title=module.NAME, repeat=repeat,
                  minutes=round((time.monotonic() - start) / 60, 1), hardware=hw_now,
                  before_start=before, busy_warning=busy,
                  metrics=metrics.summarize(out_dir, cfg.context))
    (out_dir / "result.json").write_text(json.dumps(result, indent=2))
    (out_dir / "events.log").write_text("\n".join(ctx.events) + "\n")
    return result


# ------------------------------------------------------------------ the whole run

def start(cfg: Config, benchmarks: list[str] | None, repeats: int | None) -> Path:
    available = discover()
    chosen = benchmarks or list(available)
    unknown = [b for b in chosen if b not in available]
    if unknown:
        raise SystemExit(f"Unknown benchmark(s): {', '.join(unknown)}. Available: {', '.join(available)}")
    ollama = Ollama(cfg.ollama_url)
    run_id = datetime.now().strftime("%Y%m%d-%H%M%S")
    run_dir = RUNS / run_id
    run_dir.mkdir(parents=True)
    plan = {b: repeats or cfg.repeats_for(b) for b in chosen}
    (run_dir / "run.json").write_text(json.dumps({
        "run_id": run_id, "hardware": hardware.info(), "ollama_version": ollama.version(),
        "context": cfg.context, "agent_image": cfg.agent_image, "models": cfg.models,
        "benchmarks": chosen, "repeats": plan, "early_stop_margin": cfg.early_stop_margin}, indent=2))
    return execute(cfg, run_dir)


def latest_run() -> Path | None:
    runs = sorted(p.parent for p in RUNS.glob("*/run.json"))
    return runs[-1] if runs else None


def _pause(units: list[str]) -> list[str]:
    """Stops the given systemd --user units for the run (e.g. a timer that would load another model)."""
    import subprocess
    stopped = []
    for unit in units:
        active = subprocess.run(["systemctl", "--user", "is-active", "--quiet", unit]).returncode == 0
        if active and subprocess.run(["systemctl", "--user", "stop", unit]).returncode == 0:
            stopped.append(unit)
            print(f"paused {unit} (it comes back on when the run ends)", flush=True)
    return stopped


def _resume_units(units: list[str]) -> None:
    import subprocess
    for unit in units:
        subprocess.run(["systemctl", "--user", "start", unit])
        print(f"{unit} is back on", flush=True)


def execute(cfg: Config, run_dir: Path) -> Path:
    paused = _pause(cfg.pause_units or [])
    try:
        return _execute(cfg, run_dir)
    finally:
        _resume_units(paused)


def _execute(cfg: Config, run_dir: Path) -> Path:
    """Runs (or resumes) everything in run_dir/run.json; repeats that have a result.json are skipped."""
    info = json.loads((run_dir / "run.json").read_text())
    available = discover()
    cfg.models = info["models"]
    ollama = Ollama(cfg.ollama_url)
    plan: dict[str, int] = info["repeats"]
    total = len(cfg.models) * sum(plan.values())
    done_paths = list(run_dir.glob("*/*/r*/result.json"))
    done, durations = len(done_paths), []
    print(f"Run {info['run_id']}: {len(cfg.models)} model(s), {len(plan)} benchmark(s), "
          f"{total} repeat(s) in all" + (f", {done} already done" if done else "") + "\n", flush=True)

    with Proxy(cfg.ollama_url, cfg.proxy_port):
        for model in cfg.models:
            warm = None
            for name, count in plan.items():
                module = available[name]
                bench_dir = run_dir / model_dir(model) / name
                results = []
                ready, why = module.available(cfg) if hasattr(module, "available") else (True, "")
                if not ready:                         # e.g. Unity without a login: skipped, not 0
                    print(f"{datetime.now():%H:%M:%S} [{model}] {module.NAME}: skipped ({why})", flush=True)
                    bench_dir.mkdir(parents=True, exist_ok=True)
                    (bench_dir / "skipped.json").write_text(json.dumps(
                        {"model": model, "benchmark": name, "title": module.NAME, "run_id": info["run_id"], "reason": why}))
                    total -= count
                    continue
                for repeat in range(1, count + 1):
                    out_dir = bench_dir / f"r{repeat:03d}"
                    if (out_dir / "result.json").exists():
                        results.append(json.loads((out_dir / "result.json").read_text()))
                        continue
                    if warm is None:                  # first repeat to actually run for this model
                        log = lambda m: print(f"{datetime.now():%H:%M:%S} [{model}] {m}", flush=True)
                        _free_gpu(ollama, log)
                        warm = _warm_up(Context(cfg, ollama, model, bench_dir))
                        (run_dir / model_dir(model)).mkdir(parents=True, exist_ok=True)
                        (run_dir / model_dir(model) / "warmup.json").write_text(json.dumps(warm))
                        log(f"loaded in {warm['load_s']}s")
                    t0 = time.monotonic()
                    results.append(_run_one(cfg, ollama, module, model, repeat, out_dir))
                    durations.append(time.monotonic() - t0)
                    done += 1
                    left = (total - done) * (sum(durations) / len(durations))
                    print(f"           progress {done}/{total}, about {_human(left)} left", flush=True)
                    summary = metrics.combine(results)
                    if (cfg.early_stop_margin and len(results) >= 5 and summary.get("margin") is not None
                            and summary["margin"] < cfg.early_stop_margin):
                        print(f"           {name}: average is stable (±{summary['margin']}), "
                              f"stopping after {len(results)} repeats", flush=True)
                        total -= count - repeat
                        break
                summary = metrics.combine(results)
                summary.update(model=model, benchmark=name, title=module.NAME, run_id=info["run_id"],
                               summaries=[r["summary"] for r in results])
                bench_dir.mkdir(parents=True, exist_ok=True)
                (bench_dir / "summary.json").write_text(json.dumps(summary, indent=2))
            try:
                ollama.unload(model)                  # free memory before the next model
            except OllamaError:
                pass
    return run_dir


def _human(seconds: float) -> str:
    m = int(seconds // 60)
    return f"{m // 60} h {m % 60} min" if m >= 60 else f"{m} min"
