"""Rule checks for Part A. Each check takes the reply text (and the rule's arguments) and returns
(passed, note). Only the visible answer is checked, never the thinking."""
import json
import re

_WORD = re.compile(r"[A-Za-zÀ-ÿ0-9']+")
_FENCE = re.compile(r"```")
_MD = re.compile(r"(^|\n)\s*(#{1,6}\s|[*-]\s|\d+[.)]\s)|\*\*|__|`|\[[^\]]*\]\(")


def lines(text: str) -> list[str]:
    return [l.rstrip() for l in text.strip().splitlines() if l.strip()]


def words(text: str) -> list[str]:
    return _WORD.findall(text)


def sentences(text: str) -> list[str]:
    parts = re.split(r"(?<=[.!?])\s+", text.strip())
    return [p for p in parts if _WORD.search(p)]


def _json(text: str):
    try:
        return True, json.loads(text.strip())
    except ValueError:
        return False, None


def json_only(text, **_):
    ok, _v = _json(text)
    return ok, "" if ok else "the reply is not only JSON"


def json_keys(text, keys, **_):
    ok, v = _json(text)
    if not ok or not isinstance(v, dict):
        return False, "not a JSON object"
    return set(v) == set(keys), f"keys {sorted(v)}"


def json_number(text, key, **_):
    ok, v = _json(text)
    return ok and isinstance(v, dict) and isinstance(v.get(key), (int, float)) and not isinstance(v.get(key), bool), \
        f"{key} must be a number"


def json_equals(text, value, **_):
    ok, v = _json(text)
    return ok and v == value, f"got {v!r}"


def numbered_exact(text, count, **_):
    items = [l for l in lines(text) if re.match(r"^\s*\d+[.)]\s+\S", l)]
    numbers = [int(re.match(r"^\s*(\d+)", l).group(1)) for l in items]
    return numbers == list(range(1, count + 1)), f"{len(items)} numbered items"


def only_numbered(text, **_):
    others = [l for l in lines(text) if not re.match(r"^\s*\d+[.)]\s+\S", l)]
    return not others, f"{len(others)} other line(s)"


def bullets_exact(text, count, **_):
    items = [l for l in lines(text) if re.match(r"^\s*-\s+\S", l)]
    return len(items) == count, f"{len(items)} bullets"


def word_max(text, n, **_):
    return len(words(text)) <= n, f"{len(words(text))} words"


def word_min(text, n, **_):
    return len(words(text)) >= n, f"{len(words(text))} words"


def no_markdown(text, **_):
    return not _MD.search(text), "Markdown found" if _MD.search(text) else ""


def contains(text, word, **_):
    return re.search(rf"\b{re.escape(word)}", text, re.I) is not None, f"'{word}' missing"


def not_contains(text, word, **_):
    return re.search(rf"\b{re.escape(word)}\b", text, re.I) is None, f"'{word}' used"


def no_char(text, char, **_):
    return char.lower() not in text.lower(), f"'{char}' used"


def sentence_count(text, n=None, low=None, high=None, **_):
    c = len(sentences(text))
    if n is not None:
        return c == n, f"{c} sentences"
    return low <= c <= high, f"{c} sentences"


def last_line(text, value, **_):
    ls = lines(text)
    return bool(ls) and ls[-1].strip() == value, f"last line {ls[-1] if ls else ''!r}"


def first_line_starts(text, prefix, **_):
    return text.lstrip().startswith(prefix), "wrong start"


def headings_exact(text, names, **_):
    found = [m.group(1).strip() for m in re.finditer(r"^##\s+(.+)$", text, re.M)]
    others = re.findall(r"^#(?!#\s)|^###", text, re.M)
    return found == names and not others, f"headings {found}"


def no_code(text, **_):
    code = _FENCE.search(text) or re.search(r"^\s*(public|static|int|return|using)\b.*[;{]\s*$", text, re.M)
    return code is None, "code found"


ENGLISH = {"the", "and", "is", "you", "to", "a", "of", "can", "it", "that", "for", "in", "numbers", "add"}
NORWEGIAN = {"og", "ikke", "jeg", "det", "er", "kan", "en", "som", "til", "på", "med", "tall", "funksjon", "du"}


def english(text, **_):
    ws = [w.lower() for w in words(text)]
    en = sum(w in ENGLISH for w in ws)
    no = sum(w in NORWEGIAN and w not in ENGLISH for w in ws)
    return en >= 3 and no <= en / 4, f"English words {en}, Norwegian words {no}"


def one_line(text, **_):
    return len(lines(text)) == 1, f"{len(lines(text))} lines"


def comma_items(text, count, one_word=True, **_):
    items = [i.strip() for i in text.strip().split(",")]
    ok = len(items) == count and all(items) and (not one_word or all(len(words(i)) == 1 for i in items))
    return ok, f"items {items}"


def all_caps(text, **_):
    letters = [c for c in text if c.isalpha()]
    return bool(letters) and all(c.isupper() for c in letters), "lower-case letters found"


def md_table(text, columns, rows, **_):
    ls = lines(text)
    if len(ls) < 2 or not all(l.strip().startswith("|") for l in ls):
        return False, "not only a table"
    cells = lambda l: [c.strip() for c in l.strip().strip("|").split("|")]
    header = cells(ls[0])
    data = [l for l in ls[2:]]
    sep_ok = re.match(r"^\|?\s*:?-{3,}", ls[1]) is not None
    return header == columns and sep_ok and len(data) == rows, f"header {header}, {len(data)} rows"


def exact_lines(text, values, **_):
    got = [l.strip() for l in lines(text)]
    return got == values, f"lines {got}"


def starts_with(text, value, **_):
    return text.strip().startswith(value), "doesn't start with the given sentence"


def one_of(text, values, **_):
    v = text.strip().rstrip(".!").strip()
    return v in values, f"got {v!r}"


def regex_full(text, pattern, **_):
    return re.fullmatch(pattern, text.strip()) is not None, "doesn't match the template"


def only_code_block(text, **_):
    t = text.strip()
    return t.startswith("```") and t.endswith("```") and len(_FENCE.findall(t)) == 2, "text outside one code block"


def no_comments(text, **_):
    return "//" not in text and "/*" not in text, "comment found"


CHECKS = {name: fn for name, fn in globals().items() if callable(fn) and not name.startswith("_")
          and name not in ("lines", "words", "sentences")}
