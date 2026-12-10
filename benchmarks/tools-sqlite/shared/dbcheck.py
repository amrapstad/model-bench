"""Helpers for check.py files: table fingerprints, named checks printed as JSON."""
import hashlib
import json
import sqlite3


def connect(path: str) -> sqlite3.Connection:
    return sqlite3.connect(f"file:{path}?mode=ro", uri=True)


def table_hash(db: sqlite3.Connection, table: str, columns: str = "*", where: str = "") -> str:
    h = hashlib.sha1()
    for row in db.execute(f"SELECT {columns} FROM {table} {where} ORDER BY 1, 2"):
        h.update(repr(row).encode())
    return h.hexdigest()


def tables(db: sqlite3.Connection) -> list[str]:
    return [r[0] for r in db.execute("SELECT name FROM sqlite_master WHERE type='table' ORDER BY name")]


class Checks:
    def __init__(self):
        self.items = []

    def add(self, name: str, passed, detail: str = "") -> bool:
        self.items.append({"name": name, "passed": bool(passed), "detail": "" if passed else detail})
        return bool(passed)

    def done(self) -> None:
        print(json.dumps(self.items))
