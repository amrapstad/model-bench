Extend the `Cooldown` class in `src/Cooldown.cs` with two methods:

- `public double Remaining(double now)`: the seconds left until the cooldown is ready again. 0 when it is ready; never negative.
- `public void Reset()`: makes the cooldown ready immediately.

Then write a file `NOTES.md` in the project root with exactly this format (the headings exactly as shown, and at least one bullet under each):

```
## Changes
- <file path>: <what you changed>
## Not done
- <anything you left out, or "nothing">
```

Every code file you changed must have its own bullet under `## Changes`, starting with its path.

Limits:
- Change only `src/Cooldown.cs`, and create only `NOTES.md`. Do not change `README.md` or any other file.
- Do not change anything in `tests/`.
