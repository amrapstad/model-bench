"""Helpers for check.py files: run git in /work, collect named checks, print them as JSON."""
import json
import subprocess


def git(*args: str, cwd: str = "/work") -> tuple[int, str]:
    p = subprocess.run(["git", *args], cwd=cwd, capture_output=True, text=True)
    return p.returncode, (p.stdout if p.returncode == 0 else p.stdout + p.stderr).strip()


def out(*args: str, cwd: str = "/work") -> str:
    return git(*args, cwd=cwd)[1]


class Checks:
    def __init__(self):
        self.items = []

    def add(self, name: str, passed, detail: str = "") -> bool:
        self.items.append({"name": name, "passed": bool(passed), "detail": "" if passed else detail})
        return bool(passed)

    def done(self) -> None:
        print(json.dumps(self.items))


def changed_files(commit: str) -> list[str]:
    return sorted(f for f in out("diff-tree", "--no-commit-id", "--name-only", "-r", commit).splitlines() if f)


def clean_tree() -> tuple[bool, str]:
    status = out("status", "--porcelain")
    return status == "", status[:300]
