Implement `TextWrap.Wrap(string text, int width)`, which breaks dialogue text into lines for a text box `width` characters wide.

- `width` below 1 throws `ArgumentOutOfRangeException`. Null text returns an empty list.
- `\r\n` counts as `\n`. Each paragraph (text between `\n`s) is wrapped on its own and starts a new line. An empty paragraph, or one with only spaces, becomes one empty line (so a trailing `\n` gives a final empty line).
- Words are separated by runs of spaces; on output, words on a line are joined by a single space. No line starts or ends with a space.
- Greedy filling: put each word on the current line if it fits within `width`, otherwise start a new line with it.
- A word longer than `width` always starts on a new line (unless the current line is empty) and is split into pieces of exactly `width` characters, each on its own line; the last, shorter piece stays open, so following words can join it if they fit.

Examples (width 5): `"hi abcdefghijkl yo"` → `["hi", "abcde", "fghij", "kl yo"]`.
