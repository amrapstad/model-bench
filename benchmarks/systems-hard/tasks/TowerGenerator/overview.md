# Feature: seeded tower generator

The game in this folder (read `README.md` first) only has hand-made towers
(`src/World/TowerBuilder.cs`). This feature adds towers generated from a seed: the same seed and
difficulty always give exactly the same tower, so players can share seeds. It comes in four steps:

1. **Difficulty rules**: which enemies, how many, and where the bosses are, per floor.
2. **The generator**: floors with enemies, deterministic from the seed.
3. **Pickups** on generated floors.
4. **Hooking it into the game**: starting a generated run, scoring it, and showing the seed.

All randomness must come from the game's own `Rng` class (`src/Rng.cs`), never from
`System.Random`, the clock or anything else, so towers are the same on every machine.

The existing tests in `tests/` must keep passing at every step.
