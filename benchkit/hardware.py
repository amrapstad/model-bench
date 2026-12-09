"""What machine a result was made on. Speed only compares on the same hardware."""
import os
import platform
import shutil
import subprocess


def _run(cmd: list[str]) -> str:
    try:
        return subprocess.run(cmd, capture_output=True, text=True, timeout=10).stdout.strip()
    except (OSError, subprocess.TimeoutExpired):
        return ""


def gpus() -> list[dict]:
    if not shutil.which("nvidia-smi"):
        return []
    out = _run(["nvidia-smi", "--query-gpu=name,memory.total,driver_version",
                "--format=csv,noheader,nounits"])
    result = []
    for line in out.splitlines():
        name, mem, driver = [p.strip() for p in line.split(",")]
        result.append({"name": name, "vram_gb": round(int(mem) / 1024, 1), "driver": driver})
    return result


def ram_gb() -> float:
    try:
        return round(os.sysconf("SC_PAGE_SIZE") * os.sysconf("SC_PHYS_PAGES") / 1024**3, 1)
    except (ValueError, OSError, AttributeError):
        return 0.0


def cpu() -> str:
    if platform.system() == "Linux":
        for line in open("/proc/cpuinfo"):
            if line.startswith("model name"):
                return line.split(":", 1)[1].strip()
    if platform.system() == "Darwin":
        return _run(["sysctl", "-n", "machdep.cpu.brand_string"])
    return platform.processor()


def info() -> dict:
    return {"os": f"{platform.system()} {platform.release()}", "cpu": cpu(),
            "cpu_threads": os.cpu_count(), "ram_gb": ram_gb(), "gpus": gpus()}


def summary(hw: dict) -> str:
    gpu = ", ".join(f"{g['name']} {g['vram_gb']} GB" for g in hw.get("gpus", [])) or "no NVIDIA GPU"
    return f"{gpu}; {hw.get('cpu', '?')}; {hw.get('ram_gb', '?')} GB RAM"
