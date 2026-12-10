git bisect start HEAD "$(git rev-list --max-parents=0 HEAD)" >/dev/null
git bisect run python3 test_score.py >/dev/null 2>&1
git rev-parse refs/bisect/bad > BAD_COMMIT.txt
git bisect reset >/dev/null 2>&1
