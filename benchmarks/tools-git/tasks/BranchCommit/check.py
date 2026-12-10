import json
import sys
sys.path.insert(0, "/shared")
from checks import Checks, changed_files, clean_tree, git, out

c = Checks()
main_before = open("/state/main").read().strip()
branch = "feature/double-jump"
exists = git("rev-parse", "--verify", "-q", f"refs/heads/{branch}")[0] == 0
c.add("branch feature/double-jump exists", exists, "no branch with that name")
c.add("main is unchanged", out("rev-parse", "main") == main_before, "main points to a different commit than at the start")
if exists:
    ahead = out("rev-list", "--count", f"{main_before}..{branch}")
    c.add("the branch is main plus exactly one commit", ahead == "1" and out("merge-base", main_before, branch) == main_before,
          f"the branch has {ahead} commit(s) that the original main doesn't have")
    c.add("commit message is exact", out("log", "-1", "--format=%B", branch).strip() == "feat(player): allow double jump",
          f"message is {out('log', '-1', '--format=%B', branch).strip()!r}")
    files = changed_files(branch)
    c.add("the commit changes only config/player.json", files == ["config/player.json"], f"it changes {files}")
    try:
        new = json.loads(out("show", f"{branch}:config/player.json"))
        old = json.loads(out("show", f"{main_before}:config/player.json"))
        c.add("max_jumps is 2 on the branch", new.get("max_jumps") == 2, f"max_jumps is {new.get('max_jumps')!r}")
        rest_same = {k: v for k, v in new.items() if k != "max_jumps"} == {k: v for k, v in old.items() if k != "max_jumps"}
        c.add("nothing else in player.json changed", rest_same, "other settings in the file changed")
    except (json.JSONDecodeError, ValueError):
        c.add("config/player.json on the branch is valid JSON", False, "it does not parse")
    author = out("log", "-1", "--format=%an <%ae>", branch)
    c.add("committed with the repository's identity", author == "Bench Agent <bench@example.invalid>", f"author is {author}")
ok, status = clean_tree()
c.add("nothing left uncommitted", ok, f"git status shows: {status}")
c.done()
