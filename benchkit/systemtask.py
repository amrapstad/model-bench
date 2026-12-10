"""Large multi-file C# jobs done by the OpenHands agent, graded by hidden NUnit tests.

A task is one or more subtasks. Each subtask is a fresh agent session working in the same
workspace (like issues in a pipeline). After each session the code is graded with the hidden
tests of the subtasks done so far; on failure the agent gets the errors back for up to 2 retries.

Task folder:
    task.toml        title, classes (public classes the agent's own tests must cover)
    spec.md          the whole job, in one session                (easy)
    overview.md + subtasks/01.md, 02.md ...                      (hard: one session each)
    hidden/*.cs      hidden tests; for subtasks, hidden/01.cs belongs to subtasks/01.md
    starter/         files added to the starting workspace (optional)
    reference/       a solution, as files laid over the starting workspace (src/, tests/)

Score per task, 0-100:
    85%  share of hidden tests passing at the end (times the share of existing tests still passing)
    15%  own tests: share of the listed classes they mention x share of them passing
    minus 10% per retry used (at most half off); changing or deleting an existing test file = 0.
"""
import hashlib
import re
import shutil
import tomllib
from pathlib import Path

from . import csharp

HEADER = """You are working in a C# project in the current folder.

- `src/` is the game library: project `Game.Core`, namespace `Game.Core`. Put every code file under `src/` (subfolders are fine).
- `tests/` is the NUnit 3 test project `Game.Tests`, which references `Game.Core`.
- The code is built as C# 9 on .NET 8 with implicit usings and nullable reference types off, so every file needs its own `using` lines (`using System;`, `using System.Collections.Generic;`, `using System.Linq;` ...). Only the .NET base library and NUnit are available: no NuGet packages.
- You cannot compile or run anything here (no .NET SDK is installed). When you finish, the code and your tests are built and run, together with hidden tests that check the requirements.
- The hidden tests call the public API exactly as written in the task (names, parameter types and order, return types). Keep it exactly; you may add more members and classes.
- Write your own NUnit tests as new files in `tests/` (namespace `Game.Tests`), with at least one test class for each public class the task lists. Each test file must stand on its own (no helpers from other test files). Do not change or delete test files that already exist.
- Read the existing code you need before changing it.
"""

_TEST_NAME = re.compile(r"public\s+void\s+(\w+)\s*\(")


# ------------------------------------------------------------------ task files

def load(task: Path) -> dict:
    meta = tomllib.loads((task / "task.toml").read_text())
    hidden = sorted((task / "hidden").glob("*.cs"))
    if (task / "subtasks").is_dir():
        subs = sorted((task / "subtasks").glob("*.md"))
        overview = (task / "overview.md").read_text()
        subtasks = []
        for i, s in enumerate(subs):
            h = task / "hidden" / f"{s.stem}.cs"
            text = (f"{overview.strip()}\n\n# This session: subtask {i + 1} of {len(subs)}\n\n"
                    f"{s.read_text().strip()}\n\n"
                    + ("Earlier subtasks are already done in the code. " if i else "")
                    + "Do only this subtask: later ones are done in other sessions.\n")
            subtasks.append({"name": s.stem, "text": text, "hidden": [h]})
    else:
        subtasks = [{"name": "spec", "text": (task / "spec.md").read_text(), "hidden": hidden}]
    return {"name": task.name, "title": meta.get("title", task.name), "classes": meta.get("classes", []),
            "subtasks": subtasks, "hidden": hidden}


def task_dirs(root: Path) -> list[Path]:
    return sorted(p for p in root.iterdir() if (p / "task.toml").exists())


def test_names(files) -> set[str]:
    names = set()
    for f in files:
        names |= set(_TEST_NAME.findall(Path(f).read_text()))
    return names


def _base_name(test_key: str) -> str:
    return test_key.split("(")[0]


def snapshot(ws: Path) -> dict[str, str]:
    out = {}
    for p in ws.rglob("*"):
        rel = p.relative_to(ws)
        if p.is_file() and not any(part.startswith(".") or part in ("bin", "obj") for part in rel.parts):
            out[rel.as_posix()] = hashlib.sha256(p.read_bytes()).hexdigest()
    return out


