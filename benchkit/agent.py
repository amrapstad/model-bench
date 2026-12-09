"""Runs the OpenHands agent container on one task."""
import os
import re
import shutil
import subprocess
import time
from dataclasses import dataclass
from pathlib import Path

from .config import ROOT, Config


@dataclass
class AgentRun:
    exit_code: int        # 0 = the agent finished, 124 = timed out
    seconds: float
    log: str              # everything the agent printed


def container_url(ollama_url: str) -> str:
    """The container reaches a host service through host.docker.internal."""
    return re.sub(r"//(127\.0\.0\.1|localhost|0\.0\.0\.0)", "//host.docker.internal", ollama_url)


def proxy_url(cfg: Config) -> str:
    """The agent talks to the recording proxy (benchkit/proxy.py), which forwards to Ollama."""
    return f"http://host.docker.internal:{cfg.proxy_port}/v1"


def image_exists(image: str) -> bool:
    return subprocess.run(["docker", "image", "inspect", image],
                          capture_output=True).returncode == 0


def build_image(image: str) -> None:
    subprocess.run(["docker", "build", "-t", image, str(ROOT / "agent")], check=True)


def run_task(cfg: Config, model: str, task: str, workspace: Path, log_dir: Path) -> AgentRun:
    """Runs `task` with `model` in `workspace` (mounted at /workspace).

    Both folders must be inside your home folder: Docker Desktop only shares that by default.
    """
    workspace.mkdir(parents=True, exist_ok=True)
    task_dir = log_dir / "task"
    task_dir.mkdir(parents=True, exist_ok=True)
    (task_dir / "task.md").write_text(task)
    name = f"model-bench-agent-{os.getpid()}"
    cmd = ["docker", "run", "--rm", "--name", name,
           "--add-host", "host.docker.internal:host-gateway",
           "--user", f"{os.getuid()}:{os.getgid()}",
           "-e", f"LLM_MODEL=openai/{model}",
           "-e", f"LLM_BASE_URL={proxy_url(cfg)}",
           "-v", f"{workspace.resolve()}:/workspace",
           "-v", f"{task_dir.resolve()}:/task:ro",
           cfg.agent_image]
    start = time.monotonic()
    try:
        proc = subprocess.run(cmd, capture_output=True, text=True,
                              timeout=cfg.agent_timeout_min * 60)
        code, out = proc.returncode, proc.stdout + proc.stderr
    except subprocess.TimeoutExpired as e:
        subprocess.run(["docker", "rm", "-f", name], capture_output=True)
        code = 124
        out = ((e.stdout or b"").decode(errors="replace") if isinstance(e.stdout, bytes) else e.stdout or "")
        out += f"\n[timed out after {cfg.agent_timeout_min} min]"
    (log_dir / "agent.log").write_text(out)
    return AgentRun(code, round(time.monotonic() - start, 1), out)


def docker_ok() -> tuple[bool, str]:
    if not shutil.which("docker"):
        return False, "docker is not installed"
    proc = subprocess.run(["docker", "info", "--format", "{{.ServerVersion}}"],
                          capture_output=True, text=True)
    if proc.returncode != 0:
        return False, "Docker is installed but not running (start Docker / Docker Desktop)"
    return True, f"Docker {proc.stdout.strip()}"
