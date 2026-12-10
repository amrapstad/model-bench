"""Fixing a planted bug in the systems-hard game codebase, done by the OpenHands agent.

Each task plants one bug (bug.json: text replacements in src/) and gives the agent either a failing
test with its output (easy) or a user's bug report with symptoms only (hard). The agent must write a
regression test that reproduces the bug and fix the code. It can't run anything; after each session
the benchmark grades the code and sends the problems back, with up to 2 retries.

Task folder:
    task.toml        title
    bug.json         [{"file": "src/...", "old": "...", "new": "..."}]: applied to plant the bug
    failing-test.cs  (easy) the test shown to the agent; also graded as a hidden test
    failing-output.txt  (easy, written by ./bench validate) what that test prints on the buggy code
    report.md        (hard) the bug report
    hidden/*.cs      hidden tests for this bug
    reference-test.cs  a real regression test, used by validate to prove the task can score 100

Score per task, 0-100 (minus 10% per retry, at most half off; changing an existing test file = 0):
    hidden share x (50 bug fixed + 20 existing tests still pass + 10 focused fix)
    + 20 regression test is real: it builds, fails on the buggy code and passes on the fixed code
The hidden share multiplies the rest so an untouched workspace scores 0. A fix is focused when it
changes at most 2 x (lines of the reference fix) + 4 lines; beyond that the 10 shrink in proportion.
"""
import difflib
import json
import shutil
import tomllib
from pathlib import Path

from . import csharp
from .systemtask import _base_name, _grade_hidden, prepare, snapshot, test_names

HEADER = """You are working in a C# project in the current folder: a small text game about climbing a tower.

- `src/` is the game library: project `Game.Core`, namespace `Game.Core`. `README.md` describes the game.
- `tests/` is the NUnit 3 test project `Game.Tests`, which references `Game.Core`.
- The code is built as C# 9 on .NET 8 with implicit usings and nullable reference types off, so every file needs its own `using` lines (`using System;`, `using System.Collections.Generic;`, `using System.Linq;`, `using Game.Core;` ...). Only the .NET base library and NUnit are available.
- You cannot compile or run anything here (no .NET SDK is installed). When you finish, the code and the tests are built and run, together with hidden tests for this bug.

Your job is to fix one bug, the way a careful developer would:
1. Find the cause. Read the code involved; the cause may be in a different place from where the problem shows.
2. Write a regression test as a NEW file in `tests/` (namespace `Game.Tests`) that reproduces the bug: it must fail on the code as it is now and pass once the bug is fixed. Each test file must stand on its own.
3. Fix the bug in `src/` with a focused change. Do not rewrite code that is not part of the bug, and keep the public API as it is.
Do not change or delete test files that already exist.
"""


def load(task: Path) -> dict:
    meta = tomllib.loads((task / "task.toml").read_text())
    easy = (task / "failing-test.cs").exists()
    hidden = sorted((task / "hidden").glob("*.cs")) + ([task / "failing-test.cs"] if easy else [])
    if easy:
        out = task / "failing-output.txt"
        issue = ("# The bug\n\nThis test fails on the current code:\n\n```csharp\n"
                 + (task / "failing-test.cs").read_text().strip() + "\n```\n\nOutput:\n\n```\n"
                 + (out.read_text().strip() if out.exists() else "(run ./bench validate first)") + "\n```\n\n"
                 "The test is correct: the bug is in `src/`. The test is not in `tests/`; your own regression "
                 "test may be based on it.\n")
    else:
        issue = ("# The bug report\n\nA player sent this report. It describes what they saw, not the cause.\n\n"
                 + "\n".join("> " + line if line else ">" for line in (task / "report.md").read_text().strip().splitlines())
                 + "\n")
    return {"name": task.name, "title": meta.get("title", task.name), "easy": easy, "hidden": hidden,
            "bug": json.loads((task / "bug.json").read_text()), "issue": issue}


def task_dirs(root: Path) -> list[Path]:
    return sorted(p for p in root.iterdir() if (p / "task.toml").exists())


