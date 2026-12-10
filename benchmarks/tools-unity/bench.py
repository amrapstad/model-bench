"""Using Unity as the agent: 4 jobs in a small Unity 6000.3 project (a scene, a prefab with data, a uGUI
menu, a script with EditMode tests). The agent can't run Unity, like an agent in a game pipeline.
Afterwards Unity runs in the GameCI container in batch mode: it runs the agent's editor method and a
hidden checker that inspects the scene, prefab or asset, or runs the Unity test runner with hidden
tests. Compile errors and failed checks go back to the agent, up to 2 retries.

Needs a Unity login in a local .env (see benchkit/unity.py); without one the benchmark is skipped.
"""
import json
import re
import shutil
import tomllib
import xml.etree.ElementTree as ET
from pathlib import Path

from benchkit import unity
from benchkit.config import ROOT
from benchkit.tooltask import feedback

HERE = Path(__file__).parent
PROJECT = HERE / "project"
NAME = "Tools: Unity"
DESCRIPTION = "4 Unity jobs (scene, prefab + ScriptableObject, uGUI menu, script + EditMode tests), run in batch mode in the GameCI container."
HEADER = """You are working in a Unity 6000.3 project in the current folder (2D physics, uGUI and the Unity Test
Framework are installed). You cannot run Unity here: when you finish, Unity opens the project in batch
mode, runs what the task names, and hidden checks inspect the result. Unity compiles every script under
`Assets/`, so one compile error anywhere fails everything: write careful, complete C# (Unity 6 API) with
the `using` lines each file needs. Editor scripts go in a folder named `Editor`. Don't touch
`Packages/` or `ProjectSettings/`.
"""


def available(cfg) -> tuple[bool, str]:
    return unity.status()


def _task_dirs() -> list[Path]:
    return sorted(p for p in (HERE / "tasks").iterdir() if (p / "task.toml").exists())


def _copy_project(src: Path, dest: Path) -> None:
    if dest.exists():
        shutil.rmtree(dest)
    shutil.copytree(src, dest, ignore=shutil.ignore_patterns("Library", "Temp", "Logs", "obj", ".git"))


def _expected(task: Path) -> int | None:
    f = task / "tests.count"
    return int(f.read_text()) if f.exists() else None


def grade(task: Path, ws: Path, work: Path) -> tuple[list[dict], list[str]]:
    """Returns the checks and any compile errors."""
    meta = tomllib.loads((task / "task.toml").read_text())
    proj, out = work / "project", work / "out"
    _copy_project(ws, proj)
    if unity.library_cache().exists():
        shutil.copytree(unity.library_cache(), proj / "Library")
    if out.exists():
        shutil.rmtree(out)
    if meta["mode"] == "execute":
        dest = proj / "Assets" / "BenchRunner" / "Editor"
        dest.mkdir(parents=True, exist_ok=True)
        shutil.copy2(HERE / "runner" / "BenchRunner.cs", dest / "BenchRunner.cs")
        shutil.copy2(task / "checker" / "TaskCheck.cs", dest / "TaskCheck.cs")
        code, log = unity.run(proj, out, f"-executeMethod Bench.BenchRunner.Run -benchMethod {meta['method']} -quit")
        errors = unity.compile_errors(log)
        result = out / "checks.json"
        if result.exists():
            checks = json.loads(result.read_text())
            return [{"name": c["name"], "passed": bool(c["passed"]), "detail": c.get("detail", "")} for c in checks], errors
        return [{"name": "the project compiles and the method runs", "passed": False,
                 "detail": ("; ".join(errors[:10]) if errors else log[-800:])}], errors
    # tests mode: the agent's EditMode tests plus hidden ones
    shutil.copytree(task / "hidden", proj / "Assets" / "BenchHidden")
    code, log = unity.run(proj, out, "-runTests -testPlatform EditMode -testResults /out/results.xml")
    errors = unity.compile_errors(log)
    results = out / "results.xml"
    checks = [{"name": "the project compiles", "passed": not errors and results.exists(),
               "detail": "; ".join(errors[:10]) if errors else "no test results (Unity log ends: " + log[-400:] + ")"}]
    cases = []
    if results.exists():
        for case in ET.parse(results).getroot().iter("test-case"):
            cases.append((case.get("fullname", ""), case.get("result") == "Passed",
                          " ".join((case.findtext(".//message") or "").split())[:300]))
    hidden_names = sorted(n for n in _hidden_names(task))
    for name in hidden_names:
        found = [c for c in cases if c[0].endswith("." + name)]
        checks.append({"name": f"hidden test {name}", "passed": bool(found) and found[0][1],
                       "detail": found[0][2] if found else "did not run"})
    own = [c for c in cases if not c[0].startswith("Bench.Hidden.")]
    checks.append({"name": "at least 3 of your own EditMode tests ran", "passed": len(own) >= 3,
                   "detail": f"{len(own)} of your tests ran (is Game.Tests.asmdef set up for editor tests?)"})
    failing = [c for c in own if not c[1]]
    checks.append({"name": "your own tests pass", "passed": bool(own) and not failing,
                   "detail": "; ".join(f"{c[0]}: {c[2]}" for c in failing[:5]) or "none ran"})
    return checks, errors


