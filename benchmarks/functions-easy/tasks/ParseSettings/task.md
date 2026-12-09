Implement `Settings.Parse(string text)`, which reads a settings string like `"volume=8; difficulty=2"`.

- Pairs are separated by `;` and written `key=value`. Spaces around keys and values are ignored.
- Keys are case-insensitive and stored in **lower case**.
- Skip a pair when: it has no `=`, it has more than one `=`, its key is empty, or its value isn't a whole number that fits in an `int` (parse with the invariant culture).
- If a key appears more than once, the **last** valid value wins.
- Null or empty text gives an empty dictionary.

Examples: `"A=1;a=2"` → `{a: 2}`, `"x=;y=5"` → `{y: 5}`, `"a=1=2;b=3"` → `{b: 3}`.
