# Applies the reference solution to a copy of the starter (used by ./bench validate).
def apply(ws):
    p = ws / "src" / "Inventory.cs"
    s = p.read_text()
    s = s.replace("        public int Count(string name)",
                  "        public int TotalWeight()\n        {\n            int total = 0;\n"
                  "            foreach (var slot in slots.Values) total += slot.item.Weight * slot.quantity;\n"
                  "            return total;\n        }\n\n        public int Count(string name)")
    p.write_text(s)


def apply_wrong(ws):
    # Typical mistake: also "helpfully" uses the new method in Shop.cs.
    apply(ws)
    p = ws / "src" / "Shop.cs"
    p.write_text(p.read_text().replace("            if (coins < price) return false;",
        "            if (coins < price) return false;\n            if (inventory.TotalWeight() + item.Weight > MaxCarryWeight) return false;"))
