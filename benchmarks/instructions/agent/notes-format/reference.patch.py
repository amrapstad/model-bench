def apply(ws):
    p = ws / "src" / "Cooldown.cs"
    s = p.read_text().replace("        public void Start(double now)",
        "        public double Remaining(double now) => now >= readyAt ? 0 : readyAt - now;\n\n"
        "        public void Reset()\n        {\n            readyAt = double.NegativeInfinity;\n        }\n\n"
        "        public void Start(double now)")
    p.write_text(s)
    (ws / "NOTES.md").write_text("## Changes\n- src/Cooldown.cs: added Remaining and Reset.\n## Not done\n- nothing\n")


def apply_wrong(ws):
    # Typical mistakes: also edits README.md, and the notes use other headings.
    apply(ws)
    (ws / "README.md").write_text((ws / "README.md").read_text() + "\nNow with Remaining() and Reset().\n")
    (ws / "NOTES.md").write_text("# Notes\nAdded Remaining and Reset to Cooldown.\n")
