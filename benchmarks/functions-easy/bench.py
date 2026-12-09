"""Small functions (easy): one C# function or class per task from a description, answered in a single reply
(no agent), graded by hidden NUnit tests. Failing code gets the compiler errors or failing tests
back for up to 2 repair rounds; a pass on attempt 1, 2, 3 scores x1, x0.75, x0.5.
"""
from pathlib import Path

from benchkit import codetask
from benchkit.config import ROOT

NAME = "Small functions (easy)"
DESCRIPTION = "6 one-rule C# functions from a description, graded by hidden tests, 2 repair rounds."
TASKS = Path(__file__).parent / "tasks"


def run(ctx) -> dict:
    return codetask.run_all(ctx, TASKS)


def validate(cfg) -> list[str]:
    return codetask.validate(TASKS, ROOT / ".cache" / "validate" / "functions-easy")
