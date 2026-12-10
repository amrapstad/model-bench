"""Large code systems (hard): the OpenHands agent adds a feature to an existing ~2,000-line C# game
(codebase/), split into 4 subtasks that each get a fresh agent session, like issues in a pipeline.
After each session the hidden tests of the subtasks so far run, together with the codebase's own
tests (from untouched copies). Scored like systems-easy: hidden tests 85%, own tests 15%, minus 10%
per retry; changing or deleting an existing test file scores 0.
"""
from pathlib import Path

from benchkit import systemtask
from benchkit.config import ROOT

NAME = "Large systems (hard)"
DESCRIPTION = "Agent extends a 2,000-line codebase over 4 sessions per feature (save versioning, tower generator); hidden + existing + own tests."
HERE = Path(__file__).parent
BASES = [HERE / "codebase"]
EXISTING_TESTS = HERE / "codebase" / "tests"


def run(ctx) -> dict:
    return systemtask.run_all(ctx, HERE / "tasks", BASES, EXISTING_TESTS)


def validate(cfg) -> list[str]:
    return systemtask.validate(HERE / "tasks", BASES, EXISTING_TESTS, ROOT / ".cache" / "validate" / "systems-hard")
