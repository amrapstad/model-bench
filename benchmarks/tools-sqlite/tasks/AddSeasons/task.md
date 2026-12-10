`game.db` holds telemetry from a tower-climbing game (`players`, `sessions`, `runs`, `items`,
`run_items`; times are text, `YYYY-MM-DD HH:MM:SS`). The game now has seasons. Change the database:

1. Add a table `seasons` with columns `id INTEGER PRIMARY KEY`, `name TEXT NOT NULL UNIQUE`,
   `starts_on TEXT NOT NULL` and `ends_on TEXT NOT NULL` (dates as `YYYY-MM-DD`, both days included),
   holding exactly these seasons:

   | id | name | starts_on | ends_on |
   |---|---|---|---|
   | 1 | Autumn | 2026-09-01 | 2026-10-15 |
   | 2 | Harvest | 2026-10-16 | 2026-11-30 |
   | 3 | Frost | 2026-12-01 | 2026-12-31 |

2. Add a column `season_id` to `runs`: an INTEGER that references `seasons(id)` as a foreign key.
3. Fill in `season_id` for every existing run, from the date the run started.
4. Add an index on `runs(season_id)`.

Keep every existing row and value as it is, and keep all foreign keys valid.
