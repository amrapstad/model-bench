"""A tiny PDF writer (standard library only): headings, wrapped text, tables, page breaks.

Enough for the run reports; uses the built-in Helvetica fonts, so no font files are needed.
"""
import zlib

PAGE_W, PAGE_H = 595, 842          # A4 in points
MARGIN = 50
WIDTH = PAGE_W - 2 * MARGIN


def _esc(text: str) -> bytes:
    raw = str(text).encode("cp1252", errors="replace")
    return raw.replace(b"\\", b"\\\\").replace(b"(", b"\\(").replace(b")", b"\\)")


def _char_w(size: float, bold: bool) -> float:
    return size * (0.56 if bold else 0.52)          # Helvetica's average glyph width


def _fit(text: str, width: float, size: float, bold: bool) -> str:
    """Cuts text to fit a table cell."""
    room = int(width / _char_w(size, bold))
    return text if len(text) <= room else text[:max(room - 1, 1)] + "…"


def _wrap(text: str, width: float, size: float, bold: bool) -> list[str]:
    room = max(int(width / _char_w(size, bold)), 10)
    lines, line = [], ""
    for word in str(text).split():
        if line and len(line) + 1 + len(word) > room:
            lines.append(line)
            line = word
        else:
            line = f"{line} {word}".strip()
    return lines + [line] if line else lines or [""]


class PDF:
    def __init__(self, title: str):
        self.title = title
        self.pages: list[list[bytes]] = []
        self._new_page()

    def _new_page(self) -> None:
        self.pages.append([])
        self.y = PAGE_H - MARGIN

    def _need(self, height: float) -> None:
        if self.y - height < MARGIN + 20:
            self._new_page()

    def _text_at(self, x: float, y: float, text: str, size: float, bold: bool = False,
                 grey: bool = False) -> None:
        font = "F2" if bold else "F1"
        color = b"0.4 g " if grey else b"0 g "
        self.pages[-1].append(color + b"BT /" + font.encode() + b" %.1f Tf %.1f %.1f Td (" % (size, x, y)
                              + _esc(text) + b") Tj ET")

    def _line(self, x1: float, y1: float, x2: float, y2: float, grey: float = 0.75) -> None:
        self.pages[-1].append(b"%.2f G 0.6 w %.1f %.1f m %.1f %.1f l S" % (grey, x1, y1, x2, y2))

    def heading(self, text: str, size: float = 14) -> None:
        self._need(size * 2.2)
        self.y -= size * 1.4
        self._text_at(MARGIN, self.y, text, size, bold=True)
        self.y -= size * 0.6

    def text(self, text: str, size: float = 10, bold: bool = False, grey: bool = False) -> None:
        for line in _wrap(text, WIDTH, size, bold):
            self._need(size * 1.4)
            self.y -= size * 1.4
            self._text_at(MARGIN, self.y, line, size, bold, grey)

    def space(self, points: float = 8) -> None:
        self.y -= points

    def table(self, headers: list[str], rows: list[list[str]], widths: list[float],
              size: float = 9.5) -> None:
        """widths are fractions of the page width."""
        cols = [w * WIDTH for w in widths]
        row_h = size * 1.7

        def draw(cells, bold):
            self._need(row_h)
            self.y -= row_h
            x = MARGIN
            for cell, w in zip(cells, cols):
                self._text_at(x + 3, self.y + size * 0.5, _fit(str(cell), w - 6, size, bold), size, bold)
                x += w
            self._line(MARGIN, self.y, MARGIN + sum(cols), self.y)

        has_header = any(headers)
        if has_header:
            draw(headers, True)
        for row in rows:
            if self.y - row_h < MARGIN + 20:       # repeat the header on a new page
                self._new_page()
                if has_header:
                    draw(headers, True)
            # A table without a header shows its first column in bold (label: value).
            draw(row, False) if has_header else self._draw_labelled(row, cols, size, row_h)
        self.space(6)

    def _draw_labelled(self, cells, cols, size, row_h) -> None:
        self._need(row_h)
        self.y -= row_h
        x = MARGIN
        for i, (cell, w) in enumerate(zip(cells, cols)):
            self._text_at(x + 3, self.y + size * 0.5, _fit(str(cell), w - 6, size, i == 0), size, i == 0)
            x += w
        self._line(MARGIN, self.y, MARGIN + sum(cols), self.y)

    def save(self, path) -> None:
        objects: list[bytes] = []                  # object n is objects[n-1]

        def add(body: bytes) -> int:
            objects.append(body)
            return len(objects)

        add(b"")                                   # 1: catalog, filled in below
        add(b"")                                   # 2: page tree
        f1 = add(b"<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>")
        f2 = add(b"<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>")
        kids = []
        total = len(self.pages)
        for i, ops in enumerate(self.pages, 1):
            footer = (b"0.4 g BT /F1 8 Tf %d %d Td (" % (MARGIN, MARGIN - 20)
                      + _esc(f"{self.title}  ·  page {i} of {total}") + b") Tj ET")
            stream = zlib.compress(b"\n".join(ops + [footer]))
            content = add(b"<< /Length %d /Filter /FlateDecode >>\nstream\n" % len(stream)
                          + stream + b"\nendstream")
            kids.append(add(b"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 %d %d] "
                            b"/Resources << /Font << /F1 %d 0 R /F2 %d 0 R >> >> /Contents %d 0 R >>"
                            % (PAGE_W, PAGE_H, f1, f2, content)))
        objects[0] = b"<< /Type /Catalog /Pages 2 0 R >>"
        objects[1] = (b"<< /Type /Pages /Count %d /Kids [" % len(kids)
                      + b" ".join(b"%d 0 R" % k for k in kids) + b"] >>")
        info = add(b"<< /Title (" + _esc(self.title) + b") /Producer (model-bench) >>")

        out = bytearray(b"%PDF-1.4\n%\xe2\xe3\xcf\xd3\n")
        offsets = []
        for n, body in enumerate(objects, 1):
            offsets.append(len(out))
            out += b"%d 0 obj\n" % n + body + b"\nendobj\n"
        xref = len(out)
        out += b"xref\n0 %d\n0000000000 65535 f \n" % (len(objects) + 1)
        out += b"".join(b"%010d 00000 n \n" % o for o in offsets)
        out += (b"trailer\n<< /Size %d /Root 1 0 R /Info %d 0 R >>\nstartxref\n%d\n%%%%EOF\n"
                % (len(objects) + 1, info, xref))
        with open(path, "wb") as fh:
            fh.write(out)
