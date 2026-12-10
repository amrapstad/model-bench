`game.db` holds telemetry from a tower-climbing game (`players`, `sessions`, `runs`, `items`,
`run_items`). This report query, "best winners of the holiday week", is slow because SQLite reads
the whole `runs` table:

```sql
SELECT p.name, COUNT(*) AS wins, MAX(r.height) AS best
FROM runs r JOIN players p ON p.id = r.player_id
WHERE r.outcome = 'won' AND r.started_at >= '2026-12-24'
GROUP BY p.id
ORDER BY best DESC, p.name
LIMIT 20;
```

Add an index to `game.db` so that SQLite finds the rows of `runs` for this query through the index
instead of scanning the whole table (check with `EXPLAIN QUERY PLAN`). Save the SQL statement(s) you
used in a file `index.sql`, so the change can be repeated on another copy of the database.

Don't change the query, the data or the existing tables; only add what is needed.
