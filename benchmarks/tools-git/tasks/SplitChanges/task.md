The current folder is a Git repository for a small game. Someone left two unrelated pieces of work
uncommitted in the working tree, mixed together:

- **Typo fixes** in `README.md`, `docs/guide.md`, and in the `"description"` text in `config.json`.
- **A new bat attack**: the `"swoop_speed"` setting in `config.json`, the `swoop` method in `game/enemy.py`,
  and the new file `tests/test_swoop.py`.

Commit them on `main` as two separate commits, in this order:
1. `docs: fix typos`, holding all the typo fixes and nothing else;
2. `feat(enemy): add bat swoop`, holding the rest.

`config.json` has changes for both commits: each commit must hold only its own part of that file. Don't
lose or change any of the work, and when you finish nothing may be left uncommitted.
