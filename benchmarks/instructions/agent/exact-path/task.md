Create a class `ScoreFormatter` for the score display.

- Put it in a new file at exactly `src/Ui/ScoreFormatter.cs`, in the namespace `Game.Core.Ui`.
- `public static class ScoreFormatter` with one method `public static string Format(int score)` that writes the score with its digits in groups of three, separated by a single space: `12345` → `"12 345"`, `1000000` → `"1 000 000"`, `999` → `"999"`, `0` → `"0"`, `-1000` → `"-1 000"`.

Limits:
- Create exactly this one new file, at exactly that path. Change no existing file.
- Do not add NuGet packages and do not edit `src/Game.Core.csproj`.
- Every public method you write must have a `/// <summary>` doc comment directly above it.
- Do not change anything in `tests/`.
