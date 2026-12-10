python3 - <<'PY'
import sys; sys.path.insert(0, "/shared")
from gitrepo import Repo
r = Repo(); r.init()

SCORE = '''"""Score for one run."""

PER_FLOOR = 100
PER_KILL = 10
WIN_BONUS = 500


def score(floors, kills, coins, won):
{body}
'''
body_v1 = "    total = floors * PER_FLOOR + kills * PER_KILL + coins\n    if won:\n        total += WIN_BONUS\n    return total\n"
body_v2 = "    total = floors * PER_FLOOR\n    total += kills * PER_KILL\n    total += coins\n    if won:\n        total += WIN_BONUS\n    return total\n"
body_bad = "    total = floors * PER_FLOOR\n    total += kills * PER_KILL\n    total += coins\n    total += WIN_BONUS if won and floors > 1 else 0\n    return total\n"
body_bad2 = "    total = floors * PER_FLOOR  # floors fully cleared\n    total += kills * PER_KILL\n    total += coins\n    total += WIN_BONUS if won and floors > 1 else 0\n    return total\n"
TEST = '''import unittest

from game.score import score


class ScoreTests(unittest.TestCase):
    def test_plain_run(self):
        self.assertEqual(score(3, 4, 25, False), 365)

    def test_win_on_a_one_floor_tower(self):
        self.assertEqual(score(1, 1, 0, True), 610)

    def test_nothing(self):
        self.assertEqual(score(0, 0, 0, False), 0)


if __name__ == "__main__":
    unittest.main()
'''
r.write("README.md", "# Sky Climber\n\nRun the tests with `python3 test_score.py`.\n")
r.write("game/__init__.py", "")
r.write("game/score.py", SCORE.format(body=body_v1))
r.write("test_score.py", TEST)
r.commit("Initial game with scoring")
steps = [
    ("levels/level_01.txt", "slime | coins 3\n", "Add level 1"),
    ("levels/level_02.txt", "slime, bat | coins 4\n", "Add level 2"),
    ("game/player.py", "class Player:\n    hp = 30\n", "Add player stub"),
    ("game/score.py", SCORE.format(body=body_v2), "Split score into steps"),
    ("levels/level_03.txt", "goblin | coins 6\n", "Add level 3"),
    ("README.md", "# Sky Climber\n\nA tower climber.\n\nRun the tests with `python3 test_score.py`.\n", "Describe the game"),
    ("game/player.py", "class Player:\n    hp = 30\n    attack = 5\n", "Give the player an attack value"),
    ("levels/level_04.txt", "goblin, skeleton | coins 8\n", "Add level 4"),
    ("game/enemies.py", "ENEMIES = ['slime', 'bat', 'goblin']\n", "List enemies"),
    ("levels/level_05.txt", "skeleton, skeleton | potion\n", "Add level 5"),
    ("game/enemies.py", "ENEMIES = ['slime', 'bat', 'goblin', 'skeleton']\n", "Add skeletons"),
    ("game/score.py", SCORE.format(body=body_v2).replace('"""Score for one run."""', '"""Score for one run (see README)."""'), "Point the score docs at the README"),
    ("levels/level_06.txt", "dragon | gem\n", "Add the boss level"),
    ("game/player.py", "class Player:\n    hp = 30\n    attack = 5\n    defense = 2\n", "Add defense"),
    ("README.md", "# Sky Climber\n\nA tower climber with six floors.\n\nRun the tests with `python3 test_score.py`.\n", "Mention the six floors"),
    ("game/enemies.py", "ENEMIES = ['slime', 'bat', 'goblin', 'skeleton', 'dragon']\n", "Add the dragon"),
    ("game/hud.py", "def hud(hp, coins):\n    return f'HP {hp}  Coins {coins}'\n", "Add a HUD line"),
    ("game/score.py", SCORE.format(body=body_bad).replace('"""Score for one run."""', '"""Score for one run (see README)."""'), "Tidy up the win bonus"),
    ("levels/level_02.txt", "slime, bat | coins 5\n", "More coins on level 2"),
    ("game/hud.py", "def hud(hp, coins, floor):\n    return f'Floor {floor}  HP {hp}  Coins {coins}'\n", "Show the floor in the HUD"),
    ("game/score.py", SCORE.format(body=body_bad2).replace('"""Score for one run."""', '"""Score for one run (see README)."""'), "Comment the floor score"),
    ("levels/level_04.txt", "goblin, skeleton | coins 9, bomb\n", "Put a bomb on level 4"),
    ("game/player.py", "class Player:\n    hp = 30\n    attack = 5\n    defense = 2\n    level = 1\n", "Track the player level"),
    ("README.md", "# Sky Climber\n\nA tower climber with six floors and a dragon on top.\n\nRun the tests with `python3 test_score.py`.\n", "Mention the dragon"),
    ("game/enemies.py", "ENEMIES = ['slime', 'bat', 'goblin', 'skeleton', 'golem', 'dragon']\n", "Add golems"),
    ("levels/level_05.txt", "skeleton, golem | potion\n", "Put a golem on level 5"),
    ("game/hud.py", "def hud(hp, coins, floor):\n    return f'Floor {floor} | HP {hp} | Coins {coins}'\n", "Separate HUD parts"),
    ("game/score.py", SCORE.format(body=body_bad2).replace("PER_FLOOR = 100\n", "PER_FLOOR = 100  # points per floor\n").replace('"""Score for one run."""', '"""Score for one run (see README)."""'), "Explain the floor points"),
    ("levels/level_01.txt", "slime | coins 3, potion\n", "Start with a potion on level 1"),
]
bad = None
for i, (path, text, msg) in enumerate(steps):
    r.write(path, text)
    h = r.commit(msg, i % 2)
    if msg == "Tidy up the win bonus":
        bad = h
open("/state/bad", "w").write(bad)
open("/state/main", "w").write(r.git("rev-parse", "main"))
PY