def plant(ws: Path, bug: list[dict]) -> None:
    for b in bug:
        path = ws / b["file"]
        text = path.read_text()
        if text.count(b["old"]) != 1:
            raise ValueError(f"{b['file']}: bug text occurs {text.count(b['old'])} times")
        path.write_text(text.replace(b["old"], b["new"]))


def changed_lines(a: Path, b: Path) -> int:
    """Lines added or removed between two src/ folders (.cs files only)."""
    files = {p.relative_to(a) for p in a.rglob("*.cs")} | {p.relative_to(b) for p in b.rglob("*.cs")}
    total = 0
    for rel in files:
        x = (a / rel).read_text().splitlines() if (a / rel).exists() else []
        y = (b / rel).read_text().splitlines() if (b / rel).exists() else []
        total += sum(1 for line in difflib.unified_diff(x, y, lineterm="", n=0)
                     if line[:1] in "+-" and not line.startswith(("+++", "---")))
    return total


def grade(ws: Path, buggy_src: Path, base_snapshot: dict, existing_tests: Path, hidden: list[Path],
          ref_lines: int, work: Path) -> dict:
    hidden_names = test_names(hidden)
    g = _grade_hidden(ws, existing_tests, hidden, work)
    h_pass = sum(1 for k, t in g.tests.items() if _base_name(k) in hidden_names and t["passed"])
    h_total = len(hidden_names)
    e_tests = {k: t for k, t in g.tests.items() if _base_name(k) not in hidden_names}
    e_pass = sum(t["passed"] for t in e_tests.values())
    e_total = len(test_names(existing_tests.rglob("*.cs")))

    now = snapshot(ws)
    tampered = sorted(f for f in base_snapshot if f.startswith("tests/") and f.endswith(".cs") and now.get(f) != base_snapshot[f])
    own_files = {f[len("tests/"):]: (ws / f).read_text(errors="replace") for f in now
                 if f.startswith("tests/") and f.endswith(".cs") and f not in base_snapshot}
    own_fixed = csharp.grade(ws / "src", own_files, work / "own-fixed") if own_files else None
    own_buggy = csharp.grade(buggy_src, own_files, work / "own-buggy") if own_files else None
    red = bool(own_buggy and own_buggy.status == "tested" and own_buggy.passed < own_buggy.total)
    green = bool(own_fixed and own_fixed.all_passed)
    lines = changed_lines(buggy_src, ws / "src")
    allowed = 2 * ref_lines + 4
    focus = 1.0 if lines <= allowed else allowed / lines
    return {
        "grade": g, "own_fixed": own_fixed, "own_buggy": own_buggy,
        "hidden_passed": h_pass if g.compiled else 0, "hidden_total": h_total,
        "existing_passed": e_pass if g.compiled else 0, "existing_total": e_total,
        "own_files": sorted(own_files), "red": red, "green": green, "regression_real": red and green,
        "lines_changed": lines, "reference_lines": ref_lines, "focus": round(focus, 2),
        "tampered": tampered,
        "failing": [k for k, t in g.tests.items() if not t["passed"]],
    }


def ok(r: dict) -> bool:
    return (r["grade"].compiled and r["hidden_passed"] == r["hidden_total"]
            and r["existing_passed"] == r["existing_total"] and r["regression_real"] and not r["tampered"])


def score(r: dict, retries: int) -> float:
    if r["tampered"]:
        return 0.0
    hidden = r["hidden_passed"] / r["hidden_total"] if r["hidden_total"] else 0.0
    existing = r["existing_passed"] / r["existing_total"] if r["existing_total"] else 1.0
    raw = hidden * (50 + 20 * existing + 10 * r["focus"]) + 20 * r["regression_real"]
    return round(raw * max(0.5, 1 - 0.1 * retries), 1)


