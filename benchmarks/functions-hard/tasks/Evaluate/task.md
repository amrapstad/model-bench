Implement `Calculator.Evaluate(string expression)`, used by the in-game debug console.

- Whole numbers (`long`) with `+`, `-`, `*`, `/` and parentheses. Spaces between numbers, operators and parentheses are ignored, but a space never joins digits: `2 3` is two numbers in a row, not 23.
- Normal precedence: `*` and `/` before `+` and `-`; operators of the same level go left to right (`8-3-2` = 3, `16/4/2` = 2).
- Unary minus is allowed in front of a number, a parenthesis or another unary minus: `-3`, `2*-3`, `-(2+3)`, `--3` = 3. There is no unary plus.
- Division truncates toward zero, like C#'s `/` on integers: `7/-2` = -3.
- Division by zero throws `DivideByZeroException`.
- Anything malformed throws `FormatException`: an empty or blank string, a missing number (`2+`), unbalanced parentheses (`(2`, `2)`, `()`), two numbers in a row (`2 3`), or any other character (`2a`, `1.5`).
