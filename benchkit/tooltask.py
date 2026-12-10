"""Jobs done through a tool (Git, SQLite) by the OpenHands agent, checked in the tools container.

Task folder:
    task.md        what the agent is asked to do
    setup.sh       builds the starting workspace in /work; may keep hidden material in /state
    check.py       inspects /work (and /state) afterwards; prints JSON [{"name", "passed", "detail"}]
    reference.sh   a correct solution, run in /work by ./bench validate
A benchmark may also have shared/ (mounted at /shared), e.g. a database generator.

Only the end state counts, not how the agent got there. Score per task: share of checks passed,
minus 10% per retry (at most half off). Failed checks go back to the agent, up to 2 retries.
"""
import json
import os
import shutil
import subprocess
from pathlib import Path

from .config import ROOT

IMAGE = "model-bench-tools:1"


def image_exists() -> bool:
    return subprocess.run(["docker", "image", "inspect", IMAGE], capture_output=True).returncode == 0


def build_image() -> None:
    subprocess.run(["docker", "build", "-t", IMAGE, str(ROOT / "tools")], check=True)


def in_tools(task_dir: Path, work: Path, state: Path, shared: Path | None, command: str,
             timeout_s: int = 600) -> subprocess.CompletedProcess:
    """Runs a shell command in the tools container with /work, /state, /task (read-only) and
    /shared (read-only) mounted. No network. Runs as you, so files stay yours."""
    work.mkdir(parents=True, exist_ok=True)
    state.mkdir(parents=True, exist_ok=True)
    cmd = ["docker", "run", "--rm", "--network", "none", "--user", f"{os.getuid()}:{os.getgid()}",
           "-v", f"{work.resolve()}:/work", "-v", f"{state.resolve()}:/state",
           "-v", f"{task_dir.resolve()}:/task:ro"]
    if shared and shared.exists():
        cmd += ["-v", f"{shared.resolve()}:/shared:ro"]
    cmd += [IMAGE, "bash", "-c", command]
    try:
        return subprocess.run(cmd, capture_output=True, text=True, timeout=timeout_s)
    except subprocess.TimeoutExpired:
        return subprocess.CompletedProcess(cmd, 124, "", f"timed out after {timeout_s} s")


def setup(task_dir: Path, work: Path, state: Path, shared: Path | None) -> None:
    for p in (work, state):
        if p.exists():
            shutil.rmtree(p)
    r = in_tools(task_dir, work, state, shared, "set -euo pipefail; cd /work; bash /task/setup.sh")
    if r.returncode != 0:
        raise RuntimeError(f"{task_dir.name}: setup failed: {(r.stdout + r.stderr)[-1500:]}")


def check(task_dir: Path, work: Path, state: Path, shared: Path | None) -> list[dict]:
    r = in_tools(task_dir, work, state, shared, "cd /work; python3 /task/check.py")
    try:
        checks = json.loads(r.stdout.strip().splitlines()[-1])
        return [{"name": c["name"], "passed": bool(c["passed"]), "detail": str(c.get("detail", ""))} for c in checks]
    except (IndexError, json.JSONDecodeError, KeyError, TypeError):
        return [{"name": "checker ran", "passed": False, "detail": (r.stdout + r.stderr)[-800:]}]


def task_dirs(root: Path) -> list[Path]:
    return sorted(p for p in root.iterdir() if (p / "task.md").exists())


def feedback(checks: list[dict]) -> str:
    failed = [c for c in checks if not c["passed"]]
    return (f"{len(failed)} of {len(checks)} checks failed:\n"
            + "\n".join(f"- {c['name']}" + (f": {c['detail']}" if c["detail"] else "") for c in failed))


