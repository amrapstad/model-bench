cp config.json /tmp/config.full
python3 - <<'PY'
import json
mid = json.load(open("/state/mid.json"))
open("config.json", "w").write(mid["typo_config"])
PY
git add README.md docs/guide.md config.json
git commit -q -m "docs: fix typos"
cp /tmp/config.full config.json
git add -A
git commit -q -m "feat(enemy): add bat swoop"
