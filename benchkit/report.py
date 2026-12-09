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
