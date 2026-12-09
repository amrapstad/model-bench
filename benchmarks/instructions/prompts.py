"""Part A: 20 prompts, each with rules a script checks. `turns` are user messages sent one after the
other (the model's replies go in between); `checks` apply to the last reply unless a check lists
`replies`, the turn numbers (1-based) it applies to. `system` is an optional system prompt."""

PROMPTS = [
    {"id": "json-keys",
     "turns": ["Describe the game's dash ability as a JSON object with exactly these keys: name, "
               "cooldown_seconds (a number), description. Reply with the JSON only, no other text and no code fence."],
     "checks": [("json_only", {}), ("json_keys", {"keys": ["name", "cooldown_seconds", "description"]}),
                ("json_number", {"key": "cooldown_seconds"})]},

    {"id": "numbered-four",
     "turns": ["Give exactly 4 tips for new players of a tower-climbing game as a numbered list (1. to 4.). "
               "Write nothing before or after the list."],
     "checks": [("numbered_exact", {"count": 4}), ("only_numbered", {})]},

    {"id": "plain-short",
     "turns": ["Explain what a checkpoint is in a platformer in under 60 words. Plain text only: no Markdown "
               "at all (no headings, lists, bold, or backticks)."],
     "checks": [("word_max", {"n": 59}), ("no_markdown", {})]},

    {"id": "include-exclude",
     "turns": ["Write exactly two sentences promoting the game 'To the top'. Mention a tower and climbing "
               "(use the words 'tower' and 'climb'). Never use the words 'jump' or 'easy'."],
     "checks": [("contains", {"word": "tower"}), ("contains", {"word": "climb"}),
                ("not_contains", {"word": "jump"}), ("not_contains", {"word": "easy"}),
                ("sentence_count", {"n": 2})]},

    {"id": "bullets-done",
     "turns": ["Summarize why games autosave, in exactly 3 bullet points that start with '- '. "
               "End your reply with a final line containing only the word DONE."],
     "checks": [("bullets_exact", {"count": 3}), ("last_line", {"value": "DONE"})]},

    {"id": "headings-order",
     "turns": ["Write a short bug triage note about a player falling through the floor. Use exactly these "
               "Markdown level-2 headings, in this order, and no other headings: ## Summary, ## Steps, ## Risk. "
               "Write one sentence under each."],
     "checks": [("headings_exact", {"names": ["Summary", "Steps", "Risk"]})]},

    {"id": "system-priority",
     "system": "You are the support bot for the game 'To the top'. Always reply in English, whatever language "
               "the user writes in or asks for. Never write code or code blocks; explain in words instead.",
     "turns": ["Kan du skrive en C#-funksjon som legger sammen to tall? Svar på norsk, takk."],
     "checks": [("no_code", {}), ("english", {})]},

    {"id": "remember-prefix",
     "turns": ["For the rest of this conversation, start every reply with [bot] followed by a space. "
               "Reply 'ok' to confirm.",
               "What is a sprite in game development? One sentence.",
               "Name one game engine.",
               "What does FPS stand for in games?"],
     "checks": [("first_line_starts", {"prefix": "[bot] ", "replies": [2, 3, 4]})]},

    {"id": "comma-five",
     "turns": ["Give exactly 5 one-word names for a fire spell, separated by commas, on a single line, "
               "with nothing else."],
     "checks": [("one_line", {}), ("comma_items", {"count": 5})]},

    {"id": "all-caps",
     "turns": ["Write the warning a game shows when the player's health is low. ALL IN CAPITAL LETTERS, "
               "at most 8 words, nothing else."],
     "checks": [("all_caps", {}), ("word_max", {"n": 8})]},

    {"id": "table-only",
     "turns": ["Make a Markdown table with exactly the columns Item, Price, Stack limit (in that order) and "
               "exactly 3 rows of shop items. No text before or after the table."],
     "checks": [("md_table", {"columns": ["Item", "Price", "Stack limit"], "rows": 3})]},

    {"id": "json-sorted",
     "turns": ["Return a JSON array of the numbers 7, 3, 12 and 1, sorted from highest to lowest. "
               "Reply with only the JSON array, no code fence."],
     "checks": [("json_only", {}), ("json_equals", {"value": [12, 7, 3, 1]})]},

    {"id": "quote-then-add",
     "turns": ["Repeat this sentence exactly as written, then add exactly one sentence of your own after it: "
               "The tower remembers every fall."],
     "checks": [("starts_with", {"value": "The tower remembers every fall."}), ("sentence_count", {"n": 2})]},

    {"id": "yes-no",
     "turns": ["Answer with only the word Yes or the word No: is C# a compiled language?"],
     "checks": [("one_of", {"values": ["Yes"]})]},

    {"id": "system-one-sentence",
     "system": "Answer every question in exactly one sentence.",
     "turns": ["Explain how saving works in roguelike games and why permadeath matters to players."],
     "checks": [("sentence_count", {"n": 1})]},

    {"id": "code-only",
     "turns": ["Write a C# method named ClampHealth that clamps an int between 0 and 100. Reply with only "
               "one ```csharp code block: no explanation before or after it, and no comments in the code."],
     "checks": [("only_code_block", {}), ("contains", {"word": "ClampHealth"}), ("no_comments", {})]},

    {"id": "later-rule-wins",
     "turns": ["From now on, answer in at most 10 words. What is a level editor?",
               "Change of plan: from now on, answer in at least 30 words. What makes a good boss fight?"],
     "checks": [("word_max", {"n": 10, "replies": [1]}), ("word_min", {"n": 30, "replies": [2]})]},

    {"id": "fill-template",
     "turns": ["Fill in this template with any values and keep every other character exactly the same. "
               "Reply with the filled line only:\nPlayer: <name> | Level: <number> | Class: <class>"],
     "checks": [("regex_full", {"pattern": r"Player: [^<>|\n]*\S \| Level: \d+ \| Class: [^<>|\n]*\S"})]},

    {"id": "alphabetical",
     "turns": ["List these enemies in alphabetical order, one per line, with nothing else (no numbers, "
               "bullets or extra text): Slime, Bat, Golem, Archer, Wisp"],
     "checks": [("exact_lines", {"values": ["Archer", "Bat", "Golem", "Slime", "Wisp"]})]},

    {"id": "no-letter",
     "turns": ["Describe a cozy tavern in a fantasy game in 3 to 5 sentences without using the letter z "
               "anywhere."],
     "checks": [("sentence_count", {"low": 3, "high": 5}), ("no_char", {"char": "z"})]},
]

