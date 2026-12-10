git revert --no-edit "$(git log --format=%H --grep='^Make falling feel snappier$')" >/dev/null
