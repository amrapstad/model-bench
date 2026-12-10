"""Builds the game telemetry database from a fixed seed: the same rows on every machine.

    python3 make_db.py OUT.db [--dirty PLANTED.json]

--dirty adds the bad rows for the cleaning task and writes their ids to PLANTED.json.
"""
import json
import random
import sqlite3
import sys
from datetime import datetime, timedelta

SCHEMA = """
CREATE TABLE players (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL UNIQUE,
    country TEXT NOT NULL,
    joined_on TEXT NOT NULL
);
CREATE TABLE sessions (
    id INTEGER PRIMARY KEY,
    player_id INTEGER NOT NULL REFERENCES players(id),
    platform TEXT NOT NULL,
    started_at TEXT NOT NULL,
    ended_at TEXT NOT NULL
);
CREATE TABLE runs (
    id INTEGER PRIMARY KEY,
    player_id INTEGER NOT NULL REFERENCES players(id),
    session_id INTEGER NOT NULL REFERENCES sessions(id),
    started_at TEXT NOT NULL,
    ended_at TEXT NOT NULL,
    height INTEGER NOT NULL,
    coins INTEGER NOT NULL,
    outcome TEXT NOT NULL
);
CREATE TABLE items (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL UNIQUE,
    rarity TEXT NOT NULL
);
CREATE TABLE run_items (
    run_id INTEGER NOT NULL REFERENCES runs(id),
    item_id INTEGER NOT NULL REFERENCES items(id),
    qty INTEGER NOT NULL,
    PRIMARY KEY (run_id, item_id)
);
"""
ITEMS = [("potion", "common"), ("bomb", "common"), ("rope", "common"), ("key", "common"),
         ("shield", "rare"), ("boots", "rare"), ("lantern", "rare"), ("map", "rare"),
         ("feather", "epic"), ("crown", "epic"), ("wings", "epic"), ("hourglass", "epic")]
COUNTRIES = ["NO", "SE", "DK", "DE", "GB", "US", "FR", "PL", "JP", "BR"]
WEIGHTS = [14, 12, 8, 12, 10, 18, 7, 6, 7, 6]
START = datetime(2026, 9, 1)
FMT = "%Y-%m-%d %H:%M:%S"


def names(rng, n):
    a = ["Ka", "Lu", "Mi", "To", "Sa", "Ve", "Ri", "No", "Ella", "Bo", "Fen", "Ja", "Ol", "Ys", "Qu", "Da"]
    b = ["ro", "na", "vik", "lin", "ste", "mo", "ra", "dor", "sen", "ki", "ta", "lo", "rin", "bert"]
    out, seen = [], set()
    while len(out) < n:
        name = rng.choice(a) + rng.choice(b) + rng.choice(["", "", str(rng.randint(1, 99))])
        if name not in seen:
            seen.add(name)
            out.append(name)
    return out


def build(path, dirty_out=None):
    rng = random.Random(2026)
    db = sqlite3.connect(path)
    db.executescript(SCHEMA)
    players = []
    for i, name in enumerate(names(rng, 600), 1):
        joined = START - timedelta(days=rng.randint(0, 200))
        players.append((i, name, rng.choices(COUNTRIES, WEIGHTS)[0], joined.strftime("%Y-%m-%d")))
    db.executemany("INSERT INTO players VALUES (?,?,?,?)", players)
    db.executemany("INSERT INTO items VALUES (?,?,?)", [(i, n, r) for i, (n, r) in enumerate(ITEMS, 1)])
    # 40 players never play; the others get sessions with a personal skill level
    active = [p[0] for p in players[:-40]]
    skill = {p: rng.random() for p in active}
    sessions, runs, run_items = [], [], []
    run_id = 0
    for sid in range(1, 6001):
        pid = rng.choice(active)
        t = START + timedelta(minutes=rng.randint(0, 121 * 24 * 60 - 300))
        s_start = t
        for _ in range(rng.randint(1, 9)):
            run_id += 1
            length = timedelta(seconds=rng.randint(60, 25 * 60))
            height = max(0, min(120, int(rng.gauss(20 + 70 * skill[pid], 18))))
            won = height >= 100 and rng.random() < 0.7 or rng.random() < 0.02 + 0.08 * skill[pid]
            outcome = "won" if won else rng.choice(["died", "died", "died", "quit"])
            runs.append((run_id, pid, sid, t.strftime(FMT), (t + length).strftime(FMT), height,
                         rng.randint(0, 40 + height), outcome))
            for item_id in rng.sample(range(1, 13), rng.choice([0, 0, 0, 1, 1, 2])):
                run_items.append((run_id, item_id, rng.randint(1, 4)))
            t += length + timedelta(seconds=rng.randint(5, 90))
        sessions.append((sid, pid, rng.choice(["pc", "pc", "web", "mobile"]), s_start.strftime(FMT), t.strftime(FMT)))
    db.executemany("INSERT INTO sessions VALUES (?,?,?,?,?)", sessions)
    db.executemany("INSERT INTO runs VALUES (?,?,?,?,?,?,?,?)", runs)
    db.executemany("INSERT INTO run_items VALUES (?,?,?)", run_items)
    if dirty_out:
        planted = plant(db, rng, runs, run_items)
        json.dump(planted, open(dirty_out, "w"))
    db.commit()
    db.execute("VACUUM")
    db.close()


def plant(db, rng, runs, run_items):
    """Duplicates (copies with new ids, items too), negative heights, runs ending before they start."""
    picks = rng.sample(runs, 95)
    dup_src, neg, back = picks[:40], picks[40:65], picks[65:]
    items_by_run = {}
    for r_id, item, qty in run_items:
        items_by_run.setdefault(r_id, []).append((item, qty))
    next_id = max(r[0] for r in runs)
    duplicates = []
    for src in dup_src:
        for _ in range(rng.choice([1, 1, 2])):
            next_id += 1
            db.execute("INSERT INTO runs VALUES (?,?,?,?,?,?,?,?)", (next_id,) + tuple(src[1:]))
            db.executemany("INSERT INTO run_items VALUES (?,?,?)",
                           [(next_id, item, qty) for item, qty in items_by_run.get(src[0], [])])
            duplicates.append({"keep": src[0], "drop": next_id})
    for r in neg:
        db.execute("UPDATE runs SET height = ? WHERE id = ?", (-rng.randint(1, 30), r[0]))
    for r in back:
        db.execute("UPDATE runs SET started_at = ended_at, ended_at = started_at WHERE id = ?", (r[0],))
    return {"duplicates": duplicates, "negative": sorted(r[0] for r in neg), "backwards": sorted(r[0] for r in back)}


if __name__ == "__main__":
    build(sys.argv[1], sys.argv[3] if len(sys.argv) > 3 and sys.argv[2] == "--dirty" else None)