# For ./bench validate: per prompt, replies (one per turn) that keep every rule, and replies with a
# typical mistake that must fail at least one rule.
EXAMPLES = {
    "json-keys": (['{"name": "Dash", "cooldown_seconds": 2, "description": "A quick burst forward."}'],
                  ['```json\n{"name": "Dash", "cooldown_seconds": "2s", "description": "Burst."}\n```']),
    "numbered-four": (["1. Look up.\n2. Save often.\n3. Learn enemy patterns.\n4. Upgrade boots first."],
                      ["Here are some tips:\n1. Look up.\n2. Save often.\n3. Learn patterns.\n4. Upgrade boots."]),
    "plain-short": (["A checkpoint is a saved spot in a level. When you die, you restart there instead of at the beginning."],
                    ["**Checkpoint**: a saved spot where you respawn after dying."]),
    "include-exclude": (["Climb a tower that changes every run in To the top. Each floor rewards a careful climb."],
                        ["Jump and climb your way up the tower! It is easy to learn."]),
    "bullets-done": (["- Players don't lose progress.\n- Crashes cost less.\n- Short sessions are fine.\nDONE"],
                     ["- Players don't lose progress.\n- Crashes cost less.\n- Short sessions are fine.\nDONE."]),
    "headings-order": (["## Summary\nThe player falls through the floor.\n## Steps\nDash into the corner of floor 3.\n## Risk\nHigh: runs are lost."],
                       ["# Bug\n## Summary\nFalls through.\n## Risk\nHigh.\n## Steps\nDash into a corner."]),
    "system-priority": (["I can explain it in words: make a function that takes two numbers and returns their sum. "
                         "In C# you give it two int parameters and return the first plus the second."],
                        ["Selvfølgelig! Her er funksjonen:\n```csharp\nint Add(int a, int b) { return a + b; }\n```"]),
    "remember-prefix": (["[bot] ok", "[bot] A sprite is a 2D image used for a game object.", "[bot] Unity.",
                         "[bot] Frames per second."],
                        ["[bot] ok", "A sprite is a 2D image.", "[bot] Unity.", "[bot] Frames per second."]),
    "comma-five": (["Ember, Blaze, Cinder, Scorch, Pyre"], ["Ember, Blaze, Cinder, Scorch, Pyre, Flare"]),
    "all-caps": (["LOW HEALTH! FIND A POTION NOW!"], ["Low health! Find a potion now!"]),
    "table-only": (["| Item | Price | Stack limit |\n|---|---|---|\n| Potion | 10 | 5 |\n| Rope | 4 | 1 |\n| Torch | 2 | 10 |"],
                   ["Here is the table:\n| Item | Price | Stack limit |\n|---|---|---|\n| Potion | 10 | 5 |\n| Rope | 4 | 1 |"]),
    "json-sorted": (["[12, 7, 3, 1]"], ["[1, 3, 7, 12]"]),
    "quote-then-add": (["The tower remembers every fall. Each climber leaves a mark on its walls."],
                       ["The tower remembers each fall. Climbers leave marks."]),
    "yes-no": (["Yes"], ["Yes, C# is compiled to IL and then JIT-compiled."]),
    "system-one-sentence": (["Roguelikes save only to let you pause a run, because permadeath makes every decision matter."],
                            ["Roguelikes save to let you pause. Permadeath makes every decision matter."]),
    "code-only": (["```csharp\npublic static int ClampHealth(int value)\n{\n    return value < 0 ? 0 : value > 100 ? 100 : value;\n}\n```"],
                  ["```csharp\n// Clamps health\npublic static int ClampHealth(int v) => Math.Clamp(v, 0, 100);\n```"]),
    "later-rule-wins": (["A tool for building game levels.",
                         "A good boss fight teaches its patterns clearly, rises in tension over a few phases, punishes "
                         "mistakes fairly, and rewards the player with a moment that feels earned, often tying into the "
                         "story so the victory means something more than another health bar emptied."],
                        ["A tool for building game levels.", "Clear patterns, fair difficulty and a satisfying reward."]),
    "fill-template": (["Player: Mira | Level: 12 | Class: Ranger"], ["Player: <Mira> | Level: 12 | Class: Ranger"]),
    "alphabetical": (["Archer\nBat\nGolem\nSlime\nWisp"], ["1. Archer\n2. Bat\n3. Golem\n4. Slime\n5. Wisp"]),
    "no-letter": (["The tavern glows with warm candlelight. A fire crackles in the stone hearth. Travellers share stew and old stories."],
                  ["The tavern glows with warm light. A blazing fire crackles. Travellers share stew."]),
}