def _hidden_names(task: Path) -> list[str]:
    names = []
    for f in (task / "hidden").glob("*.cs"):
        names += re.findall(r"public\s+void\s+(\w+)\s*\(", f.read_text())
    return names


def run_task(ctx, task: Path, retries: int = 2) -> dict:
    name = task.name
    root = ctx.out_dir / name
    ws = root / "workspace"
    _copy_project(PROJECT, ws)
    text = HEADER + "\n# Task\n\n" + (task / "task.md").read_text().strip() + "\n"
    prompt, used, error_attempts = text, 0, 0
    for attempt in range(1, retries + 2):
        run = ctx.run_agent(prompt, workspace=str(ws.relative_to(ctx.out_dir)), log_dir=root / f"a{attempt}")
        checks, errors = grade(task, ws, ctx.out_dir / "grading" / f"{name}-a{attempt}")
        total = max(len(checks), _expected(task) or 0)
        passed = sum(c["passed"] for c in checks)
        error_attempts += bool(errors)
        ctx.log(f"{name} attempt {attempt}: {passed}/{total} checks" + (f", {len(errors)} compile errors" if errors else "")
                + (" (agent timed out)" if run.exit_code == 124 else ""))
        if passed == total or attempt == retries + 1:
            break
        used += 1
        fb = feedback(checks)
        if errors:
            fb = "Unity reports compile errors:\n" + "\n".join(errors[:15]) + "\n\n" + fb
        prompt = text + "\n# Your previous attempt is not done yet\n\n" + fb + "\n\nFix the problems; everything in the task still applies.\n"
    share = passed / total if total else 0.0
    score = round(100 * share * max(0.5, 1 - 0.1 * used), 1)
    ok = passed == total
    ctx.log(f"{name}: score {score} ({passed}/{total} checks, retries {used})")
    return {"task": name, "score": score, "passed": ok, "first_try": ok and used == 0, "retries": used,
            "checks_passed": passed, "checks_total": total, "checks": checks, "compile_errors": errors[:20],
            "compile_error_attempts": error_attempts, "attempts": attempt}


def run(ctx) -> dict:
    with unity.seat(ctx.log):
        if not unity.library_cache().exists():
            ctx.log("importing the Unity project once (cached for later runs)...")
            ok, log = unity.prime(PROJECT)
            if not ok:
                raise RuntimeError(f"Unity could not import the project: {log[-500:]}")
        rows = [run_task(ctx, t) for t in _task_dirs()]
    n = len(rows)
    return {
        "score": round(sum(r["score"] for r in rows) / n, 1),
        "summary": f"{sum(r['passed'] for r in rows)}/{n} tasks fully done; "
                   + ", ".join(f"{r['task']} {r['checks_passed']}/{r['checks_total']}" for r in rows),
        "passed": all(r["passed"] for r in rows), "first_try": all(r["first_try"] for r in rows),
        "pass_rate": round(100 * sum(r["passed"] for r in rows) / n, 1),
        "first_try_rate": round(100 * sum(r["first_try"] for r in rows) / n, 1),
        "details": {"checks": f"{sum(r['checks_passed'] for r in rows)}/{sum(r['checks_total'] for r in rows)}",
                    "compile_error_attempts": f"{sum(r['compile_error_attempts'] for r in rows)} of "
                                              f"{sum(r['attempts'] for r in rows)}"},
        "tasks": rows,
    }


def validate(cfg) -> list[str]:
    """The empty project fails each task's checks; the reference passes them all."""
    ready, why = unity.status()
    if not ready:
        return [f"not checked: {why}"]
    with unity.seat(lambda m: None):
        return _validate()


def _validate() -> list[str]:
    if not unity.library_cache().exists():
        ok, log = unity.prime(PROJECT)
        if not ok:
            return [f"Unity could not import the project: {log[-800:]}"]
    problems = []
    work = ROOT / ".cache" / "validate" / "tools-unity"
    for task in _task_dirs():
        start = work / task.name / "start"
        _copy_project(PROJECT, start)
        checks, _ = grade(task, start, work / task.name / "start-grade")
        if all(c["passed"] for c in checks):
            problems.append(f"{task.name}: the empty project already passes")
        ref = work / task.name / "reference"
        _copy_project(PROJECT, ref)
        shutil.copytree(task / "reference", ref, dirs_exist_ok=True)
        checks, errors = grade(task, ref, work / task.name / "reference-grade")
        if not all(c["passed"] for c in checks):
            problems.append(f"{task.name}: the reference fails: {feedback(checks)[:1200]}")
        (task / "tests.count").write_text(f"{len(checks)}\n")
    return problems
