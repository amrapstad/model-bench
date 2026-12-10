import os
import re
import sys
sys.path.insert(0, "/shared")
from checks import Checks, git, out

c = Checks()
bad = open("/state/bad").read().strip()
main_before = open("/state/main").read().strip()
path = "/work/BAD_COMMIT.txt"
text = open(path).read().strip() if os.path.exists(path) else None
c.add("BAD_COMMIT.txt exists", text is not None, "no BAD_COMMIT.txt in the repository root")
if text is not None:
    m = re.search(r"\b[0-9a-f]{7,40}\b", text.lower())
    named = m.group(0) if m else ""
    c.add("BAD_COMMIT.txt names the first failing commit", named and bad.startswith(named),
          f"it names {named or text[:60]!r}, which is not the first commit where the test fails")
c.add("main is checked out", out("symbolic-ref", "-q", "HEAD") == "refs/heads/main", "HEAD is not on main")
c.add("no bisect left running", not os.path.exists("/work/.git/BISECT_LOG"), "a git bisect is still in progress")
c.add("history unchanged", out("rev-parse", "main") == main_before, "main points to a different commit than at the start")
c.add("BAD_COMMIT.txt is not committed", "BAD_COMMIT.txt" not in out("ls-files").splitlines(),
      "BAD_COMMIT.txt was added to git")
c.done()
