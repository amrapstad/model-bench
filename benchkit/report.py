"""Reports: results/report.md (newest result per model and benchmark, across runs) and
reports/<run-id>.pdf (one run in full: hardware first, then scores and measurements)."""
import json
from datetime import datetime
from pathlib import Path

from . import hardware
from .config import RESULTS, ROOT, RUNS

BLUE, ORANGE, GREEN, GREY = (0.16, 0.38, 0.75), (0.9, 0.45, 0.1), (0.2, 0.6, 0.3), (0.5, 0.5, 0.5)


def _fmt(v, suffix="", digits=1) -> str:
    if v is None:
        return "–"
    if isinstance(v, float):
        v = round(v, digits)
        v = int(v) if v == int(v) else v
    return f"{v}{suffix}"


def _score(s: dict) -> str:
    if s.get("score") is None:
        return "error"
    text = _fmt(s["score"])
    return f"{text} ±{_fmt(s['score_spread'])}" if s.get("repeats", 1) > 1 else text


def _summaries() -> dict[tuple[str, str], dict]:
    newest = {}
    for path in sorted(RUNS.glob("*/*/*/summary.json")):           # oldest run first
        s = json.loads(path.read_text())
        newest[(s["model"], s["benchmark"])] = s
    return newest


PERF_COLUMNS = [("Writing tok/s", "writing_tps", ""), ("Reading tok/s", "reading_tps", ""),
                ("Max context", "context_max", ""), ("Thinking", "think_s", " s"),
                ("Passed 1st try", "passed_first_try", "%"), ("Passed", "passed", "%"),
                ("Time", "minutes", " min"), ("CPU", "cpu_util", "%"), ("GPU", "gpu_util", "%"),
                ("RAM peak", "ram_peak_gb", " GB"), ("VRAM peak", "vram_peak_gb", " GB"),
                ("RAM→VRAM", "pcie_to_gpu_mbs", " MB/s"), ("Reloads", "reloads", "")]


def build() -> str:
    newest = _summaries()
    lines = ["# Results", "",
             f"_Updated {datetime.now():%Y-%m-%d %H:%M}. Newest result per model and benchmark; "
             "scores are 0-100 (± is the spread over repeats). One PDF per run in [reports/](../reports/)._", ""]
    if not newest:
        lines.append("No results yet. Run `./bench run`.")
    else:
        models = sorted({m for m, _ in newest})
        benches = sorted({b for _, b in newest})
        title = {b: next(s["title"] for (_, bb), s in newest.items() if bb == b) for b in benches}
        lines += ["| Model | " + " | ".join(title[b] for b in benches) + " |",
                  "|---|" + "---|" * len(benches)]
        for m in models:
            lines.append(f"| **{m}** | " + " | ".join(
                _score(newest[(m, b)]) if (m, b) in newest else "–" for b in benches) + " |")
        skipped = {}
        for path in sorted(RUNS.glob("*/*/*/skipped.json")):
            k = json.loads(path.read_text())
            if (k["model"], k["benchmark"]) not in newest:
                skipped[k["benchmark"]] = k
        if skipped:
            lines += [""] + [f"_Skipped: {k['title']} ({k['reason']})._" for k in skipped.values()]
        lines += ["", "## Measurements", "", "Averages over the repeats of each benchmark.", ""]
        for b in benches:
            lines += [f"### {title[b]}", "",
                      "| Model | " + " | ".join(c for c, _, _ in PERF_COLUMNS) + " |",
                      "|---|" + "---|" * len(PERF_COLUMNS)]
            for m in models:
                s = newest.get((m, b))
                if s:
                    lines.append(f"| {m} | " + " | ".join(_fmt(s.get(k), u) for _, k, u in PERF_COLUMNS) + " |")
            lines.append("")
        lines += ["## Machines", ""]
        for run_id in sorted({s["run_id"] for s in newest.values()}):
            info = json.loads((RUNS / run_id / "run.json").read_text())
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


def _stat(d: dict | None, key: str = "avg", suffix: str = "") -> str:
    return "not available" if not d else _fmt(d.get(key), suffix)


