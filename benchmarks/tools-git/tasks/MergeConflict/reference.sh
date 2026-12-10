git merge -q --no-edit feature/combo
git merge -q --no-edit feature/crit || true
cat > game/damage.py <<'PY'
"""Damage rules."""


def compute_damage(attack, defense, combo=0, crit=False):
    """Damage of one hit: attack minus defense, but at least 1.
    Each combo step adds 10% (rounded down); a critical hit then doubles it."""
    damage = max(1, attack - defense)
    damage = damage * (10 + combo) // 10
    if crit:
        damage *= 2
    return damage
PY
git add game/damage.py
git commit -q --no-edit
