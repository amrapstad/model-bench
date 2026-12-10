import hashlib
import json
import sys
sys.path.insert(0, "/shared")
from checks import Checks, changed_files, clean_tree, git, out

c = Checks()
before = open("/state/main").read().strip()
final = json.load(open("/state/final.json"))
mid = json.load(open("/state/mid.json"))
kept = git("merge-base", "--is-ancestor", before, "main")[0] == 0
commits = out("rev-list", "--reverse", f"{before}..main").split() if kept else []
c.add("exactly two new commits on main", kept and len(commits) == 2,
      f"main has {len(commits)} new commit(s)" if kept else "main's original history was rewritten")
if len(commits) == 2:
    first, second = commits
    msgs = [out("log", "-1", "--format=%B", h).strip() for h in commits]
    c.add("messages and order are right", msgs == ["docs: fix typos", "feat(enemy): add bat swoop"], f"messages: {msgs}")
    f1, f2 = changed_files(first), changed_files(second)
    c.add("first commit holds only the typo files", f1 == ["README.md", "config.json", "docs/guide.md"], f"it changes {f1}")
    cfg1 = out("show", f"{first}:config.json") + "\n"
    c.add("first commit has only the typo part of config.json", cfg1 == mid["typo_config"],
          "config.json in the first commit is not the old file with just the description fixed"
          + (" (it already has swoop_speed)" if "swoop_speed" in cfg1 else ""))
    c.add("second commit holds the swoop work", f2 == ["config.json", "game/enemy.py", "tests/test_swoop.py"], f"it changes {f2}")
tree_ok = True
bad = []
for path, sha in final.items():
    code, text = git("show", f"main:{path}")
    if code != 0 or hashlib.sha1((text + "\n").encode()).hexdigest() != sha:
        bad.append(path)
c.add("all the work is committed unchanged", not bad, f"these files on main differ from the work that was left: {bad}")
ok, status = clean_tree()
c.add("nothing left uncommitted", ok and out("symbolic-ref", "-q", "HEAD") == "refs/heads/main", f"status: {status}")
c.done()
