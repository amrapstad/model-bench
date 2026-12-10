"""Checks a machine before a run, so it fails up front with a clear message, not halfway."""
import shutil
import sys

from . import agent, csharp, hardware, tooltask, unity
from .config import ROOT, Config
from .ollama import Ollama, OllamaError

OK, WARN, FAIL = "ok", "warn", "FAIL"
MARK = {OK: "  ok  ", WARN: " warn ", FAIL: " FAIL "}


def check(cfg: Config, context: bool = True) -> list[tuple[str, str, str]]:
    """Returns (status, what, detail) rows. With context=True it loads a model to read its
    context length, which takes from a few seconds to a minute."""
    rows = []
    add = lambda status, what, detail="": rows.append((status, what, detail))

    add(OK if sys.version_info >= (3, 11) else FAIL, "Python",
        f"{sys.version.split()[0]}" + ("" if sys.version_info >= (3, 11) else " (needs 3.11+)"))

    ok, detail = agent.docker_ok()
    add(OK if ok else FAIL, "Docker", detail)

    hw = hardware.info()
    vram = sum(g["vram_gb"] for g in hw["gpus"])
    add(OK if hw["gpus"] else WARN, "GPU",
        hardware.summary(hw) if hw["gpus"] else "no NVIDIA GPU found: models run on the CPU (slow)")

    free_gb = shutil.disk_usage(ROOT).free / 1024**3
    add(OK if free_gb > 60 else WARN, "Disk", f"{free_gb:.0f} GB free"
        + ("" if free_gb > 60 else " (models are 20-40 GB each)"))

    ollama = Ollama(cfg.ollama_url)
    try:
        version = ollama.version()
    except OllamaError as e:
        add(FAIL, "Ollama", f"{e}. Start it, or set OLLAMA_URL (see README)")
        return rows
    if cfg.ollama_version and version != cfg.ollama_version:
        add(WARN, "Ollama", f"{version} at {cfg.ollama_url}; results in this repo used "
            f"{cfg.ollama_version}, so speed may differ")
    else:
        add(OK, "Ollama", f"{version} at {cfg.ollama_url}")

    installed = ollama.installed()
    missing = [m for m in cfg.models if m not in installed]
    add(WARN if missing else OK, "Models",
        f"missing: {', '.join(missing)} (./bench setup pulls them)" if missing
        else f"{len(cfg.models)} ready: {', '.join(cfg.models)}")
    room = hw["ram_gb"] + vram
    for m in cfg.models:
        if m in installed:
            size = installed[m]["size"] / 1024**3
            if size > room - 6:
                add(WARN, "Memory", f"{m} is {size:.0f} GB, close to RAM+VRAM ({room:.0f} GB): "
                    "it may not load or be very slow")

    if ok:
        add(OK if agent.image_exists(cfg.agent_image) else WARN, "Agent image",
            cfg.agent_image + ("" if agent.image_exists(cfg.agent_image)
                               else " not built (./bench setup builds it)"))

    if ok:
        add(OK if csharp.image_exists() else WARN, "C# grader",
            csharp.IMAGE + ("" if csharp.image_exists() else " not built (./bench setup builds it)"))
        add(OK if tooltask.image_exists() else WARN, "Tools image",
            tooltask.IMAGE + ("" if tooltask.image_exists() else " not built (./bench setup builds it)"))
        ready, why = unity.status()
        add(OK if ready else WARN, "Unity", "ready (a seat is taken only while a Unity benchmark runs)" if ready else why)

    if context:
        ready = [m for m in cfg.models if m in installed]
        if not ready:
            add(WARN, "Context", "no model to test with yet")
        else:
            add(*context_check(ollama, cfg, ready[0]))
    return rows


def context_check(ollama: Ollama, cfg: Config, model: str) -> tuple[str, str, str]:
    """Loads `model` the way the agent does (OpenAI endpoint, no context option) and reads the
    context length Ollama gave it. A shorter context than bench.toml makes results incomparable."""
    try:
        ollama.chat_openai(model, "Reply with OK.", max_tokens=8)
        entry = next((m for m in ollama.loaded() if m["name"] == model), None)
    except OllamaError as e:
        return FAIL, "Context", f"couldn't load {model}: {e}"
    got = (entry or {}).get("context_length")
    if got is None:
        return WARN, "Context", "Ollama didn't report the context length; check OLLAMA_CONTEXT_LENGTH"
    if got != cfg.context:
        return FAIL, "Context", (f"{model} loaded with {got}, bench.toml wants {cfg.context}. Set "
                                 f"OLLAMA_CONTEXT_LENGTH={cfg.context} for Ollama (README → Ollama settings)")
    return OK, "Context", f"{got} tokens (tested with {model})"


def print_rows(rows) -> bool:
    for status, what, detail in rows:
        print(f"[{MARK[status]}] {what:<12} {detail}")
    failed = any(s == FAIL for s, _, _ in rows)
    print("\nNot ready: fix the FAIL lines above." if failed else "\nReady.")
    return not failed
