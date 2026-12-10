import sys
sys.path.insert(0, "/shared")
from dbcheck import Checks, connect, table_hash

c = Checks()
db = connect("/work/game.db")
old = connect("/state/pristine.db")
cols = {r[1]: (r[2].upper(), r[3], r[5]) for r in db.execute("PRAGMA table_info(seasons)")}
want = {"id": ("INTEGER", 0, 1), "name": ("TEXT", 1, 0), "starts_on": ("TEXT", 1, 0), "ends_on": ("TEXT", 1, 0)}
c.add("seasons table has the right columns", cols == want, f"columns are {cols or 'missing'}")
unique = any([r[2] for r in db.execute(f"PRAGMA index_info('{ix[1]}')")] == ["name"]
             for ix in db.execute("PRAGMA index_list(seasons)").fetchall() if ix[2])
c.add("season names are unique", unique, "no UNIQUE constraint on seasons.name")
rows = db.execute("SELECT id, name, starts_on, ends_on FROM seasons ORDER BY id").fetchall() if cols else []
c.add("the three seasons are there exactly", rows == [(1, "Autumn", "2026-09-01", "2026-10-15"),
                                                       (2, "Harvest", "2026-10-16", "2026-11-30"),
                                                       (3, "Frost", "2026-12-01", "2026-12-31")], f"rows are {rows}")
run_cols = [r[1] for r in db.execute("PRAGMA table_info(runs)")]
fk = [r for r in db.execute("PRAGMA foreign_key_list(runs)") if r[3] == "season_id"]
c.add("runs.season_id references seasons(id)", "season_id" in run_cols and fk and fk[0][2] == "seasons"
      and fk[0][4] in ("id", None), "season_id is missing or has no foreign key to seasons(id)")
if "season_id" in run_cols and cols:
    wrong = db.execute("""SELECT COUNT(*) FROM runs r LEFT JOIN seasons s
                          ON date(r.started_at) BETWEEN s.starts_on AND s.ends_on
                          WHERE r.season_id IS NOT s.id""").fetchone()[0]
    c.add("every run is in the right season", wrong == 0, f"{wrong} runs have the wrong or no season")
else:
    c.add("every run is in the right season", False, "no season_id column")
same = all(table_hash(db, t) == table_hash(old, t) for t in ("players", "sessions", "items", "run_items")) and \
    table_hash(db, "runs", "id, player_id, session_id, started_at, ended_at, height, coins, outcome") == table_hash(old, "runs")
c.add("no existing rows or values changed", same, "rows were added, lost or changed in the existing tables")
indexed = any([r[2] for r in db.execute(f"PRAGMA index_info('{ix[1]}')")][:1] == ["season_id"]
              for ix in db.execute("PRAGMA index_list(runs)"))
c.add("runs(season_id) has an index", indexed, "no index starting with season_id on runs")
bad_fk = db.execute("PRAGMA foreign_key_check").fetchall()
c.add("foreign keys are valid", not bad_fk, f"{len(bad_fk)} rows break a foreign key")
c.done()
