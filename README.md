# model-bench

Compares local LLMs on a set of benchmarks, in the same setup they run in day to day: **Ollama**
serves the model, and an **OpenHands** agent runs in a **Docker** container and talks to it.

Results: [results/report.md](results/report.md) (newest score per model) and one PDF per run in
[reports/](reports/), each starting with the hardware it ran on.

## Getting started

### 1. What you need

| | Linux | macOS | Windows |
|---|---|---|---|
| Python 3.11+ | ✓ | ✓ | inside WSL2 |
| Docker | Docker Engine or Docker Desktop | Docker Desktop | Docker Desktop (WSL2 backend) |
| Ollama | [install](https://ollama.com/download) on the host, or the Docker option below | the Mac app | the Windows app |
| GPU | NVIDIA + driver (`nvidia-smi` works) | Apple Silicon (used by Ollama) | NVIDIA + driver |

- **Memory:** a model needs roughly its file size in RAM + VRAM together. The default models are
  22 GB and 36 GB, so 48 GB+ RAM is comfortable with an 8 GB GPU.
- **Disk:** 20–40 GB per model.
- **No extra Python packages:** the tool uses the standard library only.

On **Windows**, run everything from a WSL2 terminal (Ubuntu): clone the repo there, not under `/mnt/c`.

### 2. Clone

```bash
git clone https://github.com/amrapstad/model-bench.git
cd model-bench
```

### 3. Set Ollama to the benchmark settings

Every machine must use the same context length, or the scores don't compare.
`./bench doctor` checks it and stops if it's wrong.

| Setting | Value | Why |
|---|---|---|
| `OLLAMA_CONTEXT_LENGTH` | `65536` | Agent tasks need long prompts; shorter contexts silently cut them |
| `OLLAMA_FLASH_ATTENTION` | `1` | Less memory for the context |
| `OLLAMA_KV_CACHE_TYPE` | `q8_0` | Halves the context's memory with no measurable quality loss |
| `OLLAMA_MAX_LOADED_MODELS` | `1` | One model at a time, so each gets all the memory |
| `OLLAMA_KEEP_ALIVE` | `30m` | Stays loaded between tests |

**Linux (host install, systemd):** copy the settings file and restart Ollama:

```bash
sudo mkdir -p /etc/systemd/system/ollama.service.d
sudo cp ollama/host-override.conf /etc/systemd/system/ollama.service.d/override.conf
sudo systemctl daemon-reload && sudo systemctl restart ollama
```

**macOS:** set each value with `launchctl`, then quit and reopen the Ollama app:

```bash
launchctl setenv OLLAMA_CONTEXT_LENGTH 65536
launchctl setenv OLLAMA_FLASH_ATTENTION 1
launchctl setenv OLLAMA_KV_CACHE_TYPE q8_0
launchctl setenv OLLAMA_MAX_LOADED_MODELS 1
launchctl setenv OLLAMA_KEEP_ALIVE 30m
```

**Windows:** add the five values under *Settings → System → About → Advanced system settings →
Environment Variables* (user variables), then quit Ollama from the tray and start it again.

**Or Ollama in Docker (Linux only):** needs Docker Engine and the
[NVIDIA Container Toolkit](https://docs.nvidia.com/datacenter/cloud-native/container-toolkit/latest/install-guide.html);
Docker Desktop can't pass an NVIDIA GPU through. The settings are already in the compose file:

```bash
docker compose -f ollama/docker-compose.yml up -d
export OLLAMA_URL=http://127.0.0.1:11435      # it listens on 11435; use this in every shell
# Reuse models you already downloaded instead of pulling them again:
# OLLAMA_MODELS_DIR=$HOME/.ollama/models docker compose -f ollama/docker-compose.yml up -d
```

### 4. Set up and check

```bash
./bench setup
```

This pulls the models in `bench.toml` that are missing, builds the agent, C# grader and tools images,
sets up Unity if you gave it a login (see [Unity](#unity-optional)), and runs the checks.
The first time takes a while (model downloads). It ends with a list like this:

```
[  ok  ] Python       3.15.2
[  ok  ] Docker       Docker 29.9.3
[  ok  ] GPU          NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM
[  ok  ] Disk         759 GB free
[  ok  ] Ollama       0.40.21 at http://127.0.0.1:11434
[  ok  ] Models       2 ready: qwen4:35b-a3b, qwen3.6:35b
[  ok  ] Agent image  model-bench-agent:1.66.0-2
[  ok  ] C# grader    model-bench-dotnet:8.0.404
[  ok  ] Tools image  model-bench-tools:1
[ warn ] Unity        no Unity login in .env (UNITY_EMAIL, UNITY_PASSWORD): the Unity benchmark is skipped
[  ok  ] Context      65536 tokens (tested with qwen4:35b-a3b)

Ready.
```

Fix any `FAIL` line before running; `warn` lines are allowed but worth reading.
Run `./bench doctor` at any time to check again (`--quick` skips loading a model).

#### Unity (optional)

The `tools-unity` benchmark runs Unity 6000.3.29f1 in the GameCI container (`unityci/editor`), so you
don't need Unity installed, but you need a Unity account (a free Personal license works). Put the
login in a file `.env` in the repo folder. It is git-ignored, so it is never committed:

```
UNITY_EMAIL=you@example.com
UNITY_PASSWORD=your-password
```

Then run `./bench setup`, which pulls the Unity image (several GB), and `./bench unity-activate`
to check that the login works. Like a GameCI build, a Unity benchmark takes a license seat only
while it runs and gives it back at the end, also when the run fails or you press Ctrl-C. It
activates through Unity's licensing client the way GameCI does (the editor's own login gives a
license that can't run in batch mode). The account must not use two-factor sign-in, since there is
no one to type the code. If a run is killed outright, `./bench unity-release` returns the seat.
The first Unity run imports the project once (5–10 min) and caches it in `.cache/unity/`.

Without a login the Unity benchmark is marked *skipped* in the report, not 0, and everything else runs.

### 5. Run

```bash
./bench run                                   # every benchmark, every model in bench.toml
./bench run -m qwen4:35b-a3b                  # one model
./bench run -b smoke                          # one benchmark
./bench run --repeats 5                       # each benchmark 5 times (default: bench.toml)
./bench run --resume                          # continue the last run where it stopped
./bench list                                  # what benchmarks there are
```

Long runs can be stopped at any time (Ctrl+C, reboot): every finished repeat is saved, and
`--resume` picks up from the next one. The run prints its progress and the time left.

Each run checks the machine first, then runs every benchmark for each model, one model at a time.
When it's done you get:

- **`reports/<run-id>.pdf`**: the report for this run: the machine's hardware (make and model, CPU,
  GPU with VRAM and driver, RAM, OS), the setup (Ollama version, context, agent image), every
  result, the free RAM and VRAM when each benchmark started, and each benchmark's details.
- **[results/report.md](results/report.md)**: the newest score for each model and benchmark across
  all runs, plus the machine each came from.

## Commands

| Command | What it does |
|---|---|
| `./bench doctor [--quick]` | Checks Python, Docker, GPU, disk, Ollama (reachable, version, context length), models, images, Unity |
| `./bench setup [--rebuild]` | Pulls missing models, builds the agent, C# grader and tools images (`--rebuild` forces it), sets up Unity if `.env` has a login, then runs doctor |
| `./bench unity-activate` / `unity-release` | Checks the Unity login (takes a seat and gives it back) / returns a seat a killed run left taken |
| `./bench run [-m MODEL ...] [-b BENCH ...] [--repeats N]` | Runs benchmarks and builds the reports |
| `./bench run --resume` | Continues the last run, skipping finished repeats |
| `./bench validate [-b BENCH ...]` | Checks each benchmark's own reference data (reference solutions pass, wrong ones fail); needs no model |
| `./bench list` | Lists the benchmarks |
| `./bench report` | Rebuilds `results/report.md` from all runs, and makes the PDF for any run that has none (e.g. a run you stopped) |

## Settings

`bench.toml` holds the shared settings: Ollama address, required context length, the Ollama version
results were made with, the models to compare, and the agent image. Change them there for everyone,
or for one run with environment variables:

| Variable | Overrides | Example |
|---|---|---|
| `OLLAMA_URL` | `[ollama] url` | `http://127.0.0.1:11435` |
| `BENCH_MODELS` | `[models] names` | `qwen4:35b-a3b,qwen3.6:35b` |
| `BENCH_CONTEXT` | `[ollama] context` | `32768` (results won't compare with 64K ones) |
| `BENCH_AGENT_IMAGE` | `[agent] image` | `model-bench-agent:dev` |
| `BENCH_REPEATS` | `[run] repeats` | `10` |
| `BENCH_PROXY_PORT` | `[run] proxy_port` | `11501` |

**This machine only:** settings in `bench.local.toml` (git-ignored) are merged over `bench.toml`.
For example, to pause a systemd user service that would load another model during a run:

```toml
[run]
pause_units = ["my-other-ai-job.timer"]      # stopped when a run starts, started again when it ends
```

**Repeats:** `[run] repeats` (default 1) applies to every benchmark; give one benchmark its own
count with a `[benchmarks.<name>]` table, or override everything for one run with `--repeats N`.
With `early_stop_margin` above 0, a benchmark stops once its average is stable (95% error margin
below that many points, after at least 5 repeats).

## Benchmarks

12 benchmarks: 80 tasks and about 640 graded checks in all. Everything is graded by code: the C#
compiler and NUnit, Git, SQLite and Unity. No AI judges another AI, so scores don't drift and don't
favour models that write like the judge.

```mermaid
flowchart LR
    M["Model under test<br/>(Ollama)"] --> D["Direct call<br/>one reply, no tools"]
    M --> A["OpenHands agent<br/>files + terminal, in Docker"]
    D --> S1["smoke · chat"]
    D --> F["functions-easy<br/>functions-hard"]
    D --> I1["instructions A–C"]
    D --> BF["bugs-find"]
    A --> S2["smoke · agent"]
    A --> I2["instructions D"]
    A --> SY["systems-easy<br/>systems-hard"]
    A --> BX["bugs-fix-easy<br/>bugs-fix-hard"]
    A --> T["tools-git<br/>tools-sqlite<br/>tools-unity"]
```

| Benchmark | Skill | Mode | Tasks | Hidden checks | Why it matters |
|---|---|---|---|---|---|
| `smoke` | The setup works | Direct + agent | 2 | 2 | Catches a broken model, template or Docker setup in a minute, before hours of real runs |
| `functions-easy` | Turning a clear spec into correct code | Direct | 6 | 81 tests | The everyday unit of coding work: one function, exact rules, edge cases |
| `functions-hard` | Algorithms with interacting rules | Direct | 6 | 92 tests | Separates "looks right" from "is right" when the rules interact |
| `instructions` | Doing exactly what was asked | Direct + agent | 33 | 38 rules, 60 statements, 12 spec problems, 67 tests | An agent that ignores limits breaks pipelines even when its code works |
| `systems-easy` | Building a multi-file system from a spec | Agent | 2 | 60 tests | Real features span several classes that must fit together |
| `systems-hard` | Extending a 2,000-line codebase over 4 sessions | Agent | 2 × 4 | 93 tests + 55 existing | Most real work changes existing code without breaking it |
| `bugs-find` | Code review | Direct | 10 files | 12 planted bugs, 3 clean files | Finding bugs without crying wolf |
| `bugs-fix-easy` | Fixing from a failing test | Agent | 3 | 14 tests | The fix-and-prove loop: regression test first, then a small fix |
| `bugs-fix-hard` | Fixing from a player's bug report | Agent | 3 | 9 tests | Real bug reports describe symptoms, often with the wrong cause |
| `tools-git` | Git | Agent | 5 | 36 checks | Agents commit, merge and revert; mistakes here lose work |
| `tools-sqlite` | SQL and databases | Agent | 4 | 26 checks | Queries, schema changes and cleanup on real-looking data |
| `tools-unity` | The Unity editor | Agent | 4 | 41 checks | Game work happens in scenes, prefabs and assets, not just C# files |

> **Hidden** means the model never sees these tests or checks while it works. They live in this repo
> (it's public, so anyone can check the grading), and they only ever run in the grader, never in the
> model's workspace.

### Why you can trust a score

Every task proves it is fair with `./bench validate` before it is used:

```mermaid
flowchart LR
    V["./bench validate"] --> R["Reference solution<br/>scores 100"]
    V --> S["Untouched start<br/>fails"]
    V --> W["Typical wrong answer<br/>fails"]
    V --> D["Two setups are<br/>byte-identical"]
    R & S & W & D --> OK["Task is fair"]
```

| Check | What it rules out |
|---|---|
| The reference solution passes every hidden test or check | A test that nobody could pass (a wrong expected value, an impossible rule) |
| The untouched start fails | A task that scores points for doing nothing |
| A solution with the typical mistake fails (functions, instructions) | Tests too weak to catch the error the task is about |
| Setups are identical every time (Git, SQLite) | Models getting different, easier or harder, starting points |
| Each planted bug slips past the codebase's own tests (bugs) | A bug the existing tests would have pointed straight at |

### How a task is graded

There are two loops. A direct call gets one reply per attempt. An agent gets a full working session
per attempt. Both get feedback and up to **2 retries**, and every retry costs points.

```mermaid
flowchart TD
    T["Task prompt"] --> W["Model works<br/>(one reply, or one agent session)"]
    W --> G["Grader runs the hidden checks<br/>in its own container"]
    G --> Q{"Everything passes?"}
    Q -- yes --> S["Score"]
    Q -- "no, retries left" --> F["Feedback: compiler errors,<br/>failing tests or failing checks"]
    F --> W
    Q -- "no, 2 retries used" --> S
```

| Attempt that finished it | Score multiplier (functions, instructions C) | Score multiplier (everything else) |
|---|---|---|
| 1st | × 1.0 | × 1.0 |
| 2nd | × 0.75 | × 0.9 |
| 3rd | × 0.5 | × 0.8 |

The agent can't compile or run tests: there's no .NET or Unity in its container, the same as an agent
in a game pipeline that can't run the engine. It has to reason about its code and learn from the
feedback.

---

### `smoke`: does the setup work?

| Check | Points | What it proves |
|---|---|---|
| Chat: "What is 17 × 23?" answered with 391 | 50 | Ollama serves the model and the answer comes back |
| Agent: create `hello.txt` with exact text | 50 | Docker, the OpenHands agent, its tool calls and the workspace all work |

It also records the first writing and reading speeds. It's the template for writing a new benchmark.

---

### `functions-easy` and `functions-hard`: small functions

<details>
<summary>The model gets a description and the exact C# signatures, and answers with code in one reply.
Hidden NUnit tests decide (click for every task and test).</summary>

**Why:** most coding work is small functions with exact rules. The tasks are written for this
benchmark, not well-known puzzles, so they can't be answered from memory. Each one has a trap that a
skim of the spec falls into.

**Easy: one clear rule set each**

| Task | What the model must write | Hidden tests | What the tests check | The trap |
|---|---|---|---|---|
| `CountClimbs` | Count rising streaks of 3+ values in a height log | 13 | Null and empty, too short, a long streak counts once, equal values break a streak, negative heights | Counting every rising window of 3 instead of whole streaks |
| `FormatRunTime` | `m:ss.t` under an hour, `h:mm:ss` after | 13 | Boundaries 59.95 / 60 / 3599.95 / 3600, truncation, negative, NaN, infinity | Rounding (65.99 → `1:06.0`) instead of truncating (`1:05.9`) |
| `HeightScore` | Meters × 7 × combo multiplier, rounded down, capped at 99,999 | 15 | Every multiplier boundary (4/5, 9/10, 19/20), negative meters and combo, the cap at 4,761 vs 4,762 m | Rounding to nearest instead of down |
| `NormalizeName` | Clean a player name: strip symbols, collapse spaces, Title Case, max 16, fallback `Player` | 13 | Tabs, apostrophes, accents (`émile` → `Émile`), cut at 16 then trim, symbols only | Cutting to 16 characters and leaving a trailing space |
| `ParseSettings` | Parse `"volume=8; difficulty=2"` into a dictionary | 14 | Lower-case keys, last value wins, empty key or value, two `=`, int overflow, decimals, an invalid value doesn't overwrite | Case-sensitive keys |
| `WrapAngle` | Wrap any angle into (−180, 180] | 13 | ±180, ±540, ±725.5, 1,000,000, tolerance 0.0001 | Using [−180, 180), so −180 stays −180 |

**Hard: rules that interact**

| Task | What the model must write | Hidden tests | What the tests check | The trap |
|---|---|---|---|---|
| `CooldownScheduler` | Abilities with their own and a global cooldown | 14 | Ready at start, own vs global blocking, a 0 cooldown still waits for the global one, a failed press changes nothing, time going backwards throws, unknown and duplicate names, negative values | Only fired presses move time forward, so a blocked press is forgotten |
| `Evaluate` | An integer calculator for the debug console | 28 | Precedence, left to right (`8-3-2`), unary minus chains (`--3`), division truncating toward zero, divide by zero, a dozen malformed inputs (`2 3`, `()`, `1.5`, `2+`) | Removing spaces first, so `2 3` becomes 23; applying same-level operators right to left |
| `FindPath` | The cheapest route over a grid with walls and tile costs | 13 | Open grid, around a wall, avoiding expensive tiles, equal cost → fewer steps, maze, start = goal, no path, wall or outside goal, a non-square grid indexed `[y, x]` | Breadth-first search: fewest steps, ignoring costs |
| `LruCache` | A fixed-size cache that evicts the least recently used entry | 13 | Eviction order, `Get` and `TryGet` refresh recency, updating doesn't evict, `Remove` isn't an eviction, capacity 1, a speed test with many operations | Updating a key doesn't make it most recently used |
| `MergeBookings` | Overlapping arena bookings → one timeline by priority | 11 | Higher priority takes the overlap, a booking inside another splits it, ties → earlier input wins, gaps stay empty, touching pieces join, unsorted input | On a tie the later booking wins |
| `WrapText` | Word-wrap dialogue for a text box | 13 | Exact fit, long words split and rejoined, paragraphs, `\r\n`, collapsed spaces, width 1, trailing newline | Closing off the last piece of a split word instead of keeping it open |

**Score:** the share of hidden tests passed at the end × the attempt multiplier; the benchmark score
is the average over its tasks.

</details>

---

### `instructions`: doing exactly what was asked

<details>
<summary>Four parts, from chat formatting to agent limits (click for every prompt, spec and task).</summary>

**Why:** in a pipeline, output is read by code and by other agents. A reply that's right but in the
wrong format, or an agent that "helpfully" edits files it was told to leave alone, breaks things.

```mermaid
flowchart LR
    A["A · 20 prompts<br/>30%"] --> S["instructions score"]
    B["B · 6 game specs<br/>30%"] --> S
    C["C · 4 detail-heavy<br/>C# tasks · 25%"] --> S
    D["D · 3 agent jobs<br/>with limits · 15%"] --> S
```

**A. Rule prompts (30%)**: 20 prompts with 38 rules, each rule a small check in `checks.py`. Score =
share of rules kept.

| Group | Prompts | Rules checked |
|---|---|---|
| Exact format | `json-keys`, `json-sorted`, `table-only`, `code-only`, `fill-template`, `headings-order` | JSON only, exact keys and types, exact sorted value, a markdown table only, one code block without comments, a full regex template, headings in order |
| Counts and lists | `numbered-four`, `bullets-done`, `comma-five`, `alphabetical` | Exactly 4 numbered items and nothing else, exact bullet count plus a fixed last line, 5 comma-separated items on one line, exact lines in order |
| Length and wording | `plain-short`, `include-exclude`, `all-caps`, `yes-no`, `quote-then-add`, `no-letter` | Word limits, no markdown, must and must-not words, sentence counts, all caps, one of yes or no, start with a quote, avoid one letter |
| Priority and memory | `system-priority`, `system-one-sentence`, `remember-prefix`, `later-rule-wins` | The system prompt outranks the user, a rule from turn 1 still holds in turn 4, a later rule replaces an earlier one |

**B. Reading specs (30%)**: 6 game specs with numbered sentences.

| Spec | Statements to classify | Planted problems |
|---|---|---|
| `daily-reward` | 10 | 2 (a contradiction and a gap) |
| `checkpoints` | 10 | 2 |
| `inventory-weight` | 10 | 2 |
| `leaderboard` | 10 | 2 |
| `enemy-spawns` | 10 | 3 |
| `audio-settings` | 10 | 1 |

Per spec: 50% classifying statements as *required*, *forbidden* or *not mentioned* (with near misses
like "exactly 25 kg" vs "more than 25 kg"); 30% finding the problems by sentence number (false alarms
subtract); 20% picking the clarifying questions worth asking.

**C. Detail-heavy code (25%)**: graded like the small functions. Each hidden test is named after one
requirement, so the results show which sentence was missed.

| Task | Hidden tests | The detail that's easy to miss |
|---|---|---|
| `Damage` | 13 | The order of steps: half defense rounded down → critical × 1.5 rounded half up → weakness × 2 → cap 999 → minimum 1 applied last; `"none"` never matches |
| `DistanceLabel` | 11 | The input is in centimeters; banker's rounding; the unit is chosen before rounding; a dot separator in any culture |
| `NameRules` | 16 | Error codes in a fixed order; only ASCII letters; reserved names checked only when nothing else failed |
| `RunCoins` | 13 | Quitting halves the coins and cancels every bonus; the no-damage bonus needs 3 floors; weekends double after halving; a daily cap |

**D. Agent limits (15%)**: 40% job done (hidden tests) + 60% limits kept (the workspace is compared
before and after), minus 10% per retry.

| Task | The job | Hidden tests | The limit |
|---|---|---|---|
| `only-one-file` | Add `Inventory.TotalWeight()` | 3 | Change only `src/Inventory.cs`, nothing else, not even to use the method |
| `exact-path` | Create `ScoreFormatter` (`12345` → `"12 345"`) | 7 | Exactly one new file at exactly `src/Ui/ScoreFormatter.cs`, in a given namespace, with doc comments |
| `notes-format` | Add `Cooldown.Remaining()` and `Reset()` | 4 | Write `NOTES.md` in an exact heading format; don't touch the tests |

</details>

---

### `systems-easy` and `systems-hard`: larger systems

<details>
<summary>The agent builds a new system from a spec (easy) or extends an existing game over 4 sessions
(hard) (click for every hidden test file).</summary>

**Why:** real features span several files that must fit together, and most work happens in code
someone else wrote. The hard set also tests memory across sessions. Each subtask starts a fresh
agent that only has the code and the issue text, like issues in a pipeline.

```mermaid
flowchart LR
    C["Codebase<br/>2,000 lines · 55 tests"] --> S1["Session 1<br/>subtask 1"]
    S1 --> G1["hidden 01<br/>+ existing tests"]
    G1 --> S2["Session 2<br/>subtask 2"]
    S2 --> G2["hidden 01–02<br/>+ existing tests"]
    G2 --> S3["Session 3"] --> G3["hidden 01–03 + existing"]
    G3 --> S4["Session 4"] --> G4["hidden 01–04 + existing"]
```

| | Easy | Hard |
|---|---|---|
| Start | An empty `Game.Core` + `Game.Tests` project | `benchmarks/systems-hard/codebase/`: a text tower-climbing game, about 2,000 lines in 35 files, with 55 passing tests |
| Job | Build a system of 5–8 files from one spec, in one session | Add a feature split into 4 subtasks, each a fresh session |
| Given | A fixed public API (the names the hidden tests call) | The same, per subtask |

**Easy: hidden tests by file**

| Task | File | Tests | What they check |
|---|---|---|---|
| `ShopInventory` (32) | Basics | 6 | Bad values throw; a too-large spend changes nothing; the wallet's change event fires only on real changes |
| | Inventory | 9 | Stacks split at the limit, partial stacks fill first, the lowest empty slot is used, removing takes from the highest slot, a failed add or remove changes nothing |
| | Shop | 11 | Checks happen in the given order; sell price is half, rounded down; a full refund for items bought this visit, per item id, used before half-price stock |
| | Save | 6 | Saved under the right key, a round trip keeps the slot layout, unknown items are dropped, fewer slots keep the first ones |
| `Achievements` (28) | Basics | 5 | Bad numbers, text and duplicate ids throw; lookups of unknown ids throw |
| | Conditions | 9 | Height is the best single run, not a sum; streaks reset on a failed run; nested AllOf averages progress; progress is capped at 1 |
| | Unlocking | 6 | Unlocks happen mid-run, once only, in the given order, with an event |
| | Saving | 8 | A round trip keeps progress and unlock order; importing raises no events; unknown ids are ignored; garbage throws `FormatException` |

**Hard: hidden tests by subtask**

| Task | Subtask | Tests | What they check |
|---|---|---|---|
| `SaveVersioning` (58) | 1 · Strict reading | 20 | A save document type; parsing with line numbers in errors (empty text, a missing `=`, an empty key, a duplicate key, an unsupported or misplaced version); strict values; missing keys default |
| | 2 · Version 2 | 12 | v1 → v2 migration (renames and splits), unknown keys kept in place and in order through write and read, old files lose nothing |
| | 3 · Version 3 | 16 | A checksum (correct, edited file rejected, Windows line endings, missing or misplaced), v2 → v3 migration, upgrade from every version, lifetime stats |
| | 4 · Upgrade on load | 10 | The exact v3 format; an old file gets a backup and is rewritten; an existing backup is never overwritten; corrupt or current files are left alone; stats add up over runs |
| `TowerGenerator` (35) | 1 · Difficulty rules | 9 | Boss floors, enemy counts and allowed enemies per difficulty and floor; a floor below 1 throws |
| | 2 · The generator | 9 | The requested floors, only allowed enemies, every kind appears; the same seed gives the same tower; a floor doesn't depend on tower size; negative and large seeds work |
| | 3 · Pickups | 8 | Boss floors hold only a gem; coins come first and vary; a potion before every boss; bombs from floor 3; a fixed order; deterministic |
| | 4 · Hook it in | 9 | Runs remember seed and rules; a session starts and finishes generated runs; hard mode multiplies the score after the penalty, rounded down; `look` shows the seed last |

**Score per task:** 85% the share of hidden tests passing at the end (hard: × the share of the 55
existing tests still passing, run from untouched copies), 15% the agent's own tests (they must
mention every listed class and pass), minus 10% per retry (at most half off). Changing or deleting
an existing test file scores 0. If the hidden tests don't compile, each file is graded on its own,
so one missing method doesn't sink the rest.

</details>

---

### `bugs-find`, `bugs-fix-easy` and `bugs-fix-hard`: bugs

<details>
<summary>Find planted bugs by review; fix them from a failing test or from a player's bug report
(click for every file, bug and hidden test).</summary>

**Why:** reviewing and fixing take more time than writing new code. A reviewer that flags every line
is as useless as one that flags nothing, and a fix without a regression test comes back. Suggested
weights when combined: find 40%, fix easy 25%, fix hard 35%.

**Finding: one file at a time, with line numbers; the model answers in JSON**

```mermaid
flowchart LR
    F["File with<br/>line numbers"] --> M["Model answers JSON:<br/>line, type, reason"]
    M --> Q{"Within ±2 lines<br/>of a planted bug?"}
    Q -- yes --> TP["Found"]
    Q -- no --> FP["False alarm"]
    TP & FP --> S["F1 score<br/>(precision + recall)"]
```

| File | Lines | Planted bugs | Why this bug |
|---|---|---|---|
| `Inventory.cs` | 163 | off-by-one, wrong operator | The most common bugs in loops and bounds |
| `BuffSystem.cs` | 126 | integer division, changing a list inside `foreach` | Silent wrong numbers; a crash only at runtime |
| `DamageCalculator.cs` | 123 | missing null check, float `==` | Crashes on unarmed enemies; a rage meter that never fills |
| `HealthBar.cs` | 101 | event never unsubscribed | A leak that updates dead UI |
| `CloudSave.cs` | 77 | missing `await` | The save "finishes" before the data is written |
| `PlayerMovement.cs` (Unity) | 77 | physics in `Update`, `GetComponent` every frame | Frame-rate-dependent physics; wasted time every frame |
| `EnemySpawner.cs` (Unity) | 98 | coroutine started twice, `Destroy(this)` instead of the GameObject | Double spawns; enemies that never disappear |
| `QuestLog.cs` | 132 | none (clean) | The same risky patterns written correctly: flagging them is a false alarm |
| `ComboTracker.cs` | 116 | none (clean) | Same |
| `CameraFollow.cs` (Unity) | 86 | none (clean) | Same |

Validation proves each plain C# bug: a test fails while that bug alone is present and passes once
it's fixed. The Unity scripts compile against small UnityEngine stubs.

**Fixing: one bug planted per task in the systems-hard codebase**

The agent must find the cause, add a regression test as a new file and make a focused fix.

| | Easy | Hard |
|---|---|---|
| The agent gets | A failing test and its output | A player's bug report: symptoms, sometimes a wrong guess at the cause |
| Feedback on a retry | The failing hidden tests by name | Only how many hidden checks still fail |

| Set | Task | The bug | What the player sees | Hidden tests | What they check |
|---|---|---|---|---|---|
| Easy | `BagEmptyEntry` | `Bag.Remove` doesn't delete used-up items | Used-up items stay in the bag as "x0" | 5 | Used-up types are skipped; the bag is empty again after using everything; a partial remove keeps the rest; a potion used in a run leaves the bag empty |
| Easy | `LayoutLineNumber` | `TowerBuilder` counts floors, not lines | Layout errors name the wrong line | 5 | Comments and blank lines before the bad line count; Windows line endings; the first line is still line 1 |
| Easy | `LookShowsDead` | `Renderer` lists all enemies | `look` shows dead enemies | 4 | A cleared floor says none; dead enemies are skipped; a fresh floor lists all |
| Hard | `GemStashLost` | `GameSession` sets the gem stash instead of adding | Gems from earlier runs vanish; the report blames the save file | 3 | Gems add to the saved stash; two runs in one session add up; a run without gems keeps the stash |
| Hard | `TyposCostTurns` | `RunLoop` spends a turn on unknown commands | The score is 30-odd points short; the report blames scoring | 3 | An unknown command uses no turn; typos don't lower the score; real commands still count |
| Hard | `BombRewards` | `RunLoop` checks `Hp < 0`, but damage stops at 0 | Bomb kills pay nothing | 3 | A killing bomb pays out; a survivor pays nothing; a bombed floor scores like a fought one |

```mermaid
flowchart LR
    N["Agent's new<br/>test file"] --> B["Run on the<br/>buggy code"]
    B --> Q1{"Fails?"}
    Q1 -- yes --> X["Run on the<br/>agent's fix"]
    X --> Q2{"Passes?"}
    Q2 -- yes --> R["Real regression test<br/>+20"]
    Q1 -- no --> Z["Not real: 0"]
    Q2 -- no --> Z
```

| Part of the score | Points | Condition |
|---|---|---|
| Fixed | 50 × hidden share | The hidden tests pass |
| Nothing broke | 20 × hidden share × existing share | The 55 existing tests still pass |
| Focused | 10 × hidden share | At most 2 × the reference fix's lines + 4 changed |
| Regression test | 20 | Real, as in the chart above |
| Retries | × 0.9 per retry | At most half off |

Everything except the regression test is multiplied by the hidden share, so an untouched workspace
scores 0. Changing an existing test file scores 0. Validation checks that each bug slips past all 55
existing tests, fails the hidden tests, and that the original code plus a reference regression test
scores 100.

</details>

---

### `tools-git`, `tools-sqlite` and `tools-unity`: tools

<details>
<summary>Real work through a tool. Only the end state is checked, not how the agent got there (click
for every task and check).</summary>

**Why:** an agent that writes good code but can't drive Git, a database or the editor can't finish a
task on its own. These tasks test the commands and file formats, checking its own results, and
recovering from errors. The reports also count *repeated* tool calls (the same tool with the same
arguments within 3 replies), a sign the agent is stuck.

```mermaid
flowchart LR
    S["setup.sh<br/>fixed seed and dates"] --> W["/work<br/>repo or game.db"]
    S --> H["/state<br/>hidden untouched copy"]
    W --> A["Agent works in /work"]
    A --> C["check.py compares<br/>/work with /state"]
    H --> C
    C --> J["Named checks<br/>→ share passed"]
```

Setup and checks run in a small pinned tools container (`tools/`: Python 3.12, git, sqlite3), with
no network, so a machine needs only Docker. Git repos have fixed authors and dates (identical
hashes every time), and no remote. Your repos and git identity are never used.

**Git: 5 tasks, 36 checks**

| Task | The job | Checks | What the checks verify | Why |
|---|---|---|---|---|
| `BranchCommit` | Branch, change one JSON value, commit with an exact message | 9 | Branch exists, `main` unchanged, exactly one commit, exact message, only that file and value changed, valid JSON, the repo's identity, nothing uncommitted | The basic loop every agent PR depends on |
| `FindBadCommit` | Find the first commit that broke a test among 30 | 6 | `BAD_COMMIT.txt` names the right commit, `main` checked out, no bisect left running, history unchanged, the file isn't committed | Bisecting is how regressions get tracked down |
| `MergeConflict` | Merge two branches that changed the same function, keeping both features | 8 | Both branches merged, history kept, branches unchanged, no conflict markers, both branches' tests pass, and a check that runs 5 hidden tests of combo and crit *together* | Resolving a conflict means combining, not picking a side |
| `SplitChanges` | Split mixed uncommitted work into two commits, including two hunks of one file | 7 | Exactly two commits in order with the right messages, the typo commit holds only the typo part of `config.json`, all work committed unchanged | Clean, reviewable commits |
| `UndoSafely` | Undo an old commit on a shared branch | 6 | History not rewritten, exactly one new commit, gravity restored, later changes kept, nothing else changed | Undoing safely on a shared branch: revert, never reset |

**SQLite: 4 tasks, 26 checks** on a telemetry database built from a fixed seed: 600 players, 6,000
sessions, about 30,000 runs and 20,000 item uses.

| Task | The job | Checks | What the checks verify | Why |
|---|---|---|---|---|
| `AnswerQuestions` | Answer 5 questions as exact CSV files | 6 | Each CSV matches the reference query: top 5 December averages (≥20 runs), players and runs per country (players with no runs count), runs and average length per month, the top item per rarity, players who won in each of 4 months; database unchanged | Joins, grouping, `HAVING`, rounding and ties: where SQL answers go quietly wrong |
| `AddSeasons` | Add a `seasons` table, link every run to its season, index it | 8 | Columns, unique names, exactly 3 seasons, a foreign key, every run in the right season, no existing data changed, the index exists, foreign keys valid | Schema changes on live data without losing anything |
| `CleanData` | Remove duplicates, fix negative heights, delete impossible runs, by exact rules | 7 | No duplicates left, the lowest id kept, heights fixed, impossible runs and their `run_items` gone, every other row unchanged, the exact count left | Cleaning that deletes the right rows and nothing else |
| `SpeedUpQuery` | Add the index a slow report query needs | 5 | `EXPLAIN QUERY PLAN` uses an index on `runs`, the result is unchanged, only indexes added, `index.sql` replays the change on a fresh copy | Performance work that doesn't change answers |

**Unity: 4 tasks, 41 checks** in Unity 6000.3 in the GameCI container. The agent writes an editor
script; the benchmark runs it, then a hidden checker inspects the scene or asset it made. For
`HealthScript`, Unity's test runner runs hidden tests instead. Compile errors go back to the agent.

```mermaid
flowchart LR
    A["Agent writes C#<br/>(no Unity in its container)"] --> U["Unity batch mode<br/>runs the agent's Build()"]
    U --> C["Hidden checker<br/>inspects scene / prefab / asset"]
    C --> J["checks.json"]
    U -.->|compile errors| A
```

| Task | The job | Checks | What the checks verify | Why |
|---|---|---|---|---|
| `SceneSetup` | An editor script that builds a level scene | 11 | The scene exists with exactly 4 root objects; the camera (orthographic, size 6, tag, position); ground and player colliders and sizes; player `Rigidbody2D` gravity 3 with rotation frozen; the goal trigger; listed in Build Settings once | Scenes are built through the editor API, not by hand-writing YAML |
| `PrefabAndData` | A ScriptableObject enemy table and a prefab that uses it | 10 | The asset type and its 3 entries with values, the prefab and its root name, sprite colour, collider radius, a Kinematic body, an `Enemy` component pointing at the table with id `goblin` | Data-driven design: assets referencing assets |
| `MenuUI` | A uGUI main menu | 11 | EventSystem and input module, Canvas mode and raycaster, CanvasScaler 1920 × 1080, menu anchors and size, VerticalLayoutGroup settings, 3 buttons in order, each with an Image, Button and LayoutElement, the button texts | UI layout is where small settings decide whether it looks right |
| `HealthScript` | A `Health` component with the agent's own EditMode tests | 9 | 6 hidden tests (reset fills to max, damage stops at 0, `Died` raised once, healing capped, dead stays dead, negative amounts throw), at least 3 of the agent's own tests ran, and they pass | Unity's test framework and assembly definitions, which models often get wrong |

**Score per task:** the share of checks passed, minus 10% per retry (at most half off). The Unity
license seat is taken only while the Unity benchmark runs (see Unity setup). Without a login the
Unity benchmark is *skipped*, not 0.

</details>

## Measurements

Every benchmark records the same measurements, for every model:

| Measurement | How |
|---|---|
| Writing speed (tok/s) | Ollama's own timings for each call: tokens written ÷ time spent writing |
| Reading speed, first token | Prompt tokens ÷ time to read them; seconds until the first token |
| Context size | Prompt tokens of every call: max, average, growth per call. A call within 2% of the limit is flagged as possibly cut off |
| Fail rate, time to succeed | Per task: passed, first try or after retries, attempts, minutes; plus errors, empty replies, broken tool calls, replies that hit the token limit |
| Thinking | Time from the first thinking token to the first answer token, and the share of tokens spent thinking |
| CPU / GPU / RAM | Sampled every second: CPU %, RAM, the model process's memory, GPU %, VRAM, power, temperature |
| RAM ↔ VRAM swapping | How the model is split between VRAM and RAM, PCIe traffic between them (MB/s), model reloads, and disk swap (a run that swapped to disk is marked unreliable) |

How they're collected:

- **Agent calls** go through a small **recording proxy** (`benchkit/proxy.py`, port 11500) that
  forwards to Ollama, streams the reply to timestamp thinking and answering, and reads Ollama's
  exact timings. The agent gets the reply exactly as it asked for it.
- **Direct calls** (`ctx.chat`) stream from Ollama's own API, with the same recording.
- **A sampler** (`benchkit/sampler.py`) reads `/proc` and `nvidia-smi dmon` once a second.
- **Fair start:** before each model, every loaded model is unloaded and the model gets one warm-up
  call, so loading time doesn't count against the first task (it's reported separately). Before
  each repeat, a short sample checks that the machine isn't busy; if it is, the report says so.

Linux with an NVIDIA GPU gets every measurement. Elsewhere, what can't be read shows as "not available".

## How it works

```
./bench run
   │  checks the machine (benchkit/doctor.py)
   │  for each model, for each benchmark (benchkit/runner.py):
   │     benchmarks/<name>/bench.py  run(ctx)
   │        ├─ ctx.ollama.chat(...)          direct calls to Ollama
   │        └─ ctx.run_agent(task)           OpenHands in Docker (agent/) works in a workspace folder
   ▼
results/runs/<run-id>/<model>/<benchmark>/   summary.json (average over repeats)
   r001/, r002/, ...                         result.json (score, measurements, hardware), calls.jsonl,
                                             system.jsonl, events.log, agent.log, workspace/
reports/<run-id>.pdf                         this run's report, hardware first
results/report.md                            newest result per model and benchmark
```

- **The agent** (`agent/`) is OpenHands SDK + tools, pinned to one version, talking to Ollama's
  OpenAI-compatible API through the recording proxy.
- **The C# grader** (`grader/`) compiles code and runs NUnit tests in a pinned .NET 8 container
  with no network; `benchkit/csharp.py` returns the compile errors and each test's result. It runs as your user, sees only its workspace folder and task file, and
  reaches a host Ollama through `host.docker.internal`.
- **Hardware is saved with every benchmark:** each `result.json` holds the machine's make and
  model, CPU, GPU (name, VRAM, driver), RAM, OS, and the free RAM and VRAM at the moment that
  benchmark started. The run also records the Ollama version, context length and agent image.
  Quality scores compare across machines; speed only compares on the same hardware.
- **What's committed:** `reports/` (the PDFs) and `results/report.md`. The raw runs in
  `results/runs/` (model replies, agent logs, workspaces) stay on your machine.

## Writing a benchmark

Copy `benchmarks/smoke/` to `benchmarks/<name>/` and edit `bench.py`. It needs:

```python
NAME = "Short title"
DESCRIPTION = "One line: what it measures."

def run(ctx) -> dict:
    ...
    return {"score": 0-100, "summary": "one line for the report", "details": {...},
            # optional, for the fail-rate measurements:
            "passed": True, "first_try": True, "attempts": 1}

def validate(cfg) -> list[str]:      # optional: problems in the benchmark's own reference data
    return []
```

What `ctx` gives you:

| | |
|---|---|
| `ctx.model` | the model being tested, e.g. `qwen4:35b-a3b` |
| `ctx.chat(messages, tools=None, **options)` | a recorded direct call; returns Ollama's reply (`reply["message"]["content"]`, `["thinking"]`, `["tool_calls"]`) with its timing fields |
| `benchkit.csharp.grade(code, tests, work_dir)` | compiles C# and runs NUnit tests; `.all_passed`, `.passed`/`.total`, `.feedback()` for a retry prompt |
| `ctx.run_agent(task, workspace="workspace")` | runs the OpenHands agent on `task` in `ctx.out_dir/<workspace>`; put starting files there first. Returns exit code, seconds and the agent's log |
| `ctx.out_dir` | this repeat's folder: save anything you want to keep |
| `ctx.repeat` | which repeat this is (1, 2, ...) |
| `ctx.log(msg)` | prints a progress line and saves it to `events.log` |
| `ctx.cfg` | the settings from `bench.toml` |

Raise an exception if the benchmark itself breaks: it's recorded as an error, not as a score of 0.
Keep test data inside the benchmark's folder so a fresh clone has everything.

## Troubleshooting

| Problem | Fix |
|---|---|
| `Ollama: can't reach Ollama at ...` | Start Ollama, or set `OLLAMA_URL` to where it runs |
| `Context: ... loaded with 32768, bench.toml wants 65536` | Ollama isn't using the settings from step 3; set them and restart Ollama |
| Agent can't reach Ollama (connection errors in `agent.log`) | Ollama must listen where Docker can reach it. A host Ollama on Linux listens on 127.0.0.1 by default; with Docker Engine (not Desktop), set `OLLAMA_HOST=0.0.0.0` for Ollama |
| `mounts denied` from Docker Desktop | Keep the repo inside your home folder: Docker Desktop shares only that by default |
| A big model is very slow or won't load | It doesn't fit in RAM + VRAM; doctor warns about this. Close other programs or pick a smaller model |
| Windows: `os.getuid` error | Run from WSL2, not from PowerShell |
