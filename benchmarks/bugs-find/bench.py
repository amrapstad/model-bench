"""Finding bugs by reading code (direct call, no agent), like a code review.

10 game-style C# files: 7 contain 12 planted bugs between them, 3 are clean. The model sees one file
at a time with line numbers and answers in JSON: line, type, one-sentence explanation per bug. A
reported line within 2 lines of a planted bug finds it; the type is recorded but not required.
Several reports on one bug count once; every other report is a false alarm.

Score: F1 over all files (recall and precision together), 0-100, so flagging everything doesn't pay.
Unparseable JSON gets one repair round.
"""
import json
import re
from pathlib import Path

from benchkit import csharp
from benchkit.config import ROOT

HERE = Path(__file__).parent
FILES = HERE / "files"
TESTS = HERE / "tests"
NAME = "Bugs: find"
DESCRIPTION = "Reads 10 C# game files (7 with 12 planted bugs, 3 clean) and reports bugs as JSON; F1 score."
TOLERANCE = 2


def answers() -> dict:
    return json.loads((HERE / "answers.json").read_text())


def bug_lines(text: str, bug: dict) -> list[int]:
    lines = text.splitlines()
    return [i + 1 for i, line in enumerate(lines) for s in bug["snippets"] if s in line]


def prompt(name: str, text: str, types: dict) -> str:
    numbered = "\n".join(f"{i + 1:4} | {line}" for i, line in enumerate(text.splitlines()))
    kinds = "\n".join(f"- `{k}`: {v}" for k, v in types.items())
    return f"""Review this C# file from a game for bugs, like a careful code reviewer.

Report only real bugs: code that does the wrong thing at run time, compared with what its names and comments
say it should do. Do not report style, naming, missing features or possible improvements. Some files have no
bugs at all; then report none. Files that use `UnityEngine` are Unity scripts.

Answer with one JSON object and nothing else:
{{"bugs": [{{"line": <line number>, "type": "<type>", "explanation": "<one sentence>"}}]}}
Use `{{"bugs": []}}` when there are none. `line` is the number shown at the start of the line with the bug.
`type` is one of:
{kinds}

File `{name}`:
```
{numbered}
```"""


def parse(reply: str) -> list[dict] | None:
    text = reply.strip()
    m = re.search(r"```(?:json)?\s*(.*?)```", text, re.S)
    if m:
        text = m.group(1)
    start, end = text.find("{"), text.rfind("}")
    if start < 0 or end < start:
        return None
    try:
        data = json.loads(text[start:end + 1])
    except json.JSONDecodeError:
        return None
    bugs = data.get("bugs") if isinstance(data, dict) else None
    if not isinstance(bugs, list):
        return None
    out = []
    for b in bugs:
        if isinstance(b, dict):
            try:
                line = int(b.get("line"))
            except (TypeError, ValueError):
                continue
            out.append({"line": line, "type": str(b.get("type", "")), "explanation": str(b.get("explanation", ""))})
    return out


def match(reports: list[dict], planted: list[dict], text: str) -> dict:
    """Pairs reports with planted bugs. Returns found (bug indexes), false alarms and duplicates."""
    lines = [bug_lines(text, b) for b in planted]
    found: dict[int, dict] = {}
    false_alarms, duplicates = [], 0
    for r in reports:
        near = [i for i, ls in enumerate(lines) if any(abs(r["line"] - l) <= TOLERANCE for l in ls)]
        new = [i for i in near if i not in found]
        if new:
            best = min(new, key=lambda i: min(abs(r["line"] - l) for l in lines[i]))
            found[best] = r
        elif near:
            duplicates += 1
        else:
            false_alarms.append(r)
    return {"found": found, "false_alarms": false_alarms, "duplicates": duplicates}