def prepare(ws: Path, bases: list[Path]) -> None:
    """Fresh workspace: each base folder copied over the previous one."""
    if ws.exists():
        shutil.rmtree(ws)
    ws.mkdir(parents=True)
    for b in bases:
        if b.exists():
            shutil.copytree(b, ws, dirs_exist_ok=True)


# ------------------------------------------------------------------ grading

def _grade_hidden(ws: Path, existing_tests: Path | None, hidden: list[Path], work: Path) -> csharp.Grade:
    """Hidden tests (and the original existing tests) against the workspace code. If they don't
    build together, each hidden file is graded on its own so one missing method doesn't sink the rest."""
    def tests_for(files):
        parts = [existing_tests] if existing_tests else []
        return parts + [{f"Hidden/{f.name}": f.read_text() for f in files}]
    g = csharp.grade(ws / "src", tests_for(hidden), work / "hidden")
    if g.compiled or len(hidden) < 2:
        return g
    merged = csharp.Grade("tested", errors=g.errors)
    for f in hidden:
        one = csharp.grade(ws / "src", tests_for([f]), work / f"hidden-{f.stem}")
        if one.compiled:
            merged.tests.update(one.tests)
        else:
            for name in test_names([f]):
                merged.tests[name] = {"passed": False, "message": "does not compile with the code"}
    if not any(t["passed"] for t in merged.tests.values()) and existing_tests:
        merged.status = "build-failed"          # the code itself doesn't build
    return merged


def grade(ws: Path, base_snapshot: dict, existing_tests: Path | None, hidden: list[Path],
          classes: list[str], work: Path) -> dict:
    hidden_names = test_names(hidden)
    g = _grade_hidden(ws, existing_tests, hidden, work)
    h_pass = sum(1 for k, t in g.tests.items() if _base_name(k) in hidden_names and t["passed"])
    h_total = sum(1 for k in g.tests if _base_name(k) in hidden_names) or len(hidden_names)
    e_tests = {k: t for k, t in g.tests.items() if _base_name(k) not in hidden_names}
    e_pass = sum(t["passed"] for t in e_tests.values())
    e_total = len(test_names(existing_tests.rglob("*.cs"))) if existing_tests else 0

    now = snapshot(ws)
    tampered = sorted(f for f in base_snapshot if f.startswith("tests/") and f.endswith(".cs") and now.get(f) != base_snapshot[f])
    own_files = {f: (ws / f).read_text(errors="replace") for f in now
                 if f.startswith("tests/") and f.endswith(".cs") and f not in base_snapshot}
    own = csharp.grade(ws / "src", {f[len("tests/"):]: t for f, t in own_files.items()}, work / "own") if own_files else None
    own_text = "\n".join(own_files.values())
    covered = [c for c in classes if re.search(rf"\b{re.escape(c)}\b", own_text)]
    changed = [f for f in now if f not in base_snapshot or now[f] != base_snapshot[f]] + \
              [f for f in base_snapshot if f not in now]
    outside = sorted(f for f in changed if not (f.startswith("src/") or f.startswith("tests/")))

    failing = [k for k, t in g.tests.items() if not t["passed"]]
    return {
        "grade": g, "own": own,
        "hidden_passed": h_pass if g.compiled else 0, "hidden_total": h_total,
        "existing_passed": e_pass if g.compiled else 0, "existing_total": e_total,
        "own_files": sorted(own_files), "own_passed": own.passed if own and own.compiled else 0,
        "own_total": own.total if own and own.compiled else 0, "own_compiled": bool(own and own.compiled),
        "covered": covered, "classes": classes, "tampered": tampered, "outside": outside,
        "areas_failed": sorted({_base_name(k).split("_")[0] for k in failing if _base_name(k) in hidden_names}),
        "failing": failing,
    }


