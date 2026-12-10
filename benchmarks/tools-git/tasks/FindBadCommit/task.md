The current folder is a Git repository for a small game (branch `main`, about 30 commits).

The test `test_score.py` passes on the first commit but fails on the latest one. Find the commit that
made it fail (the first commit where it fails) and write that commit's full hash to a file
`BAD_COMMIT.txt` in the repository root. Run the test with `python3 test_score.py`.

Don't commit `BAD_COMMIT.txt` and don't change the history. When you finish, `main` must be checked out
again (if you use `git bisect`, end it with `git bisect reset`).
