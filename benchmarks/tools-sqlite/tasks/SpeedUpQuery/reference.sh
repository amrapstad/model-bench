echo "CREATE INDEX runs_outcome_started ON runs(outcome, started_at);" > index.sql
sqlite3 game.db < index.sql