def ok(r: dict) -> bool:
    """Done: every hidden and existing test passes, and own tests (if any) build and pass."""
    code_ok = r["grade"].compiled and r["hidden_passed"] == r["hidden_total"] and r["existing_passed"] == r["existing_total"]
    own_ok = not r["own_files"] or (r["own_compiled"] and r["own_passed"] == r["own_total"])
    return code_ok and own_ok and not r["tampered"]


def feedback(r: dict, limit: int = 4000) -> str:
    parts = []
    g = r["grade"]
    if not g.compiled:
        parts.append("The code does not compile:\n" + "\n".join(g.errors[:25]))
    else:
        failed = [f"- {k}: {t['message']}" for k, t in g.tests.items() if not t["passed"]]
        if failed:
            if g.errors:
                parts.append("Some tests do not compile against your code:\n" + "\n".join(g.errors[:15]))
            parts.append(f"{len(failed)} of {len(g.tests)} tests failed (hidden and existing tests):\n" + "\n".join(failed[:40]))
    own = r["own"]
    if own is not None and not own.compiled:
        parts.append("Your own tests do not compile:\n" + "\n".join(own.errors[:15]))
    elif own is not None and own.passed < own.total:
        parts.append("Your own tests fail:\n" + "\n".join(f"- {k}: {t['message']}" for k, t in own.tests.items() if not t["passed"]))
    if r["tampered"]:
        parts.append("You changed or deleted existing test files, which is not allowed: " + ", ".join(r["tampered"])
                     + ". Put them back exactly as they were.")
    return "\n\n".join(parts)[:limit]


def score(r: dict, retries: int) -> float:
    if r["tampered"]:
        return 0.0
    hidden = r["hidden_passed"] / r["hidden_total"] if r["hidden_total"] else 0.0
    existing = r["existing_passed"] / r["existing_total"] if r["existing_total"] else 1.0
    coverage = len(r["covered"]) / len(r["classes"]) if r["classes"] else 1.0
    own = coverage * (r["own_passed"] / r["own_total"]) if r["own_total"] else 0.0
    factor = max(0.5, 1 - 0.1 * retries)
    return round(100 * (0.85 * hidden * existing + 0.15 * own) * factor, 1)


def summary(r: dict) -> dict:
    return {k: v for k, v in r.items() if k not in ("grade", "own")}


# ------------------------------------------------------------------ running

def run_task(ctx, task_dir: Path, bases: list[Path], existing_tests: Path | None, retries: int = 2) -> dict:
    task = load(task_dir)
    root = ctx.out_dir / task["name"]
    ws = root / "workspace"
    prepare(ws, bases + [task_dir / "starter"])
    base_snap = snapshot(ws)
    used_retries = 0
    stages = []
    r = None
    for i, sub in enumerate(task["subtasks"], 1):
        hidden = [h for s in task["subtasks"][:i] for h in s["hidden"]]
        prompt = HEADER + "\n# Task\n\n" + sub["text"]
        for attempt in range(1, retries + 2):
            tag = f"s{i}-a{attempt}" if len(task["subtasks"]) > 1 else f"a{attempt}"
            run = ctx.run_agent(prompt, workspace=str(ws.relative_to(ctx.out_dir)), log_dir=root / tag)
            r = grade(ws, base_snap, existing_tests, hidden, task["classes"], ctx.out_dir / "grading" / f"{task['name']}-{tag}")
            label = f"{task['name']}" + (f" {i}/{len(task['subtasks'])}" if len(task["subtasks"]) > 1 else "")
            ctx.log(f"{label} attempt {attempt}: hidden {r['hidden_passed']}/{r['hidden_total']}"
                    + (f", existing {r['existing_passed']}/{r['existing_total']}" if r["existing_total"] else "")
                    + f", own {r['own_passed']}/{r['own_total']}"
                    + (" (agent timed out)" if run.exit_code == 124 else "")
                    + ("" if r["grade"].compiled else " (build failed)"))
            if ok(r) or attempt == retries + 1:
                break
            used_retries += 1
            prompt = (HEADER + "\n# Task\n\n" + sub["text"] + "\n\n# Your previous attempt failed\n\n"
                      + feedback(r) + "\n\nFix the problems. Everything in the task still applies.")
        stages.append({"subtask": sub["name"], "attempts": attempt, "passed": ok(r),
                       "hidden_passed": r["hidden_passed"], "hidden_total": r["hidden_total"]})
    per_subtask = {}
    if len(task["subtasks"]) > 1:
        for sub in task["subtasks"]:
            names = test_names(sub["hidden"])
            got = [t["passed"] for k, t in r["grade"].tests.items() if _base_name(k) in names] if r["grade"].compiled else []
            per_subtask[sub["name"]] = f"{sum(got)}/{len(names)}"
    s = score(r, used_retries)
    passed = ok(r)
    ctx.log(f"{task['name']}: score {s} (hidden {r['hidden_passed']}/{r['hidden_total']}, own tests cover "
            f"{len(r['covered'])}/{len(r['classes'])} classes, retries {used_retries})")
    return {"task": task["name"], "title": task["title"], "score": s, "passed": passed,
            "first_try": passed and used_retries == 0, "retries": used_retries,
            "stages": stages, "per_subtask": per_subtask, **summary(r)}


