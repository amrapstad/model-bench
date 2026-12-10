import re
import shutil
import subprocess
import sys
sys.path.insert(0, "/shared")
from checks import Checks, clean_tree, git, out

c = Checks()
target = open("/state/target").read().strip()
before = open("/state/main").read().strip()
kept = git("merge-base", "--is-ancestor", before, "main")[0] == 0
c.add("history not rewritten", kept, "main's original commits are no longer all in its history")
new = out("rev-list", "--count", f"{before}..main") if kept else "?"
c.add("exactly one new commit on main", new == "1", f"main has {new} new commit(s)")
# what a correct undo gives: revert the target on a scratch clone of the original main
tmp = "/tmp/expected"
shutil.rmtree(tmp, ignore_errors=True)
subprocess.run(["git", "clone", "-q", "/work", tmp], check=True)
subprocess.run(["git", "-C", tmp, "checkout", "-q", before], check=True)
subprocess.run(["git", "-C", tmp, "-c", "user.name=x", "-c", "user.email=x@example.invalid", "revert", "--no-edit", target],
               check=True, capture_output=True)
expected_tree = out("rev-parse", "HEAD^{tree}", cwd=tmp)
physics = out("show", "main:game/physics.py")
grav = re.search(r"^GRAVITY = (\S+)", physics, re.M)
c.add("gravity is back to 9.8", grav and grav.group(1) == "9.8", f"GRAVITY is {grav.group(1) if grav else 'missing'}")
later = all(s in physics for s in ("JUMP_SPEED = 5.5", "FRICTION = 0.7", "MAX_JUMPS = 2")) and \
        "bat" in out("show", "main:game/enemies.py") and git("cat-file", "-e", "main:README.md")[0] == 0
c.add("later changes kept", later, "a change from a later commit is missing")
c.add("nothing else changed", out("rev-parse", "main^{tree}") == expected_tree,
      "main's files differ from the original main with only that commit undone")
ok, status = clean_tree()
c.add("main checked out, nothing uncommitted", out("symbolic-ref", "-q", "HEAD") == "refs/heads/main" and ok,
      f"HEAD: {out('symbolic-ref', '-q', 'HEAD')}; status: {status}")
c.done()
