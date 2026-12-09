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


def load(path: Path = ROOT / "bench.toml") -> Config:
    data = tomllib.loads(path.read_text())
    o, m, a = data["ollama"], data["models"], data["agent"]
    models = os.getenv("BENCH_MODELS")
    return Config(
        ollama_url=os.getenv("OLLAMA_URL", o["url"]).rstrip("/"),
        context=int(os.getenv("BENCH_CONTEXT", o["context"])),
        ollama_version=o.get("version", ""),
        models=models.split(",") if models else list(m["names"]),
        agent_image=os.getenv("BENCH_AGENT_IMAGE", a["image"]),
        agent_timeout_min=int(a.get("timeout_min", 30)),
    )
