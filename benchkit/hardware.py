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


def _read(path: str) -> str:
    try:
        return open(path).read().strip()
    except OSError:
        return ""


def machine() -> str:
    """The computer's make and model, e.g. 'LENOVO Yoga Pro 9 16IMH9'."""
    if platform.system() == "Linux":
        vendor = _read("/sys/class/dmi/id/sys_vendor")
        # Lenovo puts the readable name in product_version, most others in product_name.
        name = _read("/sys/class/dmi/id/product_version") if vendor.upper() == "LENOVO" else ""
        name = name or _read("/sys/class/dmi/id/product_name")
        bad = {"", "to be filled by o.e.m.", "system product name", "default string", "none"}
        return " ".join(p for p in (vendor, name) if p.lower() not in bad) or "unknown"
    if platform.system() == "Darwin":
        return "Apple " + _run(["sysctl", "-n", "hw.model"])
    return platform.node()


def gpus() -> list[dict]:
    if not shutil.which("nvidia-smi"):
        return []
    out = _run(["nvidia-smi", "--query-gpu=name,memory.total,memory.used,driver_version",
                "--format=csv,noheader,nounits"])
    result = []
    for line in out.splitlines():
        name, total, used, driver = [p.strip() for p in line.split(",")]
        result.append({"name": name, "vram_gb": round(int(total) / 1024, 1),
                       "vram_used_gb": round(int(used) / 1024, 1), "driver": driver})
    return result


def ram_gb() -> float:
    try:
        return round(os.sysconf("SC_PAGE_SIZE") * os.sysconf("SC_PHYS_PAGES") / 1024**3, 1)
    except (ValueError, OSError, AttributeError):
        return 0.0


def ram_available_gb() -> float | None:
    """RAM free for programs right now (Linux). Low values explain slow runs."""
    for line in _read("/proc/meminfo").splitlines():
        if line.startswith("MemAvailable:"):
            return round(int(line.split()[1]) / 1024**2, 1)
    return None


def cpu() -> str:
    if platform.system() == "Linux":
        for line in open("/proc/cpuinfo"):
            if line.startswith("model name"):
                return line.split(":", 1)[1].strip()
    if platform.system() == "Darwin":
        return _run(["sysctl", "-n", "machdep.cpu.brand_string"])
    return platform.processor()


def info() -> dict:
    """Specs plus a snapshot of free memory at this moment."""
    return {"machine": machine(), "os": f"{platform.system()} {platform.release()}",
            "cpu": cpu(), "cpu_threads": os.cpu_count(), "ram_gb": ram_gb(),
            "ram_available_gb": ram_available_gb(), "gpus": gpus()}


def summary(hw: dict) -> str:
    gpu = ", ".join(f"{g['name']} {g['vram_gb']} GB" for g in hw.get("gpus", [])) or "no NVIDIA GPU"
    return f"{hw.get('machine', '?')}: {gpu}; {hw.get('cpu', '?')}; {hw.get('ram_gb', '?')} GB RAM"
