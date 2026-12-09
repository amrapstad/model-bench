"""Single-file C# tasks answered by a direct call: prompt, extract the code, grade with hidden tests,
and give the errors back for up to 2 repair rounds. Used by functions-easy/-hard (and the code parts
of instructions and bugs).

A task folder holds:
    task.md        the description shown to the model
    Signature.cs   the class and method signatures to implement (shown to the model)
    Tests.cs       hidden NUnit tests (never shown)
    Reference.cs   a correct solution: must pass every test (./bench validate)
    Wrong.cs       a typical mistake: must fail at least one test (./bench validate)
"""
import re
from pathlib import Path

from . import csharp

ATTEMPT_FACTOR = [1.0, 0.75, 0.5]          # score multiplier for passing on attempt 1, 2, 3

RULES = """Rules:
- Reply with exactly one ```csharp code block containing the complete file.
- Keep `namespace Game.Core`, the class name and every signature exactly as given.
- C# 9 on .NET 8. Use only System, System.Collections.Generic, System.Linq and System.Text.
- No console output, files, network, threads or randomness."""

_BLOCK = re.compile(r"```[ \t]*(?:csharp|cs|c#)?[ \t]*\n(.*?)```", re.S | re.I)


def extract_code(reply: str) -> str | None:
    """The last fenced code block, or the whole reply if it is bare code."""
    blocks = _BLOCK.findall(reply or "")
    if blocks:
        return blocks[-1].strip() + "\n"
    if "namespace" in (reply or "") and "class" in reply:
        return reply.strip() + "\n"
    return None


def prompt(task_dir: Path) -> str:
    return (f"Write C# code for this task.\n\n{RULES}\n\n# Task\n\n"
            f"{(task_dir / 'task.md').read_text().strip()}\n\n# Signatures\n\n```csharp\n"
            f"{(task_dir / 'Signature.cs').read_text().strip()}\n```")


def run_task(ctx, task_dir: Path, attempts: int = 3) -> dict:
    """Runs one task with repair rounds. Returns the per-task result."""
    name = task_dir.name
    work = ctx.out_dir / "grading" / name
    messages = [{"role": "user", "content": prompt(task_dir)}]
    history = []
    for attempt in range(1, attempts + 1):
        reply = ctx.chat(messages)
        text = reply["message"]["content"]
        (ctx.out_dir / "replies").mkdir(exist_ok=True)
        (ctx.out_dir / "replies" / f"{name}-{attempt}.md").write_text(text)
        code = extract_code(text)
        if code is None:
            grade, feedback = None, "No C# code block found. Reply with one ```csharp block."
            status = "no-code"
        else:
            grade = csharp.grade({"Solution.cs": code}, {"Tests.cs": (task_dir / "Tests.cs").read_text()},
                                 work / f"attempt{attempt}")
            feedback, status = grade.feedback(), grade.status
        entry = {"attempt": attempt, "status": status,
                 "passed": grade.passed if grade else 0, "total": grade.total if grade else 0}
        history.append(entry)
        if grade and grade.all_passed:
            ctx.log(f"{name}: PASS on attempt {attempt}")
            break
        ctx.log(f"{name}: attempt {attempt} " + (f"{status}" if not grade or not grade.compiled
                                                  else f"{grade.passed}/{grade.total} tests"))
        messages += [{"role": "assistant", "content": text},
                     {"role": "user", "content": f"{feedback}\n\nFix the code and reply with the complete "
                                                 "file in one ```csharp block."}]
    last = history[-1]
    passed = last["total"] > 0 and last["passed"] == last["total"]
    total = _test_count(task_dir)
    share = (last["passed"] / total) if total else 0
    return {"task": name, "passed": passed, "first_try": passed and len(history) == 1,
            "attempts": len(history), "tests_passed": last["passed"], "tests_total": total,
            "score": round(100 * share * ATTEMPT_FACTOR[len(history) - 1], 1), "history": history}


def _test_count(task_dir: Path) -> int:
    """How many tests a task has (from its reference run, cached in tests.count by validate)."""
    cache = task_dir / "tests.count"
    return int(cache.read_text()) if cache.exists() else 0


def task_dirs(tasks_root: Path) -> list[Path]:
    return sorted(p for p in tasks_root.iterdir() if (p / "task.md").exists())


def run_all(ctx, tasks_root: Path) -> dict:
    results = [run_task(ctx, d) for d in task_dirs(tasks_root)]
    n = len(results)
    return {
        "score": round(sum(r["score"] for r in results) / n, 1) if n else 0,
        "passed": all(r["passed"] for r in results),
        "first_try": all(r["first_try"] for r in results),
        "attempts": sum(r["attempts"] for r in results),
        # task-level rates for the report (passed / first_try above are all-or-nothing per repeat)
        "pass_rate": round(100 * sum(r["passed"] for r in results) / n, 1) if n else 0,
        "first_try_rate": round(100 * sum(r["first_try"] for r in results) / n, 1) if n else 0,
        "summary": (f"{sum(r['passed'] for r in results)}/{n} tasks passed "
                    f"({sum(r['first_try'] for r in results)} first try), "
                    f"{sum(r['tests_passed'] for r in results)}/{sum(r['tests_total'] for r in results)} hidden tests"),
        "details": {"tasks_passed": sum(r["passed"] for r in results), "tasks": n,
                    "first_try": sum(r["first_try"] for r in results),
                    "per_task": "; ".join(f"{r['task']} {r['tests_passed']}/{r['tests_total']} "
                                          f"(attempt {r['attempts']})" for r in results)},
        "tasks": results,
    }


def validate(tasks_root: Path, work_root: Path) -> list[str]:
    """Reference passes every test, Wrong fails at least one, the bare signature fails. Caches the
    test count used for scoring."""
    problems = []
    for task in task_dirs(tasks_root):
        tests = {"Tests.cs": (task / "Tests.cs").read_text()}
        ref = csharp.grade({"Solution.cs": (task / "Reference.cs").read_text()}, tests, work_root / task.name / "ref")
        if not ref.all_passed:
            problems.append(f"{task.name}: reference fails: {ref.feedback(600)}")
            continue
        (task / "tests.count").write_text(str(ref.total))
        wrong = csharp.grade({"Solution.cs": (task / "Wrong.cs").read_text()}, tests, work_root / task.name / "wrong")
        if wrong.all_passed:
            problems.append(f"{task.name}: the wrong solution passes every test (tests too weak)")
        elif not wrong.compiled:
            problems.append(f"{task.name}: the wrong solution doesn't compile: {wrong.feedback(300)}")
        stub = csharp.grade({"Solution.cs": (task / "Signature.cs").read_text()}, tests, work_root / task.name / "stub")
        if stub.all_passed:
            problems.append(f"{task.name}: the bare signature passes (tests check nothing)")
        elif not stub.compiled:
            problems.append(f"{task.name}: Signature.cs doesn't compile against the tests: {stub.feedback(300)}")
    return problems
