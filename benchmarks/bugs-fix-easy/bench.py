"""Fixing bugs (easy): 3 bugs planted in the systems-hard game codebase, each shown to the agent as a
failing test with its output. The agent writes a regression test and a focused fix; graded by hidden
tests, the existing tests, a red-green check of its regression test and the size of the fix.

See benchkit/bugtask.py for the scoring.
"""
from pathlib import Path

from benchkit import bugtask
from benchkit.config import ROOT

HERE = Path(__file__).parent
CODEBASE = HERE.parent / "systems-hard" / "codebase"
NAME = "Bugs: fix (easy)"
DESCRIPTION = "3 planted bugs given as a failing test; agent writes a regression test and a focused fix."


def run(ctx) -> dict:
    return bugtask.run_all(ctx, HERE / "tasks", CODEBASE)


def validate(cfg) -> list[str]:
    return bugtask.validate(HERE / "tasks", CODEBASE, ROOT / ".cache" / "validate" / "bugs-fix-easy")
