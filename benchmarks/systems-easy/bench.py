"""Large code systems (easy): the OpenHands agent builds a new system of 5-8 files from a spec with
a fixed public API, in one session, in an empty C# project. Graded by hidden NUnit tests (85%) and
its own tests (15%); up to 2 retries with the errors, each costing 10%.
"""
from pathlib import Path

from benchkit import systemtask
from benchkit.config import ROOT

NAME = "Large systems (easy)"
DESCRIPTION = "Agent builds a new multi-file system from a spec (shop + inventory, achievements); hidden tests + own tests."
HERE = Path(__file__).parent
BASES = [HERE / "starter"]


def run(ctx) -> dict:
    return systemtask.run_all(ctx, HERE / "tasks", BASES, None)


def validate(cfg) -> list[str]:
    return systemtask.validate(HERE / "tasks", BASES, None, ROOT / ".cache" / "validate" / "systems-easy")
