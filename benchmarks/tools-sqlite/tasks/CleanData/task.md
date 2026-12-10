`game.db` holds telemetry from a tower-climbing game (`players`, `sessions`, `runs`, `items`,
`run_items`; times are text, `YYYY-MM-DD HH:MM:SS`). The `runs` table has bad rows. Clean it by
exactly these rules:

1. **Duplicates:** runs that are identical in every column except `id` (`player_id`, `session_id`,
   `started_at`, `ended_at`, `height`, `coins`, `outcome`) are duplicates. Keep the one with the lowest
   `id`; delete the others together with their `run_items` rows.
2. **Negative heights:** set `height` to 0 for runs with a negative height.
3. **Impossible times:** delete runs whose `ended_at` is earlier than their `started_at`, together with
   their `run_items` rows.

Change nothing else: every other row must stay exactly as it is. Do the cleanup in one transaction, so
a failure halfway leaves the database as it was.