def run_task(ctx, task_dir: Path, header: str, shared: Path | None, retries: int = 2) -> dict:
    name = task_dir.name
    root = ctx.out_dir / name
    ws, state = root / "workspace", root / "state"
    setup(task_dir, ws, state, shared)
    text = header + "\n# Task\n\n" + (task_dir / "task.md").read_text().strip() + "\n"
    prompt = text
    used = 0
    history = []
    for attempt in range(1, retries + 2):
        run = ctx.run_agent(prompt, workspace=str(ws.relative_to(ctx.out_dir)), log_dir=root / f"a{attempt}")
        checks = check(task_dir, ws, state, shared)
        passed = sum(c["passed"] for c in checks)
        history.append({"attempt": attempt, "passed": passed, "total": len(checks),
                        "failed": [c["name"] for c in checks if not c["passed"]]})
        ctx.log(f"{name} attempt {attempt}: {passed}/{len(checks)} checks"
                + (" (agent timed out)" if run.exit_code == 124 else ""))
        if passed == len(checks) or attempt == retries + 1:
            break
        used += 1
        prompt = (text + "\n# Your previous attempt is not done yet\n\n" + feedback(checks)
                  + "\n\nThe workspace is as you left it. Fix the problems; everything in the task still applies.\n")
    share = passed / len(checks) if checks else 0.0
    score = round(100 * share * max(0.5, 1 - 0.1 * used), 1)
    ok = passed == len(checks)
    ctx.log(f"{name}: score {score} ({passed}/{len(checks)} checks, retries {used})")
    return {"task": name, "score": score, "passed": ok, "first_try": ok and used == 0, "retries": used,
            "checks_passed": passed, "checks_total": len(checks), "checks": checks, "history": history}


def run_all(ctx, tasks_root: Path, header: str, shared: Path | None = None) -> dict:
    rows = [run_task(ctx, t, header, shared) for t in task_dirs(tasks_root)]
    n = len(rows)
    return {
        "score": round(sum(r["score"] for r in rows) / n, 1),
        "summary": f"{sum(r['passed'] for r in rows)}/{n} tasks fully done; "
                   + ", ".join(f"{r['task']} {r['checks_passed']}/{r['checks_total']}" for r in rows),
        "passed": all(r["passed"] for r in rows), "first_try": all(r["first_try"] for r in rows),
        "pass_rate": round(100 * sum(r["passed"] for r in rows) / n, 1),
        "first_try_rate": round(100 * sum(r["first_try"] for r in rows) / n, 1),
        "details": {"checks": f"{sum(r['checks_passed'] for r in rows)}/{sum(r['checks_total'] for r in rows)}",
                    "failed_checks": "; ".join(f"{r['task']}: {', '.join(c['name'] for c in r['checks'] if not c['passed'])}"
                                               for r in rows if not r["passed"]) or "none"},
        "tasks": rows,
    }


def validate(tasks_root: Path, shared: Path | None, work_root: Path) -> list[str]:
    """The untouched start fails at least one check; the reference passes them all. Two setups of
    the same task are identical (the starting point is the same for every model)."""
    problems = []
    if not image_exists():
        return [f"the tools image {IMAGE} is not built (./bench setup)"]
    for task_dir in task_dirs(tasks_root):
        name = task_dir.name
        for f in ("setup.sh", "check.py", "reference.sh"):
            if not (task_dir / f).exists():
                problems.append(f"{name}: no {f}")
        if any(not (task_dir / f).exists() for f in ("setup.sh", "check.py", "reference.sh")):
            continue
        ws, state = work_root / name / "workspace", work_root / name / "state"
        try:
            setup(task_dir, ws, state, shared)
        except RuntimeError as e:
            problems.append(str(e))
            continue
        start = check(task_dir, ws, state, shared)
        if all(c["passed"] for c in start):
            problems.append(f"{name}: the untouched start already passes every check")
        fp = in_tools(task_dir, ws, state, shared, "cd /work; git rev-parse --all 2>/dev/null; "
                      "find . -path ./.git -prune -o -type f -print0 | sort -z | xargs -0 sha1sum")
        ws2, state2 = work_root / name / "workspace2", work_root / name / "state2"
        setup(task_dir, ws2, state2, shared)
        fp2 = in_tools(task_dir, ws2, state2, shared, "cd /work; git rev-parse --all 2>/dev/null; "
                       "find . -path ./.git -prune -o -type f -print0 | sort -z | xargs -0 sha1sum")
        if fp.stdout != fp2.stdout:
            problems.append(f"{name}: two setups differ, so models would not start from the same point")
        r = in_tools(task_dir, ws, state, shared, "set -euo pipefail; unset GIT_AUTHOR_NAME GIT_AUTHOR_EMAIL GIT_COMMITTER_NAME GIT_COMMITTER_EMAIL; cd /work; bash /task/reference.sh")
        if r.returncode != 0:
            problems.append(f"{name}: reference.sh failed: {(r.stdout + r.stderr)[-800:]}")
            continue
        ref = check(task_dir, ws, state, shared)
        failed = [c for c in ref if not c["passed"]]
        if failed:
            problems.append(f"{name}: the reference fails: {feedback(ref)[:1200]}")
        (task_dir / "tests.count").write_text(f"{len(ref)}\n")
    return problems
