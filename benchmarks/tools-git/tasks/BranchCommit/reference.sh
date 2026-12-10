git switch -q -c feature/double-jump
sed -i 's/"max_jumps": 1/"max_jumps": 2/' config/player.json
git commit -q -am "feat(player): allow double jump"
