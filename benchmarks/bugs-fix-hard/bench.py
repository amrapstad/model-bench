"""Fixing bugs (hard): 3 bugs planted in the systems-hard game codebase, each described only by a
player's bug report (symptoms, sometimes a wrong guess at the cause). The cause sits away from the
symptom. Graded like the easy set; hidden test names are not shown on retries.

See benchkit/bugtask.py for the scoring.
"""
from pathlib import Path

from benchkit import bugtask
from benchkit.config import ROOT

HERE = Path(__file__).parent
CODEBASE = HERE.parent / "systems-hard" / "codebase"
NAME = "Bugs: fix (hard)"
DESCRIPTION = "3 planted bugs given as a player bug report; agent finds the cause, writes a regression test and fixes it."


def run(ctx) -> dict:
    return bugtask.run_all(ctx, HERE / "tasks", CODEBASE)


def validate(cfg) -> list[str]:
    return bugtask.validate(HERE / "tasks", CODEBASE, ROOT / ".cache" / "validate" / "bugs-fix-hard")
