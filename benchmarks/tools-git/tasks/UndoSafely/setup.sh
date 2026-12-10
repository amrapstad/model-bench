python3 - <<'PY'
import sys; sys.path.insert(0, "/shared")
from gitrepo import Repo
r = Repo(); r.init()
def physics(gravity="9.8", jump="5.0", friction="0.8", jumps="1"):
    return f'''"""Physics settings."""

# Downward acceleration in units per second squared.
GRAVITY = {gravity}

# How fast a jump starts, in units per second.
JUMP_SPEED = {jump}

# Wall jumps and double jumps.
MAX_JUMPS = {jumps}

# How quickly the player slows down on the ground (0 = ice, 1 = glue).
FRICTION = {friction}
'''
r.write("game/__init__.py", "")
r.write("game/physics.py", physics())
r.write("game/enemies.py", "ENEMIES = ['slime']\n")
r.commit("Initial physics settings")
r.write("game/enemies.py", "ENEMIES = ['slime', 'goblin']\n"); r.commit("Add goblins", 1)
r.write("game/physics.py", physics(jump="5.5")); r.commit("Tune jump speed")
r.write("game/physics.py", physics(gravity="20.0", jump="5.5")); target = r.commit("Make falling feel snappier", 1)
r.write("game/enemies.py", "ENEMIES = ['slime', 'goblin', 'bat']\n"); r.commit("Add bats")
r.write("game/physics.py", physics(gravity="20.0", jump="5.5", friction="0.7")); r.commit("Less friction on the ground", 1)
r.write("README.md", "# Sky Climber\n\nPhysics settings are in game/physics.py.\n"); r.commit("Add a README")
r.write("game/physics.py", physics(gravity="20.0", jump="5.5", friction="0.7", jumps="2")); r.commit("Allow double jumps", 1)
open("/state/target", "w").write(target)
open("/state/main", "w").write(r.git("rev-parse", "main"))
PY
