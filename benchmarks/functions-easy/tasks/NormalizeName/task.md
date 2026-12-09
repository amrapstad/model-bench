Implement `Names.Normalize(string name)`, which cleans up a player name before it is saved.

1. Remove every character that is not a letter, a digit or whitespace.
2. Trim, and turn every run of whitespace (spaces, tabs) inside the name into a single space.
3. Each word starts with an upper-case letter; the rest of the word is lower case (use the invariant culture).
4. If the result is longer than 16 characters, cut it to 16 and remove any trailing space.
5. If nothing is left (or the input is null), return `Player`.

Examples: `"  aNNa   lee "` → `"Anna Lee"`, `"x_x!!"` → `"Xx"`, `"!!!"` → `"Player"`.
