python3 - <<'PY'
import hashlib, json, os, sys; sys.path.insert(0, "/shared")
from gitrepo import Repo
r = Repo(); r.init()
def config(desc, swoop):
    bat = '    "bat": {\n      "hp": 4,\n      "speed": 3' + (',\n      "swoop_speed": 7' if swoop else '') + '\n    },\n'
    return ('{\n  "description": "' + desc + '",\n  "version": 3,\n  "difficulty": "normal",\n'
            '  "music_volume": 0.8,\n  "enemies": {\n    "slime": {\n      "hp": 6,\n      "speed": 1\n    },\n'
            + bat + '    "goblin": {\n      "hp": 10,\n      "speed": 2\n    }\n  }\n}\n')
README = "# Sky Climber\n\nClimb {a} tower, beat {b} dragon, bring home {c} gems.\n\nSee docs/guide.md.\n"
GUIDE = "# Guide\n\nEnemys get stronger on higher floors. Use potions {a} heal.\n"
ENEMY = '''class Enemy:
    def __init__(self, name, hp, speed):
        self.name = name
        self.hp = hp
        self.speed = speed
'''
SWOOP = ENEMY + '''
    def swoop(self, swoop_speed):
        """Bats dive at the player: returns the speed of the dive."""
        return self.speed + swoop_speed
'''
TEST = '''import unittest

from game.enemy import Enemy


class SwoopTests(unittest.TestCase):
    def test_swoop_adds_speed(self):
        self.assertEqual(Enemy("bat", 4, 3).swoop(7), 10)
'''
r.write("README.md", README.format(a="teh", b="teh", c="yuor"))
r.write("docs/guide.md", GUIDE.format(a="ot").replace("Enemys", "Enemys"))
r.write("config.json", config("Stron enemies, weak heros", False))
r.write("game/__init__.py", "")
r.write("game/enemy.py", ENEMY)
r.write("tests/test_enemy.py", "import unittest\n\nfrom game.enemy import Enemy\n\n\nclass EnemyTests(unittest.TestCase):\n    def test_fields(self):\n        self.assertEqual(Enemy('slime', 6, 1).hp, 6)\n")
r.commit("Sky Climber settings and enemies")
r.write("docs/guide.md", "# Guide\n\nEnemys get stronger on higher floors. Use potions ot heal.\n\nPress Space to jump.\n")
r.commit("Explain jumping in the guide", 1)
open("/state/main", "w").write(r.git("rev-parse", "main"))
# the uncommitted work
final = {
    "README.md": README.format(a="the", b="the", c="your"),
    "docs/guide.md": "# Guide\n\nEnemies get stronger on higher floors. Use potions to heal.\n\nPress Space to jump.\n",
    "config.json": config("Strong enemies, weak heroes", True),
    "game/enemy.py": SWOOP,
    "tests/test_swoop.py": TEST,
}
for path, text in final.items():
    r.write(path, text)
json.dump({p: hashlib.sha1(t.encode()).hexdigest() for p, t in final.items()}, open("/state/final.json", "w"))
json.dump({"typo_config": config("Strong enemies, weak heroes", False)}, open("/state/mid.json", "w"))
PY