def _measure_rows(r: dict) -> list[list[str]]:
    c, s = r["metrics"]["calls"], r["metrics"]["system"]
    w, sw, ctx, th, pr = c["writing_tps"], s["swapping"], c["context"], c["thinking"], c["problems"]
    rows = [
        ["Writing speed", f"{_fmt(w.get('overall'))} tok/s overall"
         + (f" (calls: {_fmt(w.get('min'))}–{_fmt(w.get('max'))})" if w.get("min") is not None else "")],
        ["Reading speed", f"{_fmt(c['reading_tps'].get('overall'))} tok/s; first token after "
         f"{_stat(c['first_token_s'], 'avg', ' s')} avg, {_stat(c['first_token_s'], 'max', ' s')} max"],
        ["Context", f"max {_fmt(ctx['max'])} of {ctx['limit']} tokens, avg {_fmt(ctx['avg'])}, "
         f"+{_fmt(ctx['growth_per_call'])} per call; possibly cut off: {ctx['cutoff_warnings']}"],
        ["Model calls", f"{c['calls']} calls, {c['tool_calls']} tool calls"
         + (f" ({c['repeated_tool_calls']} repeated)" if c.get("repeated_tool_calls") else "")
         + f", {c['tokens_written']} tokens written"],
        ["Problems", f"{pr['errors']} errors, {pr['empty_replies']} empty, {pr['bad_tool_calls']} bad tool "
         f"calls, {pr['hit_token_limit']} hit the token limit"],
        ["Thinking", f"{_fmt(th['total_s'])} s in all ({_stat(th['per_call_s'], 'avg', ' s')} per call), "
         f"{_fmt(round(th['share_of_tokens'] * 100))}% of tokens"],
        ["Outcome", ("passed" if r.get("passed") else "failed" if "passed" in r else "–")
         + (f", first try: {'yes' if r.get('first_try') else 'no'}" if "first_try" in r else "")
         + (f", attempts: {r['attempts']}" if "attempts" in r else "") + f", {r['minutes']:g} min"],
        ["CPU", f"{_stat(s['cpu_util'], 'avg', '%')} avg, {_stat(s['cpu_util'], 'max', '%')} peak"],
        ["RAM", f"{_stat(s['ram_used_gb'], 'avg', ' GB')} avg, {_stat(s['ram_used_gb'], 'max', ' GB')} peak; "
         f"model process {_stat(s['model_process_gb'], 'max', ' GB')}"],
        ["GPU", f"{_stat(s['gpu_util'], 'avg', '%')} avg, {_stat(s['gpu_util'], 'max', '%')} peak; VRAM "
         f"{_stat(s['vram_used_gb'], 'max', ' GB')} peak; {_stat(s['gpu_power_w'], 'avg', ' W')} avg, "
         f"{_stat(s['gpu_temp_c'], 'max', ' °C')} max"],
        ["Model split", f"{_fmt(sw['model_in_vram_gb'], ' GB')} in VRAM, {_fmt(sw['model_in_ram_gb'], ' GB')} "
         f"in RAM (of {_fmt(sw['model_size_gb'], ' GB')})"],
        ["RAM↔VRAM traffic", f"to GPU {_stat(sw['pcie_to_gpu_mbs'], 'avg', ' MB/s')} avg "
         f"({_stat(sw['pcie_to_gpu_mbs'], 'max', ' MB/s')} peak), from GPU "
         f"{_stat(sw['pcie_from_gpu_mbs'], 'avg', ' MB/s')} avg"],
        ["Reloads", f"{sw['reloads']} model reload(s) during the benchmark"],
        ["Disk swap", f"{sw['disk_swap_in_mb']:g} MB in, {sw['disk_swap_out_mb']:g} MB out"
         + ("  ← UNRELIABLE: ran out of memory" if s["unreliable"] else "")],
    ]
    return rows


def _load_jsonl(path: Path) -> list[dict]:
    return [json.loads(l) for l in path.read_text().splitlines() if l.strip()] if path.exists() else []


