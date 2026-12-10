python3 - <<'PY'
import sys; sys.path.insert(0, "/shared")
from gitrepo import Repo
r = Repo(); r.init()
r.write("README.md", "# Sky Climber\n\nA small platformer. Settings live in `config/`.\n")
r.write("config/player.json", '{\n  "speed": 6.0,\n  "jump_height": 3.5,\n  "max_jumps": 1,\n  "lives": 3\n}\n')
r.write("src/player.py", "import json\n\n\ndef load_player(path='config/player.json'):\n    with open(path) as f:\n        return json.load(f)\n")
r.commit("Initial project")
r.write("config/enemies.json", '{\n  "slime": {"hp": 6},\n  "bat": {"hp": 4}\n}\n')
r.commit("Add enemy settings", 1)
r.write("config/player.json", '{\n  "speed": 6.5,\n  "jump_height": 3.5,\n  "max_jumps": 1,\n  "lives": 3\n}\n')
r.commit("Make the player a bit faster")
open("/state/main", "w").write(r.git("rev-parse", "main"))
PY
