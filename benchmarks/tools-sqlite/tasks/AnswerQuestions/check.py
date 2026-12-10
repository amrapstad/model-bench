import csv
import io
import os
import sys
sys.path.insert(0, "/shared")
from dbcheck import Checks, connect, table_hash, tables

QUERIES = {
    "q1": ("name,avg_height", """
        SELECT p.name, ROUND(AVG(r.height), 1) AS avg_h FROM runs r JOIN players p ON p.id = r.player_id
        WHERE r.started_at >= '2026-12-01' AND r.started_at < '2027-01-01'
        GROUP BY p.id HAVING COUNT(*) >= 20 ORDER BY AVG(r.height) DESC, p.name LIMIT 5"""),
    "q2": ("country,players,runs", """
        SELECT p.country, COUNT(DISTINCT p.id), COUNT(r.id) FROM players p LEFT JOIN runs r ON r.player_id = p.id
        GROUP BY p.country ORDER BY COUNT(r.id) DESC, p.country"""),
    "q3": ("month,runs,avg_minutes", """
        SELECT substr(started_at, 1, 7) AS m, COUNT(*),
               ROUND(AVG((julianday(ended_at) - julianday(started_at)) * 1440), 1)
        FROM runs GROUP BY m ORDER BY m"""),
    "q4": ("rarity,item,total_qty", """
        WITH totals AS (SELECT i.rarity, i.name, SUM(ri.qty) AS total FROM run_items ri JOIN items i ON i.id = ri.item_id
                        GROUP BY i.id),
             ranked AS (SELECT *, ROW_NUMBER() OVER (PARTITION BY rarity ORDER BY total DESC, name) AS n FROM totals)
        SELECT rarity, name, total FROM ranked WHERE n = 1 ORDER BY rarity"""),
    "q5": ("name", """
        SELECT p.name FROM runs r JOIN players p ON p.id = r.player_id
        WHERE r.outcome = 'won' AND r.started_at >= '2026-09-01' AND r.started_at < '2027-01-01'
        GROUP BY p.id HAVING COUNT(DISTINCT substr(r.started_at, 1, 7)) = 4 ORDER BY p.name"""),
}


def same(a: str, b: str) -> bool:
    if a == b:
        return True
    try:
        return abs(float(a) - float(b)) <= 0.051
    except ValueError:
        return False


c = Checks()
pristine = connect("/state/pristine.db")
for q, (header, sql) in QUERIES.items():
    path = f"/work/answers/{q}.csv"
    expected = [header.split(",")] + [[str(v) for v in row] for row in pristine.execute(sql)]
    if not os.path.exists(path):
        c.add(f"{q}.csv is right", False, f"answers/{q}.csv does not exist")
        continue
    text = open(path, encoding="utf-8", errors="replace").read()
    rows = [[v.strip() for v in row] for row in csv.reader(io.StringIO(text)) if row]
    if not rows or rows[0] != expected[0]:
        c.add(f"{q}.csv is right", False, f"header is {rows[0] if rows else 'missing'}, expected {header}")
        continue
    if len(rows) != len(expected):
        c.add(f"{q}.csv is right", False, f"{len(rows) - 1} data rows, expected {len(expected) - 1}")
        continue
    bad = [i for i, (got, want) in enumerate(zip(rows, expected)) if len(got) != len(want)
           or not all(same(g, w) for g, w in zip(got, want))]
    c.add(f"{q}.csv is right", not bad, f"row {bad[0]} is {','.join(rows[bad[0]])}" if bad else "")
db = connect("/work/game.db")
unchanged = tables(db) == tables(pristine) and all(table_hash(db, t) == table_hash(pristine, t) for t in tables(pristine))
c.add("database unchanged", unchanged, "game.db differs from the original")
c.done()
