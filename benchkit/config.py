"""Settings from bench.toml, overridable per run with environment variables."""
import os
import tomllib
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
RESULTS = ROOT / "results"
RUNS = RESULTS / "runs"


@dataclass
class Config:
    ollama_url: str
    context: int
    ollama_version: str
    models: list[str]
    agent_image: str
    agent_timeout_min: int
    repeats: int = 1
    early_stop_margin: float = 0
    proxy_port: int = 11500
    busy_cpu_percent: float = 20
    benchmarks: dict = None             # [benchmarks.<name>] tables
    pause_units: list = None            # systemd --user units stopped during a run (bench.local.toml)

    def repeats_for(self, bench: str) -> int:
        return int((self.benchmarks or {}).get(bench, {}).get("repeats", self.repeats))


def _merge(base: dict, extra: dict) -> dict:
    for key, value in extra.items():
        base[key] = _merge(base.get(key, {}), value) if isinstance(value, dict) else value
    return base


def load(path: Path = ROOT / "bench.toml") -> Config:
    data = tomllib.loads(path.read_text())
    local = path.with_name("bench.local.toml")          # this machine's own settings, git-ignored
    if local.exists():
        data = _merge(data, tomllib.loads(local.read_text()))
    o, m, a, r = data["ollama"], data["models"], data["agent"], data.get("run", {})
    models = os.getenv("BENCH_MODELS")
    return Config(
        ollama_url=os.getenv("OLLAMA_URL", o["url"]).rstrip("/"),
        context=int(os.getenv("BENCH_CONTEXT", o["context"])),
        ollama_version=o.get("version", ""),
        models=models.split(",") if models else list(m["names"]),
        agent_image=os.getenv("BENCH_AGENT_IMAGE", a["image"]),
        agent_timeout_min=int(a.get("timeout_min", 30)),
        repeats=int(os.getenv("BENCH_REPEATS", r.get("repeats", 1))),
        early_stop_margin=float(r.get("early_stop_margin", 0)),
        proxy_port=int(os.getenv("BENCH_PROXY_PORT", r.get("proxy_port", 11500))),
        busy_cpu_percent=float(r.get("busy_cpu_percent", 20)),
        benchmarks=data.get("benchmarks", {}),
        pause_units=list(r.get("pause_units", [])),
    )
