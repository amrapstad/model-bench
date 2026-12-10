"""Using SQLite as the agent: 4 jobs on a game telemetry database built from a fixed seed (about
56,000 rows: players, sessions, runs, items). Answer questions as exact CSV files, add a table with
a foreign key and fill it, clean bad rows by given rules, and add the index a slow query needs.
Checked in the tools container against an untouched copy the agent never sees.
"""
from pathlib import Path

from benchkit import tooltask
from benchkit.config import ROOT

HERE = Path(__file__).parent
NAME = "Tools: SQLite"
DESCRIPTION = "4 SQLite jobs on a 56K-row game database (questions to CSV, schema change, data cleanup, index); end state checked."
HEADER = """You are working in the current folder, which holds an SQLite database `game.db`. The `sqlite3`
command-line tool and `python3` (with its `sqlite3` module) are installed; there is no network. Only the
final state of the files is checked, not how you got there.
"""


def run(ctx) -> dict:
    return tooltask.run_all(ctx, HERE / "tasks", HEADER, HERE / "shared")


def validate(cfg) -> list[str]:
    return tooltask.validate(HERE / "tasks", HERE / "shared", ROOT / ".cache" / "validate" / "tools-sqlite")
