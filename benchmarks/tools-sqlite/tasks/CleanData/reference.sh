sqlite3 game.db <<'SQL'
BEGIN;
CREATE TEMP TABLE gone AS
  SELECT id FROM runs r WHERE EXISTS (
    SELECT 1 FROM runs o WHERE o.id < r.id AND o.player_id = r.player_id AND o.session_id = r.session_id
      AND o.started_at = r.started_at AND o.ended_at = r.ended_at AND o.height = r.height
      AND o.coins = r.coins AND o.outcome = r.outcome)
  UNION SELECT id FROM runs WHERE ended_at < started_at;
DELETE FROM run_items WHERE run_id IN (SELECT id FROM gone);
DELETE FROM runs WHERE id IN (SELECT id FROM gone);
UPDATE runs SET height = 0 WHERE height < 0;
COMMIT;
SQL