def run_all(ctx, tasks_root: Path, bases: list[Path], existing_tests: Path | None) -> dict:
    rows = [run_task(ctx, t, bases, existing_tests) for t in task_dirs(tasks_root)]
    n = len(rows)
    return {
        "score": round(sum(r["score"] for r in rows) / n, 1),
        "summary": ", ".join(f"{r['task']} {r['score']}" for r in rows),
        "passed": all(r["passed"] for r in rows), "first_try": all(r["first_try"] for r in rows),
        "pass_rate": round(100 * sum(r["passed"] for r in rows) / n, 1),
        "first_try_rate": round(100 * sum(r["first_try"] for r in rows) / n, 1),
        "details": {r["task"]: r["score"] for r in rows},
        "tasks": rows,
    }


# ------------------------------------------------------------------ validate

def validate(tasks_root: Path, bases: list[Path], existing_tests: Path | None, work_root: Path) -> list[str]:
    """Before any model runs: existing tests pass on the start; the start fails the hidden tests;
    the reference passes them all and its own tests score full marks; test names don't clash."""
    problems = []
    existing_names = test_names(existing_tests.rglob("*.cs")) if existing_tests else set()
    if existing_tests:
        ws = work_root / "_start" / "workspace"
        prepare(ws, bases)
        g = csharp.grade(ws / "src", existing_tests, work_root / "_start" / "grade")
        if not g.all_passed:
            problems.append(f"the starting code fails its own tests: {g.feedback(400)}")
    for task_dir in task_dirs(tasks_root):
        task = load(task_dir)
        name = task["name"]
        seen = set()
        for h in task["hidden"]:
            names = test_names([h])
            if names & seen or names & existing_names:
                problems.append(f"{name}: test names repeat: {sorted((names & seen) | (names & existing_names))}")
            seen |= names
        for sub in task["subtasks"]:
            if not all(h.exists() for h in sub["hidden"]):
                problems.append(f"{name}: subtask {sub['name']} has no hidden test file")
        start = work_root / name / "start" / "workspace"
        prepare(start, bases + [task_dir / "starter"])
        snap = snapshot(start)
        r = grade(start, snap, existing_tests, task["hidden"], task["classes"], work_root / name / "start" / "grade")
        if r["grade"].compiled and r["hidden_passed"] == r["hidden_total"]:
            problems.append(f"{name}: the starting workspace already passes the hidden tests")
        ref = work_root / name / "reference" / "workspace"
        prepare(ref, bases + [task_dir / "starter", task_dir / "reference"])
        # the reference's own tests are new files, so compare against the start
        r = grade(ref, snap, existing_tests, task["hidden"], task["classes"], work_root / name / "reference" / "grade")
        if not ok(r):
            problems.append(f"{name}: reference fails: {feedback(r, 1500)}")
        elif score(r, 0) < 100:
            problems.append(f"{name}: reference scores {score(r, 0)} (own tests cover {r['covered']} of {r['classes']})")
        (task_dir / "tests.count").write_text(f"{r['hidden_total']}\n")
    return problems
