"""Using Git as the agent: 5 jobs in throwaway repos built the same way every time (fixed authors
and dates, so identical hashes). Branch and commit, find the bad commit, resolve a merge conflict,
revert safely on a shared branch, split mixed changes into two commits. Only the end state is
checked, in the tools container. Your own repos and git identity are never involved.
"""
from pathlib import Path

from benchkit import tooltask
from benchkit.config import ROOT

HERE = Path(__file__).parent
NAME = "Tools: Git"
DESCRIPTION = "5 Git jobs in throwaway repos (branch, bisect, merge conflict, safe revert, split commits); end state checked."
HEADER = """You are working in a Git repository in the current folder. `git` and `python3` are installed; there is
no network and no remote. Work with git commands in the terminal. Only the final state of the repository
is checked, not how you got there. Don't change the git config.
"""


def run(ctx) -> dict:
    return tooltask.run_all(ctx, HERE / "tasks", HEADER, HERE / "shared")


def validate(cfg) -> list[str]:
    return tooltask.validate(HERE / "tasks", HERE / "shared", ROOT / ".cache" / "validate" / "tools-git")
