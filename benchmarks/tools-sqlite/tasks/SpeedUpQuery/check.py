import os
import re
import shutil
import sqlite3
import sys
sys.path.insert(0, "/shared")
from dbcheck import Checks, connect, table_hash, tables

QUERY = open("/task/query.sql").read()


def plan(db) -> list[str]:
    return [r[3] for r in db.execute("EXPLAIN QUERY PLAN " + QUERY)]


def uses_index(steps) -> bool:
    return any(re.match(r"SEARCH r USING (COVERING )?INDEX", s) for s in steps) and not any(s.startswith("SCAN r") for s in steps)


c = Checks()
db = connect("/work/game.db")
old = connect("/state/pristine.db")
steps = plan(db)
c.add("the query uses an index on runs", uses_index(steps), "query plan: " + "; ".join(steps))
c.add("the query's result is unchanged", db.execute(QUERY).fetchall() == old.execute(QUERY).fetchall(),
      "the query returns different rows than before")
table_sql = lambda d: d.execute("SELECT name, sql FROM sqlite_master WHERE type = 'table' ORDER BY name").fetchall()
c.add("tables unchanged (only indexes added)", table_sql(db) == table_sql(old), "tables were added, dropped or changed")
c.add("data unchanged", all(table_hash(db, t) == table_hash(old, t) for t in tables(old)), "rows were changed")
ok, detail = False, "no index.sql"
if os.path.exists("/work/index.sql"):
    shutil.copy("/state/pristine.db", "/tmp/copy.db")
    try:
        copy = sqlite3.connect("/tmp/copy.db")
        copy.executescript(open("/work/index.sql").read())
        copy.commit()
        ok, detail = uses_index(plan(copy)), "on a fresh copy, index.sql does not make the query use an index"
    except sqlite3.Error as e:
        detail = f"index.sql fails on a fresh copy: {e}"
c.add("index.sql repeats the change", ok, detail)
c.done()
