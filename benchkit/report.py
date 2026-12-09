"""Builds results/report.md from every run: the newest result per model and benchmark."""
import json
from datetime import datetime

from . import hardware
from .config import RESULTS, RUNS


def build() -> str:
    newest: dict[tuple[str, str], dict] = {}
    runs: dict[str, dict] = {}
    for path in sorted(RUNS.glob("*/*/*/result.json")):      # sorted = oldest run first
        r = json.loads(path.read_text())
        newest[(r["model"], r["benchmark"])] = r
        run_file = RUNS / r["run_id"] / "run.json"
        if r["run_id"] not in runs and run_file.exists():
            runs[r["run_id"]] = json.loads(run_file.read_text())

    lines = ["# Results", "",
             f"_Updated {datetime.now():%Y-%m-%d %H:%M}. Newest result per model and benchmark; "
             "scores are 0-100._", ""]
    if not newest:
        lines.append("No results yet. Run `./bench run`.")
    else:
        models = sorted({m for m, _ in newest})
        benches = sorted({b for _, b in newest})
        titles = {b: next(r["title"] for (_, bb), r in newest.items() if bb == b) for b in benches}
        lines += ["| Model | " + " | ".join(titles[b] for b in benches) + " |",
                  "|---|" + "---|" * len(benches)]
        for m in models:
            cells = []
            for b in benches:
                r = newest.get((m, b))
                cells.append("–" if r is None else ("error" if r["score"] is None else f"{r['score']:g}"))
            lines.append(f"| **{m}** | " + " | ".join(cells) + " |")
        lines += ["", "## Details", ""]
        for (m, b), r in sorted(newest.items()):
            lines.append(f"- **{m}**, {r['title']}: {r['summary']} · run {r['run_id']} · {r['minutes']} min")
        lines += ["", "## Machines", ""]
        for run_id, info in sorted(runs.items()):
            lines.append(f"- run {run_id}: {hardware.summary(info['hardware'])}; "
                         f"Ollama {info['ollama_version']}, context {info['context']}")
    text = "\n".join(lines) + "\n"
    RESULTS.mkdir(exist_ok=True)
    (RESULTS / "report.md").write_text(text)
    return text


# ---------------------------------------------------------------- PDF report per run

def _gb(value) -> str:
    return "?" if value is None else f"{value:g} GB"


def _hardware_rows(hw: dict) -> list[list[str]]:
    rows = [["Machine", hw.get("machine", "?")],
            ["CPU", f"{hw.get('cpu', '?')} ({hw.get('cpu_threads', '?')} threads)"]]
    for g in hw.get("gpus") or []:
        rows.append(["GPU", f"{g['name']}, {g['vram_gb']:g} GB VRAM, driver {g['driver']}"])
    if not hw.get("gpus"):
        rows.append(["GPU", "no NVIDIA GPU found"])
    rows += [["RAM", _gb(hw.get("ram_gb"))], ["OS", hw.get("os", "?")]]
    return rows


def build_pdf(run_dir) -> "Path":
    """reports/<run-id>.pdf: the machine's hardware, the setup, and every result of the run."""
    from pathlib import Path
    from .config import ROOT
    from .pdf import PDF

    run_dir = Path(run_dir)
    info = json.loads((run_dir / "run.json").read_text())
    results = [json.loads(p.read_text()) for p in sorted(run_dir.glob("*/*/result.json"))]
    run_id = info["run_id"]
    when = datetime.strptime(run_id, "%Y%m%d-%H%M%S")
    hw = info["hardware"]

    doc = PDF(f"model-bench report {run_id}")
    doc.heading("model-bench report", 20)
    doc.text(f"Run {run_id}, {when:%Y-%m-%d %H:%M}", 10, grey=True)
    doc.space()

    doc.heading("Hardware")
    doc.table(["", ""], _hardware_rows(hw), [0.18, 0.82])

    doc.heading("Setup")
    doc.table(["", ""], [["Ollama", info.get("ollama_version", "?")],
                         ["Context", f"{info.get('context', '?')} tokens"],
                         ["Agent image", info.get("agent_image", "?")],
                         ["Models", ", ".join(info.get("models", []))],
                         ["Benchmarks", ", ".join(info.get("benchmarks", []))]], [0.18, 0.82])

    doc.heading("Results")
    if not results:
        doc.text("No results (the run stopped before any benchmark finished).")
    else:
        doc.table(["Model", "Benchmark", "Score", "Time", "Summary"],
                  [[r["model"], r["title"], "error" if r["score"] is None else f"{r['score']:g}",
                    f"{r['minutes']:g} min", r["summary"]] for r in results],
                  [0.2, 0.17, 0.08, 0.1, 0.45])

        doc.heading("Hardware at the start of each benchmark")
        doc.text("Free memory when each benchmark started. Less free RAM or VRAM than usual "
                 "(other programs running) makes speed results slower.", 9, grey=True)
        rows = []
        for r in results:
            h = r.get("hardware") or {}
            vram = ", ".join(f"{g['vram_used_gb']:g} of {g['vram_gb']:g} GB"
                             for g in h.get("gpus") or [] if "vram_used_gb" in g) or "?"
            rows.append([r["model"], r["title"], _gb(h.get("ram_available_gb")), vram])
        doc.table(["Model", "Benchmark", "RAM free", "VRAM in use"], rows, [0.3, 0.25, 0.2, 0.25])

        doc.heading("Details")
        for r in results:
            doc.text(f"{r['model']} · {r['title']}", 10.5, bold=True)
            doc.text(r["summary"], 9.5)
            for key, value in (r.get("details") or {}).items():
                if isinstance(value, (str, int, float, bool)) and value != "":
                    doc.text(f"{key}: {str(value)[:300]}", 9, grey=True)
            doc.space(6)

    reports = ROOT / "reports"
    reports.mkdir(exist_ok=True)
    path = reports / f"{run_id}.pdf"
    doc.save(path)
    return path


def build_missing_pdfs() -> list:
    """PDFs for runs that don't have one yet (e.g. a run that was stopped)."""
    from .config import ROOT
    made = []
    for run_json in sorted(RUNS.glob("*/run.json")):
        if not (ROOT / "reports" / f"{run_json.parent.name}.pdf").exists():
            made.append(build_pdf(run_json.parent))
    return made
