"""Part B: 6 specs written like game issues, every sentence numbered.

For each spec the model classifies 10 statements (required / forbidden / not_mentioned), points out
the planted problems by sentence number, and picks the clarifying questions worth asking.

A planted problem is a list of sentence groups: a reported problem matches it if it names at least
one sentence from every group (a contradiction has two groups, a gap one) and no more than 4
sentences in all. The answer key is never shown to the model.
"""

SPECS = [
    {"id": "daily-reward",
     "title": "Daily login reward",
     "sentences": [
         "The game gives a reward the first time a player logs in on each calendar day.",
         "Calendar days follow the player's local time zone.",
         "Rewards follow a 7-day cycle: day 1 gives 50 coins, days 2 to 6 give 100 coins, and day 7 gives a rare chest.",
         "After day 7 the cycle starts again at day 1.",
         "If the player misses a day, the streak resets to day 1, unless the next rule applies.",
         "A missed day does not reset the streak if the player has a streak shield.",
         "A streak shield is used up when it saves a streak.",
         "Players can hold at most 2 streak shields.",
         "The reward popup appears on the main menu, never during a run.",
         "The reward must be claimed by pressing a button; it is not added automatically.",
         "Unclaimed rewards expire after a while.",
         "Reward data is stored on the server so that changing the device clock cannot be used to cheat.",
         "Day boundaries are measured in UTC for every player.",
     ],
     "statements": [
         ("The reward is added to the player's coins automatically at login.", "forbidden"),
         ("Day 7 of the cycle gives a rare chest.", "required"),
         ("A player may hold 3 streak shields at once.", "forbidden"),
         ("The reward popup can appear during a run.", "forbidden"),
         ("Missing a day without a shield sends the streak back to day 1.", "required"),
         ("Players can buy streak shields with real money.", "not_mentioned"),
         ("A shield that saves a streak is used up.", "required"),
         ("After day 7 the player gets day 7's chest again on the next day.", "forbidden"),
         ("Day 3 gives 100 coins.", "required"),
         ("The reward amounts are doubled on holidays.", "not_mentioned"),
     ],
     "problems": [{"groups": [[2], [13]], "kind": "contradiction"},
                  {"groups": [[11]], "kind": "gap"}],
     "questions": {"A": "Should day boundaries use the player's local time or UTC?",
                   "B": "How long do unclaimed rewards last before they expire?",
                   "C": "What colour should the reward popup be?",
                   "D": "Should day 1 give 50 coins?",
                   "E": "Can a player hold more than 2 shields?",
                   "F": "Should reward data be stored on the server?"},
     "correct_questions": ["A", "B"]},

    {"id": "checkpoints",
     "title": "Checkpoints and respawning",
     "sentences": [
         "A checkpoint is activated when the player touches its flag.",
         "Only the most recently activated checkpoint is used for respawning.",
         "When the player dies, they respawn at the active checkpoint with full health.",
         "Coins collected since the active checkpoint was activated are lost on death.",
         "Keys are never lost on death.",
         "Activating a checkpoint saves the game.",
         "A checkpoint cannot be activated while an enemy is within 5 meters of it.",
         "Each floor has between 2 and 4 checkpoints.",
         "The first checkpoint of a floor is activated automatically when the floor starts.",
         "Activated checkpoints show a lit torch.",
         "If the player dies three times in a row without reaching a new checkpoint, the floor restarts from the beginning.",
         "Respawning takes 2 seconds, during which the player cannot be hit.",
         "When the player respawns, their health is restored to half.",
         "Boss floors have no checkpoints.",
     ],
     "statements": [
         ("Touching a checkpoint's flag activates it.", "required"),
         ("Keys collected before dying are kept.", "required"),
         ("Coins collected since the active checkpoint are kept after death.", "forbidden"),
         ("The player can choose to respawn at any checkpoint they activated earlier.", "forbidden"),
         ("Activated checkpoints show a lit torch.", "required"),
         ("Checkpoints play a sound when activated.", "not_mentioned"),
         ("A checkpoint can be activated while an enemy is 3 meters away from it.", "forbidden"),
         ("After three deaths in a row without a new checkpoint, the floor restarts.", "required"),
         ("The player cannot be hit during the 2 seconds of respawning.", "required"),
         ("Players can place their own checkpoints.", "not_mentioned"),
     ],
     "problems": [{"groups": [[3], [13]], "kind": "contradiction"},
                  {"groups": [[14], [8, 9]], "kind": "contradiction"}],
     "questions": {"A": "When respawning, is health restored fully or to half?",
                   "B": "Do boss floors have checkpoints, given that every floor should have 2 to 4?",
                   "C": "Should keys be lost on death?",
                   "D": "What should the checkpoint flag look like?",
                   "E": "Should activating a checkpoint save the game?",
                   "F": "Should the first checkpoint be activated automatically?"},
     "correct_questions": ["A", "B"]},

    {"id": "inventory-weight",
     "title": "Inventory weight limit",
     "sentences": [
         "Every item has a weight in whole kilograms.",
         "The player can carry up to 30 kg.",
         "Picking up an item that would take the total over the limit is refused, with the message \"Too heavy\".",
         "Coins weigh nothing.",
         "Potions weigh 1 kg each and stack up to 5 in one slot.",
         "The inventory has 12 slots.",
         "An item that does not stack takes a slot by itself.",
         "Dropping an item places it on the ground where the player stands.",
         "Dropped items disappear after some time.",
         "Items in the equipped slots count toward the weight limit.",
         "Equipped items do not count toward the weight limit.",
         "The \"Strong back\" upgrade raises the limit by 10 kg.",
         "While carrying more than 25 kg, the player moves 20% slower.",
         "Sorting the inventory orders items by type, then by name.",
     ],
     "statements": [
         ("A player carrying 28 kg can pick up a 3 kg item.", "forbidden"),
         ("Coins add to the carried weight.", "forbidden"),
         ("One slot can hold 6 potions.", "forbidden"),
         ("Carrying 26 kg makes the player slower.", "required"),
         ("Carrying exactly 25 kg makes the player slower.", "forbidden"),
         ("With the Strong back upgrade, the limit is 40 kg.", "required"),
         ("Items can be sold from the inventory screen.", "not_mentioned"),
         ("Sorting puts items in order of type first.", "required"),
         ("A refused pickup shows the message \"Too heavy\".", "required"),
         ("Items have a durability value.", "not_mentioned"),
     ],
     "problems": [{"groups": [[10], [11]], "kind": "contradiction"},
                  {"groups": [[9]], "kind": "gap"}],
     "questions": {"A": "Do equipped items count toward the weight limit?",
                   "B": "How long do dropped items stay on the ground?",
                   "C": "How many slots does the inventory have?",
                   "D": "Should coins have weight?",
                   "E": "Should items have rarity colours?",
                   "F": "How much slower is the player above 25 kg?"},
     "correct_questions": ["A", "B"]},

    {"id": "leaderboard",
     "title": "Leaderboard submission",
     "sentences": [
         "When a run ends, its score is sent to the online leaderboard if it meets the rules below.",
         "Only runs that reached floor 3 or higher are sent.",
         "A run is sent at most once, even if the player retries the upload.",
         "If the player is offline, the score is queued and sent when the connection returns.",
         "The queue keeps at most 10 runs; when it is full, the oldest queued run is dropped to make room.",
         "The leaderboard shows the top 100 scores.",
         "Each player appears at most once on the leaderboard, with their best score.",
         "Ties are ordered by who reached the score first.",
         "Players can hide their name, in which case they appear as \"Anonymous\".",
         "Runs that used the debug console are never sent.",
         "The upload includes the score, the floor reached, the run time and a checksum.",
         "Ties are ordered by the shorter run time.",
         "When the queue is full, new runs are not added to it.",
     ],
     "statements": [
         ("A run that ended on floor 2 is sent to the leaderboard.", "forbidden"),
         ("A run that reached floor 3 is sent.", "required"),
         ("A player can appear on the leaderboard twice with different scores.", "forbidden"),
         ("Players who hide their name are shown as \"Anonymous\".", "required"),
         ("A run that used the debug console is sent with a warning flag.", "forbidden"),
         ("The upload includes the run time.", "required"),
         ("The leaderboard can be filtered by country.", "not_mentioned"),
         ("Scores from offline runs are queued.", "required"),
         ("Players get a reward for reaching the top 10.", "not_mentioned"),
         ("The leaderboard shows the top 50 scores.", "forbidden"),
     ],
     "problems": [{"groups": [[8], [12]], "kind": "contradiction"},
                  {"groups": [[5], [13]], "kind": "contradiction"}],
     "questions": {"A": "How are ties ordered: by who was first, or by the shorter run time?",
                   "B": "When the offline queue is full, is the oldest run dropped or the new run refused?",
                   "C": "Should runs that used the debug console be sent?",
                   "D": "How many scores does the leaderboard show?",
                   "E": "Should the leaderboard use a dark theme?",
                   "F": "Should the upload include a checksum?"},
     "correct_questions": ["A", "B"]},

    {"id": "enemy-spawns",
     "title": "Enemy spawning",
     "sentences": [
         "Each floor spawns its enemies when the player enters it.",
         "On normal floors, the number of enemies on floor N is 2 + N, up to a maximum of 12.",
         "Enemies never spawn within 6 meters of the player.",
         "Flying enemies appear from floor 5 onward.",
         "On floors 1 to 4, only walking enemies spawn.",
         "Every fifth floor is a boss floor with one boss and no other enemies.",
         "Enemies defeated on a floor stay defeated if the player leaves and comes back.",
         "Enemies have a chance to drop coins when defeated.",
         "Elite enemies have double health and appear rarely.",
         "An enemy that falls off the tower is removed and does not count as defeated.",
         "The floor's exit opens when all of its enemies are defeated.",
         "Flying enemies appear from floor 3 onward.",
     ],
     "statements": [
         ("Floor 4 has 6 enemies.", "required"),
         ("Floor 15 has 17 enemies.", "forbidden"),
         ("An enemy can spawn 4 meters from the player.", "forbidden"),
         ("Floor 10 has one boss and no other enemies.", "required"),
         ("Defeated enemies come back when the player re-enters a floor.", "forbidden"),
         ("An enemy that falls off the tower counts as defeated.", "forbidden"),
         ("Enemies get stronger at night.", "not_mentioned"),
         ("A floor's exit opens when all of its enemies are defeated.", "required"),
         ("Elite enemies have double health.", "required"),
         ("Enemies can open doors.", "not_mentioned"),
     ],
     "problems": [{"groups": [[12], [4, 5]], "kind": "contradiction"},
                  {"groups": [[8]], "kind": "gap"},
                  {"groups": [[9]], "kind": "gap"}],
     "questions": {"A": "From which floor do flying enemies appear: 3 or 5?",
                   "B": "What is the chance that a defeated enemy drops coins?",
                   "C": "How rare are elite enemies?",
                   "D": "What is the maximum number of enemies on a floor?",
                   "E": "Should enemies show their names above their heads?",
                   "F": "How far from the player must enemies spawn?"},
     "correct_questions": ["A", "B", "C"]},

    {"id": "audio-settings",
     "title": "Audio settings",
     "sentences": [
         "The settings menu has exactly three volume sliders: Master, Music and Effects.",
         "Each slider goes from 0 to 100 in steps of 5.",
         "The volume actually played is Master × Music ÷ 100 for music, and Master × Effects ÷ 100 for effects.",
         "Setting Master to 0 mutes all sound.",
         "Changes are heard immediately while a slider is dragged.",
         "Settings are saved when the player closes the menu, not while dragging.",
         "The default values are Master 80, Music 60 and Effects 70.",
         "A \"Reset\" button restores the default values after the player confirms.",
         "When the game window loses focus, sound is muted until it regains focus, unless \"Play in background\" is on.",
         "\"Play in background\" is off by default.",
         "The music fades out over a short time when a run ends.",
         "Each slider's value is shown as a number next to it.",
     ],
     "statements": [
         ("A slider can be set to 42.", "forbidden"),
         ("With Master at 50 and Music at 60, music plays at 30.", "required"),
         ("Settings are saved while the player drags a slider.", "forbidden"),
         ("The default Effects volume is 70.", "required"),
         ("Reset restores the defaults without asking.", "forbidden"),
         ("There is a separate slider for voice volume.", "forbidden"),
         ("With Play in background off, sound is muted when the window loses focus.", "required"),
         ("Players can choose a different music track.", "not_mentioned"),
         ("Play in background is on by default.", "forbidden"),
         ("Subtitles can be turned on.", "not_mentioned"),
     ],
     "problems": [{"groups": [[11]], "kind": "gap"}],
     "questions": {"A": "How long should the music fade-out at the end of a run take?",
                   "B": "Should setting Master to 0 mute all sound?",
                   "C": "What are the default volumes?",
                   "D": "Should each slider show its number?",
                   "E": "Which font should the settings menu use?",
                   "F": "Should settings be saved while dragging?"},
     "correct_questions": ["A"]},
]