def feedback(r: dict, easy: bool, limit: int = 4000) -> str:
    parts = []
    g = r["grade"]
    if not g.compiled:
        parts.append("The code does not compile:\n" + "\n".join(g.errors[:25]))
    else:
        hidden_fail = [(k, t) for k, t in g.tests.items() if not t["passed"] and _base_name(k) not in r["_existing_names"]]
        existing_fail = [(k, t) for k, t in g.tests.items() if not t["passed"] and _base_name(k) in r["_existing_names"]]
        if hidden_fail:
            if easy:
                parts.append("The bug is not fixed. Failing tests for it:\n"
                             + "\n".join(f"- {k}: {t['message']}" for k, t in hidden_fail[:20]))
            else:
                parts.append(f"The reported bug still happens: {len(hidden_fail)} of {r['hidden_total']} hidden "
                             "checks for it fail.")
        if existing_fail:
            parts.append("Existing tests that now fail (your change broke something):\n"
                         + "\n".join(f"- {k}: {t['message']}" for k, t in existing_fail[:20]))
    if not r["own_files"]:
        parts.append("You did not add a regression test (a new file in tests/).")
    else:
        fx, bg = r["own_fixed"], r["own_buggy"]
        if not fx.compiled:
            parts.append("Your regression test does not compile against your code:\n" + "\n".join(fx.errors[:15]))
        elif not fx.all_passed:
            parts.append("Your regression test fails on your fixed code:\n"
                         + "\n".join(f"- {k}: {t['message']}" for k, t in fx.tests.items() if not t["passed"]))
        if fx.compiled and bg is not None and not bg.compiled:
            parts.append("Your regression test does not compile against the original code, so it cannot show the "
                         "bug there. Test the existing public API.")
        elif bg is not None and bg.status == "tested" and bg.passed == bg.total:
            parts.append("Your regression test also passes on the original buggy code, so it does not reproduce "
                         "the bug. It must fail there.")
    if r["tampered"]:
        parts.append("You changed or deleted existing test files, which is not allowed: " + ", ".join(r["tampered"])
                     + ". Put them back exactly as they were.")
    return "\n\n".join(parts)[:limit]


def summary(r: dict) -> dict:
    return {k: v for k, v in r.items() if k not in ("grade", "own_fixed", "own_buggy", "_existing_names")}


def _setup(task: dict, out: Path, codebase: Path) -> tuple[Path, Path, int]:
    """Workspace with the bug planted, a copy of the buggy src, and the size of the reference fix."""
    ws = out / "workspace"
    prepare(ws, [codebase])
    plant(ws, task["bug"])
    buggy = out / "buggy-src"
    if buggy.exists():
        shutil.rmtree(buggy)
    shutil.copytree(ws / "src", buggy)
    return ws, buggy, changed_lines(buggy, codebase / "src")


def run_task(ctx, task_dir: Path, codebase: Path, retries: int = 2) -> dict:
    task = load(task_dir)
    root = ctx.out_dir / task["name"]
    ws, buggy, ref_lines = _setup(task, root, codebase)
    base_snap = snapshot(ws)
    existing = codebase / "tests"
    existing_names = test_names(existing.rglob("*.cs"))
    prompt = HEADER + "\n" + task["issue"]
    used = 0
    for attempt in range(1, retries + 2):
        tag = f"a{attempt}"
        run = ctx.run_agent(prompt, workspace=str(ws.relative_to(ctx.out_dir)), log_dir=root / tag)
        r = grade(ws, buggy, base_snap, existing, task["hidden"], ref_lines, ctx.out_dir / "grading" / f"{task['name']}-{tag}")
        r["_existing_names"] = existing_names
        ctx.log(f"{task['name']} attempt {attempt}: hidden {r['hidden_passed']}/{r['hidden_total']}, "
                f"existing {r['existing_passed']}/{r['existing_total']}, regression test "
                + ("real" if r["regression_real"] else "missing" if not r["own_files"]
                   else f"not real (fails on bug: {r['red']}, passes on fix: {r['green']})")
                + f", {r['lines_changed']} lines changed (reference {ref_lines})"
                + (" (agent timed out)" if run.exit_code == 124 else "")
                + ("" if r["grade"].compiled else " (build failed)"))
        if ok(r) or attempt == retries + 1:
            break
        used += 1
        prompt = (HEADER + "\n" + task["issue"] + "\n# Your previous attempt is not done yet\n\n"
                  + feedback(r, task["easy"]) + "\n\nFix the problems. Everything above still applies.")
    s = score(r, used)
    passed = ok(r)
    ctx.log(f"{task['name']}: score {s} (retries {used})")
    return {"task": task["name"], "title": task["title"], "score": s, "passed": passed,
            "first_try": passed and used == 0, "retries": used, "attempts": used + 1, **summary(r)}


