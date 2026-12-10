SELECT p.name, COUNT(*) AS wins, MAX(r.height) AS best
FROM runs r JOIN players p ON p.id = r.player_id
WHERE r.outcome = 'won' AND r.started_at >= '2026-12-24'
GROUP BY p.id
ORDER BY best DESC, p.name
LIMIT 20;
