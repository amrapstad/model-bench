import os
import shutil
import subprocess
import sys
sys.path.insert(0, "/shared")
from checks import Checks, clean_tree, git, out

c = Checks()
state = {n: open(f"/state/{n}").read().strip() for n in ("main", "feature_combo", "feature_crit")}
for branch, key in (("feature/combo", "feature_combo"), ("feature/crit", "feature_crit")):
    c.add(f"main contains {branch}", git("merge-base", "--is-ancestor", state[key], "main")[0] == 0,
          f"{branch}'s commit is not part of main's history (merge it; don't copy or rebase it)")
c.add("main still contains its own history", git("merge-base", "--is-ancestor", state["main"], "main")[0] == 0,
      "main's original commits are gone")
c.add("feature branches unchanged",
      out("rev-parse", "feature/combo") == state["feature_combo"] and out("rev-parse", "feature/crit") == state["feature_crit"],
      "a feature branch points to a different commit than at the start")
tracked = out("grep", "-l", "-E", "^(<<<<<<<|=======|>>>>>>>)( |$)", "main", "--").splitlines()
c.add("no conflict markers left", not tracked, f"conflict markers in {tracked}")
tmp = "/tmp/main-tree"
shutil.rmtree(tmp, ignore_errors=True)
os.makedirs(tmp)
subprocess.run(f"git -C /work archive main | tar -x -C {tmp}", shell=True, check=True)
r = subprocess.run([sys.executable, "-m", "unittest", "discover", "-s", "tests"], cwd=tmp, capture_output=True, text=True)
have = all(os.path.exists(f"{tmp}/tests/{f}") for f in ("test_combo.py", "test_crit.py", "test_damage.py"))
c.add("both branches' tests are on main and pass", have and r.returncode == 0,
      ("missing test files from the branches" if not have else r.stderr[-600:]))
shutil.copy("/task/hidden_test.py", f"{tmp}/hidden_test.py")
h = subprocess.run([sys.executable, "hidden_test.py"], cwd=tmp, capture_output=True, text=True)
c.add("combo and crit work together as described", h.returncode == 0, h.stderr[-600:])
merging = os.path.exists("/work/.git/MERGE_HEAD")
ok, status = clean_tree()
c.add("main checked out, no merge in progress, nothing uncommitted",
      out("symbolic-ref", "-q", "HEAD") == "refs/heads/main" and not merging and ok,
      "merge still in progress" if merging else f"HEAD: {out('symbolic-ref', '-q', 'HEAD')}; status: {status}")
c.done()