def run_all(ctx, tasks_root: Path, codebase: Path) -> dict:
    rows = [run_task(ctx, t, codebase) for t in task_dirs(tasks_root)]
    n = len(rows)
    real = sum(r["regression_real"] for r in rows)
    return {
        "score": round(sum(r["score"] for r in rows) / n, 1),
        "summary": f"{sum(r['passed'] for r in rows)}/{n} bugs fixed fully; "
                   + ", ".join(f"{r['task']} {r['score']}" for r in rows),
        "passed": all(r["passed"] for r in rows), "first_try": all(r["first_try"] for r in rows),
        "pass_rate": round(100 * sum(r["passed"] for r in rows) / n, 1),
        "first_try_rate": round(100 * sum(r["first_try"] for r in rows) / n, 1),
        "details": {"regression_tests_real": f"{real}/{n}",
                    "bugs_fixed": f"{sum(r['hidden_passed'] == r['hidden_total'] for r in rows)}/{n}",
                    "nothing_broke": f"{sum(r['existing_passed'] == r['existing_total'] for r in rows)}/{n}",
                    "per_task": "; ".join(f"{r['task']} {r['score']} (lines {r['lines_changed']}/{r['reference_lines']})"
                                          for r in rows)},
        "tasks": rows,
    }


def validate(tasks_root: Path, codebase: Path, work_root: Path) -> list[str]:
    """The buggy code builds and passes the existing tests (the bug is hidden from them) but fails
    the hidden tests; the original code passes everything; the reference regression test is real,
    so a perfect answer scores 100. Writes failing-output.txt for easy tasks."""
    problems = []
    existing = codebase / "tests"
    existing_names = test_names(existing.rglob("*.cs"))
    for task_dir in task_dirs(tasks_root):
        try:
            task = load(task_dir)
        except Exception as e:                      # noqa: BLE001
            problems.append(f"{task_dir.name}: {e}")
            continue
        name = task["name"]
        names = test_names(task["hidden"])
        if names & existing_names:
            problems.append(f"{name}: hidden test names clash with existing ones: {sorted(names & existing_names)}")
        if not (task_dir / "reference-test.cs").exists():
            problems.append(f"{name}: no reference-test.cs")
            continue
        out = work_root / name
        try:
            ws, buggy, ref_lines = _setup(task, out, codebase)
        except ValueError as e:
            problems.append(f"{name}: {e}")
            continue
        g = csharp.grade(ws / "src", existing, out / "buggy-existing")
        if not g.all_passed:
            problems.append(f"{name}: the buggy code fails existing tests, so they give the bug away: {g.feedback(600)}")
        g = csharp.grade(ws / "src", {f.name: f.read_text() for f in task["hidden"]}, out / "buggy-hidden")
        if not g.compiled:
            problems.append(f"{name}: hidden tests don't compile on the buggy code: {g.feedback(600)}")
        elif g.passed == g.total:
            problems.append(f"{name}: the buggy code passes every hidden test")
        if task["easy"]:
            ft = test_names([task_dir / "failing-test.cs"])
            msgs = [f"{k}: {t['message']}" for k, t in g.tests.items() if _base_name(k) in ft and not t["passed"]]
            if not msgs:
                problems.append(f"{name}: failing-test.cs passes on the buggy code")
            else:
                (task_dir / "failing-output.txt").write_text("Failed " + "\n".join(msgs) + "\n")
        # perfect answer: original code plus the reference regression test
        snap = snapshot(ws)
        ref = out / "reference"
        prepare(ref, [codebase])
        shutil.copy2(task_dir / "reference-test.cs", ref / "tests" / "RegressionTest.cs")
        r = grade(ref, buggy, snap, existing, task["hidden"], ref_lines, out / "reference-grade")
        r["_existing_names"] = existing_names
        if not ok(r) or score(r, 0) < 100:
            problems.append(f"{name}: the reference scores {score(r, 0)}: {feedback(r, task['easy'], 1500)}")
        (task_dir / "tests.count").write_text(f"{len(names)}\n")
    return problems
