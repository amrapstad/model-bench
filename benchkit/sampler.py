"""Samples the machine once a second while a benchmark runs: CPU, RAM, the model process's memory,
disk swap, GPU (use, VRAM, power, temperature, PCIe traffic) and Ollama's loaded model.

Linux reads /proc; the GPU numbers need nvidia-smi. Anything unavailable is left out of the samples,
and the summary shows it as "not available".
"""
import json
import os
import shutil
import subprocess
import threading
import time
from pathlib import Path

from .ollama import Ollama, OllamaError


def _cpu_times() -> tuple[int, int] | None:
    try:
        parts = [int(x) for x in open("/proc/stat").readline().split()[1:]]
    except OSError:
        return None
    idle = parts[3] + (parts[4] if len(parts) > 4 else 0)
    return sum(parts), idle


def _meminfo() -> dict:
    out = {}
    try:
        for line in open("/proc/meminfo"):
            key, value = line.split(":", 1)
            out[key] = int(value.split()[0]) * 1024
    except OSError:
        pass
    return out


def _swap_pages() -> tuple[int, int] | None:
    try:
        vals = dict(line.split() for line in open("/proc/vmstat") if line.startswith(("pswpin ", "pswpout ")))
        return int(vals["pswpin"]), int(vals["pswpout"])
    except (OSError, KeyError, ValueError):
        return None


def _model_process_rss() -> int | None:
    """Memory of Ollama's model process (llama-server / ollama runner), in bytes."""
    total, found = 0, False
    for pid in os.listdir("/proc") if os.path.isdir("/proc") else []:
        if not pid.isdigit():
            continue
        try:
            cmd = open(f"/proc/{pid}/cmdline", "rb").read().replace(b"\0", b" ")
            if not (b"llama-server" in cmd or (b"ollama" in cmd and b"runner" in cmd)):
                continue
            for line in open(f"/proc/{pid}/status"):
                if line.startswith("VmRSS:"):
                    total += int(line.split()[1]) * 1024
                    found = True
        except OSError:
            continue
    return total if found else None


class _GpuMonitor:
    """One long-running `nvidia-smi dmon`, so the GPU is read every second without a new process
    each time. Keeps the latest line per GPU."""

    FIELDS = {"pwr": "gpu_power_w", "gtemp": "gpu_temp_c", "sm": "gpu_util", "fb": "vram_used_mb",
              "rxpci": "pcie_rx_mbs", "txpci": "pcie_tx_mbs"}

    def __init__(self):
        self.latest: dict[int, dict] = {}
        self.proc = None
        if shutil.which("nvidia-smi"):
            self.proc = subprocess.Popen(["nvidia-smi", "dmon", "-s", "pumt", "-d", "1"],
                                         stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, text=True)
            threading.Thread(target=self._read, daemon=True).start()

    def _read(self):
        header = []
        for line in self.proc.stdout:
            parts = line.split()
            if line.startswith("# gpu"):
                header = parts[1:]
                continue
            if line.startswith("#") or not header or len(parts) != len(header):
                continue
            row = dict(zip(header, parts))
            sample = {}
            for col, name in self.FIELDS.items():
                try:
                    sample[name] = float(row[col])
                except (KeyError, ValueError):
                    pass
            self.latest[int(row["gpu"])] = sample

    def read(self) -> dict:
        """Sums over GPUs (one GPU on most machines); utilisation and temperature take the max."""
        if not self.latest:
            return {}
        out: dict[str, float] = {}
        for sample in self.latest.values():
            for k, v in sample.items():
                out[k] = max(out.get(k, 0), v) if k in ("gpu_util", "gpu_temp_c") else out.get(k, 0) + v
        return out

    def stop(self):
        if self.proc:
            self.proc.terminate()


class Sampler:
    def __init__(self, ollama_url: str, path: Path, interval: float = 1.0):
        self.ollama = Ollama(ollama_url)
        self.path, self.interval = path, interval
        self._stop = threading.Event()
        self.gpu = _GpuMonitor()
        self.thread = threading.Thread(target=self._loop, daemon=True)
        self.loaded: str | None = None       # model Ollama has loaded, to spot (re)loads

    def __enter__(self):
        try:                                  # what's loaded at the start isn't a reload
            models = self.ollama.loaded()
            self.loaded = models[0]["name"] if models else None
        except OllamaError:
            pass
        self.thread.start()
        return self

    def __exit__(self, *exc):
        self._stop.set()
        self.thread.join(timeout=5)
        self.gpu.stop()

    def _ollama_state(self) -> dict:
        try:
            models = self.ollama.loaded()
        except OllamaError:
            return {}
        if not models:
            name = None
            state = {"ollama_model": None}
        else:
            m = models[0]
            name = m["name"]
            state = {"ollama_model": name, "model_size_gb": round(m.get("size", 0) / 1024**3, 2),
                     "model_vram_gb": round(m.get("size_vram", 0) / 1024**3, 2)}
        if name != self.loaded:
            state["event"] = f"loaded {name}" if name else f"unloaded {self.loaded}"
            self.loaded = name
        return state

    def _loop(self):
        prev_cpu, prev_swap = _cpu_times(), _swap_pages()
        tick = 0
        with self.path.open("a") as fh:
            while not self._stop.wait(self.interval):
                s = {"t": round(time.time(), 2)}
                cpu = _cpu_times()
                if cpu and prev_cpu and cpu[0] > prev_cpu[0]:
                    total, idle = cpu[0] - prev_cpu[0], cpu[1] - prev_cpu[1]
                    s["cpu_util"] = round(100 * (1 - idle / total), 1)
                prev_cpu = cpu
                mem = _meminfo()
                if mem:
                    s["ram_used_gb"] = round((mem["MemTotal"] - mem["MemAvailable"]) / 1024**3, 2)
                    s["ram_available_gb"] = round(mem["MemAvailable"] / 1024**3, 2)
                rss = _model_process_rss()
                if rss is not None:
                    s["model_rss_gb"] = round(rss / 1024**3, 2)
                swap = _swap_pages()
                if swap and prev_swap:
                    s["swap_in_pages"], s["swap_out_pages"] = swap[0] - prev_swap[0], swap[1] - prev_swap[1]
                prev_swap = swap
                s.update(self.gpu.read())
                if tick % 2 == 0:                    # Ollama's state every 2 s is plenty
                    s.update(self._ollama_state())
                tick += 1
                fh.write(json.dumps(s) + "\n")
                fh.flush()


def snapshot(ollama_url: str, seconds: float = 2.0) -> dict:
    """A short sample before a benchmark starts: how busy the machine already is."""
    path = Path(f"/tmp/model-bench-snapshot-{os.getpid()}.jsonl")
    path.unlink(missing_ok=True)
    with Sampler(ollama_url, path, interval=0.5):
        time.sleep(seconds)
    rows = [json.loads(l) for l in path.read_text().splitlines()] if path.exists() else []
    path.unlink(missing_ok=True)
    cpu = [r["cpu_util"] for r in rows if "cpu_util" in r]
    last = rows[-1] if rows else {}
    return {"cpu_util": round(sum(cpu) / len(cpu), 1) if cpu else None,
            "ram_available_gb": last.get("ram_available_gb"),
            "vram_used_mb": last.get("vram_used_mb"), "ollama_model": last.get("ollama_model")}
