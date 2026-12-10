`game.db` holds telemetry from a tower-climbing game: `players`, `sessions`, `runs` (one climb each,
with `height` reached, `coins`, and `outcome` = `won`, `died` or `quit`), `items` and `run_items`
(items used in a run). Times are text, `YYYY-MM-DD HH:MM:SS`. Look at the schema first.

Answer these five questions, each as a CSV file in a folder `answers/`: a header line with exactly the
column names given, then one line per row, values separated by commas, no quotes, no spaces.

1. `answers/q1.csv`, columns `name,avg_height`: among players with at least 20 runs started in December
   2026, the 5 with the highest average height over those December runs, rounded to 1 decimal. Highest
   average first; ties by name A to Z.
2. `answers/q2.csv`, columns `country,players,runs`: for every country, how many players it has and how
   many runs they made in total (players who never played count as players). Most runs first; ties by
   country A to Z.
3. `answers/q3.csv`, columns `month,runs,avg_minutes`: for each month (by run start, written `YYYY-MM`),
   the number of runs and the average run length in minutes, rounded to 1 decimal. Oldest month first.
4. `answers/q4.csv`, columns `rarity,item,total_qty`: for each item rarity, the item with the highest
   total quantity used over all runs, and that total. Rarity A to Z; if two items tie, the one whose name
   comes first A to Z.
5. `answers/q5.csv`, column `name`: the players who won at least one run in each of the months September,
   October, November and December 2026. A to Z.

Don't change the database.