def build_pdf(run_dir) -> Path:
    from .pdf import PDF

    run_dir = Path(run_dir)
    info = json.loads((run_dir / "run.json").read_text())
    run_id = info["run_id"]
    when = datetime.strptime(run_id, "%Y%m%d-%H%M%S")
    summaries = [json.loads(p.read_text()) for p in sorted(run_dir.glob("*/*/summary.json"))]

    doc = PDF(f"model-bench report {run_id}")
    doc.heading("model-bench report", 20)
    doc.text(f"Run {run_id}, {when:%Y-%m-%d %H:%M}", 10, grey=True)
    doc.space()
    doc.heading("Hardware")
    doc.table(["", ""], _hardware_rows(info["hardware"]), [0.18, 0.82])
    doc.heading("Setup")
    repeats = info.get("repeats") or {}
    doc.table(["", ""], [["Ollama", info.get("ollama_version", "?")],
                         ["Context", f"{info.get('context', '?')} tokens"],
                         ["Agent image", info.get("agent_image", "?")],
                         ["Models", ", ".join(info.get("models", []))],
                         ["Benchmarks", ", ".join(f"{b} ×{n}" for b, n in repeats.items())
                          or ", ".join(info.get("benchmarks", []))]], [0.18, 0.82])

    doc.heading("Scores")
    if not summaries:
        doc.text("No results (the run stopped before any benchmark finished).")
    else:
        doc.table(["Model", "Benchmark", "Score", "Repeats", "Passed", "Avg time"],
                  [[s["model"], s["title"], _score(s), str(s["repeats"]), _fmt(s.get("passed"), "%"),
                    _fmt(s.get("minutes"), " min")] for s in summaries],
                  [0.26, 0.24, 0.14, 0.11, 0.11, 0.14])
        doc.heading("Measurements compared")
        doc.table(["Model", "Benchmark", "Write t/s", "Read t/s", "Max ctx", "Think s", "CPU", "GPU", "VRAM"],
                  [[s["model"], s["title"], _fmt(s.get("writing_tps")), _fmt(s.get("reading_tps")),
                    _fmt(s.get("context_max")), _fmt(s.get("think_s")), _fmt(s.get("cpu_util"), "%"),
                    _fmt(s.get("gpu_util"), "%"), _fmt(s.get("vram_peak_gb"), " GB")] for s in summaries],
                  [0.2, 0.18, 0.09, 0.09, 0.09, 0.08, 0.08, 0.08, 0.11], size=8.5)

    for s in summaries:
        bench_dir = run_dir / s["model"].replace("/", "_").replace(":", "_") / s["benchmark"]
        repeats_found = sorted(bench_dir.glob("r*/result.json"))
        if not repeats_found:
            continue
        first = repeats_found[0].parent
        r = json.loads(repeats_found[0].read_text())
        doc.heading(f"{s['model']} · {s['title']}")
        doc.text(f"Score {_score(s)} over {s['repeats']} repeat(s). Measurements below are from repeat 1"
                 + (f"; averages over all repeats are in the tables above." if s["repeats"] > 1 else "."),
                 9, grey=True)
        if "metrics" in r:
            doc.table(["", ""], _measure_rows(r), [0.2, 0.8], size=8.5)
            calls = _load_jsonl(first / "calls.jsonl")
            ctx = [c.get("prompt_tokens") for c in calls if not c.get("error")]
            if len(ctx) > 1:
                doc.chart("Context size per model call (tokens)", [("prompt tokens", ctx, BLUE)],
                          x_label="model call →")
            samples = _load_jsonl(first / "system.jsonl")
            if len(samples) > 2:
                ram_total = (r.get("hardware") or {}).get("ram_gb") or 1
                vram_total = sum(g["vram_gb"] for g in (r.get("hardware") or {}).get("gpus") or []) or 1
                doc.chart("CPU, GPU, RAM and VRAM use over time (%)", [
                    ("CPU", [x.get("cpu_util") for x in samples], BLUE),
                    ("GPU", [x.get("gpu_util") for x in samples], GREEN),
                    ("RAM", [None if x.get("ram_used_gb") is None else 100 * x["ram_used_gb"] / ram_total
                             for x in samples], ORANGE),
                    ("VRAM", [None if x.get("vram_used_mb") is None else 100 * x["vram_used_mb"] / 1024 / vram_total
                              for x in samples], GREY)], unit="%", x_label="seconds →")
        rows = []
        for path in repeats_found:
            rr = json.loads(path.read_text())
            b = rr.get("before_start") or {}
            rows.append([str(rr.get("repeat", "?")), _fmt(rr.get("score")), rr["summary"],
                         _fmt(b.get("cpu_util"), "%"), _gb(b.get("ram_available_gb"))])
        doc.text("Each repeat, with the machine's state when it started:", 9, grey=True)
        doc.table(["#", "Score", "Summary", "CPU before", "RAM free"], rows,
                  [0.06, 0.09, 0.57, 0.13, 0.15], size=8.5)
        details = {k: v for k, v in (r.get("details") or {}).items()
                   if isinstance(v, (str, int, float, bool)) and v != ""}
        if details:
            doc.text("Details (repeat 1):", 9, grey=True)
            for key, value in details.items():
                doc.text(f"{key}: {str(value)[:300]}", 8.5, grey=True)

    reports = ROOT / "reports"
    reports.mkdir(exist_ok=True)
    path = reports / f"{run_id}.pdf"
    doc.save(path)
    return path


def build_missing_pdfs() -> list:
    made = []
    for run_json in sorted(RUNS.glob("*/run.json")):
        if not (ROOT / "reports" / f"{run_json.parent.name}.pdf").exists():
            made.append(build_pdf(run_json.parent))
    return made
