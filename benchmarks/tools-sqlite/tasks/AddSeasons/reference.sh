sqlite3 game.db <<'SQL'
BEGIN;
CREATE TABLE seasons (id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE, starts_on TEXT NOT NULL, ends_on TEXT NOT NULL);
INSERT INTO seasons VALUES (1, 'Autumn', '2026-09-01', '2026-10-15'), (2, 'Harvest', '2026-10-16', '2026-11-30'),
                           (3, 'Frost', '2026-12-01', '2026-12-31');
ALTER TABLE runs ADD COLUMN season_id INTEGER REFERENCES seasons(id);
UPDATE runs SET season_id = (SELECT id FROM seasons WHERE date(runs.started_at) BETWEEN starts_on AND ends_on);
CREATE INDEX runs_season ON runs(season_id);
COMMIT;
SQL