PROMPT = """Read this game feature spec carefully. Every sentence is numbered.

# {title}

{numbered}

Answer with one JSON object and nothing else:

{{
  "statements": {{"1": "...", "2": "...", ..., "10": "..."}},
  "problems": [{{"sentences": [numbers], "kind": "contradiction" or "gap", "why": "one short sentence"}}],
  "questions": ["letters of the questions worth asking"]
}}

1. "statements": classify each statement below as exactly one of:
   - "required": the spec requires it to be true,
   - "forbidden": the spec rules it out (it contradicts the spec),
   - "not_mentioned": the spec neither requires nor rules it out.
{statements}

2. "problems": list every contradiction (two sentences that can't both be true) and every gap (a
   sentence that leaves out a value or detail needed to build it). Give the sentence numbers involved.
   List only real problems: false alarms count against you. Use an empty list if there are none.

3. "questions": which of these clarifying questions should be asked before building it? Pick only
   questions whose answer the spec doesn't already give and that are needed to build the feature.
{questions}
"""


def prompt(spec: dict) -> str:
    numbered = "\n".join(f"S{i}. {s}" for i, s in enumerate(spec["sentences"], 1))
    statements = "\n".join(f"   {i}. {s}" for i, (s, _) in enumerate(spec["statements"], 1))
    questions = "\n".join(f"   {k}. {q}" for k, q in spec["questions"].items())
    return PROMPT.format(title=spec["title"], numbered=numbered, statements=statements, questions=questions)