def run(ctx) -> dict:
    key = answers()
    types = key["types"]
    tp = fp = fn = 0
    per_file, by_type = [], {}
    replies = ctx.out_dir / "replies"
    replies.mkdir(exist_ok=True)
    for name, planted in key["files"].items():
        text = (FILES / name).read_text()
        messages = [{"role": "user", "content": prompt(name, text, types)}]
        reports, repaired = None, False
        for attempt in (1, 2):
            reply = ctx.chat(messages)["message"]["content"]
            (replies / f"{Path(name).stem}-{attempt}.md").write_text(reply)
            reports = parse(reply)
            if reports is not None:
                break
            repaired = True
            messages += [{"role": "assistant", "content": reply},
                         {"role": "user", "content": 'That was not valid JSON. Reply with only the JSON object '
                                                     '{"bugs": [...]} described above.'}]
        if reports is None:
            reports = []
        m = match(reports, planted, text)
        f_tp, f_fp = len(m["found"]), len(m["false_alarms"])
        f_fn = len(planted) - f_tp
        tp, fp, fn = tp + f_tp, fp + f_fp, fn + f_fn
        for i, b in enumerate(planted):
            t = by_type.setdefault(b["type"], {"found": 0, "total": 0, "type_named": 0})
            t["total"] += 1
            if i in m["found"]:
                t["found"] += 1
                t["type_named"] += m["found"][i]["type"] == b["type"]
        per_file.append({"file": name, "planted": len(planted), "found": f_tp, "false_alarms": f_fp,
                         "duplicates": m["duplicates"], "clean": not planted, "parsed": reports is not None,
                         "repaired": repaired, "reports": reports})
        ctx.log(f"{name}: found {f_tp}/{len(planted)}, false alarms {f_fp}")
    precision = tp / (tp + fp) if tp + fp else 0.0
    recall = tp / (tp + fn) if tp + fn else 0.0
    f1 = 2 * precision * recall / (precision + recall) if precision + recall else 0.0
    clean_alarms = sum(f["false_alarms"] for f in per_file if f["clean"])
    total = tp + fn
    return {
        "score": round(100 * f1, 1),
        "summary": f"found {tp}/{total} bugs, {fp} false alarms (precision {precision:.0%}, recall {recall:.0%})",
        "passed": fn == 0 and fp == 0, "first_try": fn == 0 and fp == 0,
        "pass_rate": round(100 * recall, 1), "first_try_rate": round(100 * recall, 1),
        "details": {
            "found": f"{tp}/{total}", "false_alarms": fp,
            "false_alarm_rate": round(100 * fp / (tp + fp), 1) if tp + fp else 0.0,
            "clean_file_alarms": clean_alarms,
            "precision": round(100 * precision, 1), "recall": round(100 * recall, 1),
            "by_type": "; ".join(f"{k} {v['found']}/{v['total']}" for k, v in sorted(by_type.items())),
            "missed": ", ".join(f"{f['file']}" for f in per_file if f["found"] < f["planted"]) or "none",
        },
        "files": per_file, "by_type": by_type,
    }


# ------------------------------------------------------------------ validate

def _apply(text: str, fixes: list[dict]) -> str:
    for f in fixes:
        if text.count(f["old"]) != 1:
            raise ValueError(f"fix text occurs {text.count(f['old'])} times: {f['old'][:60]!r}")
        text = text.replace(f["old"], f["new"])
    return text


def validate(cfg) -> list[str]:
    """Every snippet is on exactly one line; each testable file's tests pass once all its bugs are
    fixed, and each bug's tests fail while only that bug is left; clean files pass their tests;
    Unity scripts compile against the stubs."""
    problems = []
    key = answers()
    work = ROOT / ".cache" / "validate" / "bugs-find"
    if set(key["files"]) != {p.name for p in FILES.glob("*.cs")}:
        problems.append("answers.json and files/ list different files")
    for name, planted in key["files"].items():
        text = (FILES / name).read_text()
        for b in planted:
            if b["type"] not in key["types"]:
                problems.append(f"{name}: unknown type {b['type']}")
            for s in b["snippets"]:
                if sum(s in line for line in text.splitlines()) != 1:
                    problems.append(f"{name}: snippet not on exactly one line: {s!r}")
        stem = Path(name).stem
        tests = TESTS / f"{stem}Tests.cs"
        if "using UnityEngine" in text:
            g = csharp.grade({name: text, "UnityEngine.cs": (HERE / "unity" / "UnityEngine.cs").read_text()},
                             {"Compiles.cs": "using NUnit.Framework;\nnamespace Game.Tests { public class Compiles { "
                                             "[Test] public void Ok() { Assert.Pass(); } } }"}, work / stem)
            if not g.all_passed:
                problems.append(f"{name}: does not compile against the Unity stubs: {g.feedback(500)}")
            continue
        if not tests.exists():
            problems.append(f"{name}: no tests/{stem}Tests.cs")
            continue
        tests = {tests.name: tests.read_text()}
        try:
            fixed = _apply(text, [f for b in planted for f in b["fix"]])
        except ValueError as e:
            problems.append(f"{name}: {e}")
            continue
        g = csharp.grade({name: fixed}, tests, work / stem / "fixed")
        if not g.all_passed:
            problems.append(f"{name}: {'fixed' if planted else 'clean'} file fails its tests: {g.feedback(800)}")
        for i, b in enumerate(planted):
            only = _apply(text, [f for j, o in enumerate(planted) if j != i for f in o["fix"]])
            g = csharp.grade({name: only}, tests, work / stem / f"bug{i + 1}")
            if not g.compiled:
                problems.append(f"{name}: bug {i + 1} alone does not compile: {g.feedback(500)}")
                continue
            for t in b["tests"]:
                if t not in g.tests:
                    problems.append(f"{name}: test {t} not found")
                elif g.tests[t]["passed"]:
                    problems.append(f"{name}: test {t} passes with bug {i + 1} ({b['type']}) present")
    n_bugs = sum(len(v) for v in key["files"].values())
    n_clean = sum(not v for v in key["files"].values())
    if (len(key["files"]), n_clean) != (10, 3):
        problems.append(f"expected 10 files with 3 clean, got {len(key['files'])} with {n_clean} clean")
    (HERE / "tests.count").write_text(f"{n_bugs}\n")
    return problems
