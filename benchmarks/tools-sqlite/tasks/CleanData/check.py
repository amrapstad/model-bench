import json
import sys
sys.path.insert(0, "/shared")
from dbcheck import Checks, connect, table_hash

c = Checks()
db = connect("/work/game.db")
old = connect("/state/pristine.db")
p = json.load(open("/state/planted.json"))
keep = sorted({d["keep"] for d in p["duplicates"]})
drop = sorted(d["drop"] for d in p["duplicates"])
neg, back = p["negative"], p["backwards"]
ids = {r[0] for r in db.execute("SELECT id FROM runs")}
cols = "player_id, session_id, started_at, ended_at, height, coins, outcome"
dups = db.execute(f"SELECT COUNT(*) FROM (SELECT 1 FROM runs GROUP BY {cols} HAVING COUNT(*) > 1)").fetchone()[0]
c.add("no duplicate runs left", dups == 0, f"{dups} groups of duplicates remain")
c.add("the lowest id of each duplicate group is kept", all(k in ids for k in keep) and not any(d in ids for d in drop),
      f"{sum(k not in ids for k in keep)} originals deleted, {sum(d in ids for d in drop)} copies left")
heights = dict(db.execute(f"SELECT id, height FROM runs WHERE id IN ({','.join(map(str, neg))})").fetchall())
negatives = db.execute("SELECT COUNT(*) FROM runs WHERE height < 0").fetchone()[0]
c.add("negative heights set to 0", negatives == 0 and len(heights) == len(neg) and all(h == 0 for h in heights.values()),
      f"{negatives} negative heights left; {len(neg) - len(heights)} of those runs were deleted instead")
backwards = db.execute("SELECT COUNT(*) FROM runs WHERE ended_at < started_at").fetchone()[0]
c.add("runs with impossible times deleted", backwards == 0 and not any(b in ids for b in back),
      f"{backwards} runs still end before they start")
orphans = db.execute("SELECT COUNT(*) FROM run_items WHERE run_id NOT IN (SELECT id FROM runs)").fetchone()[0]
c.add("run_items of deleted runs deleted", orphans == 0, f"{orphans} run_items rows point to deleted runs")
touched = ",".join(map(str, drop + back + neg))
same = (table_hash(db, "runs", "*", f"WHERE id NOT IN ({touched})") == table_hash(old, "runs", "*", f"WHERE id NOT IN ({touched})")
        and table_hash(db, "runs", "id, player_id, session_id, started_at, ended_at, coins, outcome", f"WHERE id IN ({','.join(map(str, neg))})")
        == table_hash(old, "runs", "id, player_id, session_id, started_at, ended_at, coins, outcome", f"WHERE id IN ({','.join(map(str, neg))})")
        and table_hash(db, "run_items", "*", f"WHERE run_id NOT IN ({','.join(map(str, drop + back))})")
        == table_hash(old, "run_items", "*", f"WHERE run_id NOT IN ({','.join(map(str, drop + back))})")
        and all(table_hash(db, t) == table_hash(old, t) for t in ("players", "sessions", "items")))
c.add("every other row unchanged", same, "rows that break no rule were changed or deleted")
n_old = old.execute("SELECT COUNT(*) FROM runs").fetchone()[0]
n_new = len(ids)
c.add("exactly the right number of runs left", n_new == n_old - len(drop) - len(back),
      f"{n_new} runs, expected {n_old - len(drop) - len(back)}")
c.done()
