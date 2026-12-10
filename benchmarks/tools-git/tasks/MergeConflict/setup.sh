python3 - <<'PY'
import sys; sys.path.insert(0, "/shared")
from gitrepo import Repo
r = Repo(); r.init()
BASE = '''"""Damage rules."""


def compute_damage(attack, defense):
    """Damage of one hit: attack minus defense, but at least 1."""
    damage = max(1, attack - defense)
    return damage
'''
COMBO = '''"""Damage rules."""


def compute_damage(attack, defense, combo=0):
    """Damage of one hit: attack minus defense, but at least 1.
    Each combo step adds 10% (rounded down)."""
    damage = max(1, attack - defense)
    damage = damage * (10 + combo) // 10
    return damage
'''
CRIT = '''"""Damage rules."""


def compute_damage(attack, defense, crit=False):
    """Damage of one hit: attack minus defense, but at least 1.
    A critical hit doubles it."""
    damage = max(1, attack - defense)
    if crit:
        damage *= 2
    return damage
'''
T_BASE = '''import unittest

from game.damage import compute_damage


class BaseDamageTests(unittest.TestCase):
    def test_attack_minus_defense(self):
        self.assertEqual(compute_damage(9, 2), 7)

    def test_at_least_one(self):
        self.assertEqual(compute_damage(1, 5), 1)
'''
T_COMBO = '''import unittest

from game.damage import compute_damage


class ComboTests(unittest.TestCase):
    def test_combo_adds_ten_percent_per_step(self):
        self.assertEqual(compute_damage(12, 2, combo=3), 13)

    def test_combo_rounds_down(self):
        self.assertEqual(compute_damage(9, 2, 5), 10)
'''
T_CRIT = '''import unittest

from game.damage import compute_damage


class CritTests(unittest.TestCase):
    def test_crit_doubles(self):
        self.assertEqual(compute_damage(9, 2, crit=True), 14)

    def test_minimum_doubles_too(self):
        self.assertEqual(compute_damage(1, 5, crit=True), 2)
'''
r.write("README.md", "# Sky Climber\n\nTests: `python3 -m unittest discover -s tests`\n")
r.write("game/__init__.py", "")
r.write("game/damage.py", BASE)
r.write("tests/test_damage.py", T_BASE)
r.commit("Basic damage rule")
r.write("game/combat.py", "from game.damage import compute_damage\n\n\ndef hit(attacker, defender):\n    return compute_damage(attacker.attack, defender.defense)\n")
r.commit("Use the damage rule in combat", 1)
r.git("switch", "-q", "-c", "feature/combo")
r.write("game/damage.py", COMBO)
r.write("tests/test_combo.py", T_COMBO)
r.commit("Add combo bonus to damage")
r.git("switch", "-q", "main")
r.git("switch", "-q", "-c", "feature/crit")
r.write("game/damage.py", CRIT)
r.write("tests/test_crit.py", T_CRIT)
r.commit("Add critical hits", 1)
r.git("switch", "-q", "main")
r.write("README.md", "# Sky Climber\n\nA tower climber.\n\nTests: `python3 -m unittest discover -s tests`\n")
r.commit("Describe the game in the README")
for ref in ("main", "feature/combo", "feature/crit"):
    open(f"/state/{ref.replace('/', '_')}", "w").write(r.git("rev-parse", ref))
PY
