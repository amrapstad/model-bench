The current folder is a Git repository for a small game. Two feature branches both changed the
function `compute_damage` in `game/damage.py`:

- `feature/combo` adds a combo bonus: each combo step adds 10% damage (rounded down).
- `feature/crit` adds critical hits: a critical hit doubles the damage.

Merge both branches into `main` so that `main` has both features. Where they conflict, combine them:
the function must take `compute_damage(attack, defense, combo=0, crit=False)`, apply the combo bonus
first and then double the result for a critical hit. Keep every test from both branches passing
(`python3 -m unittest discover -s tests`).

Merge the branches (both must be part of `main`'s history); don't change the feature branches. When
you finish, `main` must be checked out, with no merge in progress and nothing uncommitted.
