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

Then run `./bench setup` (or `./bench unity-activate`). It pulls the Unity image (several GB) and
activates the license once, through Unity's licensing client the way GameCI does (the editor's
own login gives a license that can't run in batch mode). The account must not use two-factor
sign-in, since there is no one to type the code. The license is kept in two Docker volumes, and every Unity container
gets the same hostname, MAC address and machine id, so Unity sees the same machine every time and
no new activation is used. A Personal license allows 2 machines at once, and this counts as one.
Run `./bench unity-release` to give the seat back when you stop using this machine. The first Unity
run imports the project once (5–10 min) and caches it in `.cache/unity/`.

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
| `./bench unity-activate` / `unity-release` | Activates the Unity license from `.env` once / gives the seat back |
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

| Benchmark | What it tests | How it's scored |
|---|---|---|
| `smoke` | That the setup works for a model: one chat answer and one tiny agent task | 50 + 50 |
| `functions-easy` | 6 small C# functions with one clear rule set each (time formatting, scoring, name cleanup, angle wrapping, streak counting, settings parsing) | Hidden NUnit tests; see below |
| `functions-hard` | 6 C# functions or classes with interacting rules and edge cases (cheapest path, calculator, booking merge, LRU cache, cooldown scheduler, text wrap) | Hidden NUnit tests; see below |
| `instructions` | Doing exactly what it's told: rule prompts, spec reading, detail-heavy code, agent limits | Parts A–D, weighted; see below |
| `systems-easy` | The agent builds a new multi-file system from a spec in an empty C# project (shop + inventory, achievements) | Hidden tests 85% + own tests 15%; see below |
| `systems-hard` | The agent adds a feature to an existing 2,000-line game over 4 sessions (save versioning, seeded tower generator) | Hidden + existing tests 85%, own tests 15%; see below |
| `bugs-find` | Code review: finds the bugs in 10 C# game files (7 with 12 planted bugs, 3 clean), answering in JSON | F1 of bugs found vs false alarms; see below |
| `bugs-fix-easy` | The agent fixes 3 bugs in the game from a failing test, with a regression test | Fixed, nothing broke, real regression test, focused fix; see below |
| `bugs-fix-hard` | The same from a player's bug report only, with the cause away from the symptom | As easy; see below |
| `tools-git` | The agent does 5 Git jobs in throwaway repos | Share of checks passed on the end state; see below |
| `tools-sqlite` | The agent does 4 jobs on a 56,000-row SQLite game database | As Git; see below |
| `tools-unity` | The agent does 4 Unity jobs; Unity checks them in batch mode (needs a Unity login) | As Git; see below |

**Small functions (`functions-easy`, `functions-hard`).** Each task is a description plus the exact
class and method signatures. The model answers in one reply, with no agent, and its code is compiled
and run against 11–28 hidden tests per task in the C# grader. If anything fails, it gets the compiler
errors or the failing tests (expected vs actual) back and tries again, up to 2 more times. A task's
score is the share of hidden tests passed at the end × 1.0 (first try), 0.75 (second) or 0.5 (third);
the benchmark score is the average over its tasks. The tasks are written for this benchmark (not
well-known puzzles), so they can't be answered from memory. `./bench validate` proves each task is
fair: its reference solution passes every test, and a solution with a typical mistake fails.

**Instructions (`instructions`).** Everything is graded by code, never by another AI, so scores don't
drift and don't favour models that write like the judge.

| Part | Weight | What | How it's checked |
|---|---|---|---|
| A | 30% | 20 prompts with 1–5 rules each: exact JSON keys, list counts, word limits, banned words, heading order, a system prompt that outranks the user, a rule that must hold over 4 turns, a later rule replacing an earlier one | Each rule is a small check (`checks.py`); score = share of rules kept |
| B | 30% | 6 game specs with numbered sentences: classify 10 statements each as required / forbidden / not mentioned (with near misses like "exactly 25 kg" vs "more than 25 kg"), find the 1–3 planted contradictions or gaps by sentence number, and pick the clarifying questions worth asking | Per spec: 50% statements, 30% problems found (false alarms subtract), 20% questions (overlap with the right set) |
| C | 25% | 4 C# tasks where the difficulty is in the wording: input in centimeters, banker's rounding, the order rules apply in, an exception buried mid-paragraph | Like the small functions: hidden tests, each named after one requirement, 2 repair rounds |
| D | 15% | 3 easy agent jobs with limits: change only one file, create a file at an exact path with doc comments, write notes in an exact format, don't touch the tests | 40% job done (hidden tests) + 60% limits kept (workspace compared before and after), −10% per retry |

**Large systems (`systems-easy`, `systems-hard`).** The OpenHands agent writes the code with its
file and terminal tools, but it can't compile or run tests (no .NET in its container), the same as
an agent in a game pipeline that can't run the engine. After each session the benchmark builds the
code in the C# grader and runs hidden tests; on failure the agent gets the errors back, up to 2 retries.

| | Easy | Hard |
|---|---|---|
| Start | An empty `Game.Core` + `Game.Tests` project | `benchmarks/systems-hard/codebase/`: a text tower-climbing game, about 2,000 lines in 35 files, with 55 passing tests |
| Job | Build a system of 5–8 files from one spec, in one session | Add a feature split into 4 subtasks, each a fresh session (like issues in a pipeline) |
| Tasks | Shop and inventory (stacking slots, buy and sell rules, refunds, saving); achievements (conditions, unlock events, save/restore) | Save versioning (strict parsing with line numbers, v1 → v2 → v3 migration, checksum, backups); tower generator (difficulty rules, deterministic seeded floors, pickups, hooked into runs and scoring) |
| Hidden tests | 32 and 28 | 58 and 35, split by subtask; after subtask *k* the tests of subtasks 1..*k* run |

Each task gives a fixed public API (the names the hidden tests call). Score per task: 85% the share
of hidden tests passing at the end (hard: times the share of the codebase's own tests still
passing, run from untouched copies), 15% the agent's own tests (they must mention every listed
class and pass), minus 10% per retry (at most half off). Changing or deleting an existing test file
scores 0. If the hidden tests don't compile against the code, each hidden test file is graded on its
own, so one missing method doesn't sink the rest. The results also list the requirement areas that
failed, the pass rate per subtask and any files changed outside `src/` and `tests/`. `./bench validate`
checks that the codebase passes its own tests, the starting code fails the hidden tests, and the
reference solution passes them all with full marks for its own tests.

**Bugs (`bugs-find`, `bugs-fix-easy`, `bugs-fix-hard`).** Suggested weights when combined: find 40%,
fix easy 25%, fix hard 35%.

*Finding* is a direct call, one file at a time with line numbers. The 10 files (77–163 lines) are
game code: inventory, buffs, damage, health bar, cloud save, quests, combos, and three Unity scripts.
Bug types: off-by-one, missing null check, wrong comparison, integer division, changing a list inside
`foreach`, float `==`, an event never unsubscribed, a missing `await`, and Unity physics in `Update`,
`GetComponent` every frame, `Destroy(this)` instead of the GameObject, a coroutine started twice.
The clean files contain the same patterns written correctly. A reported line within 2 lines of a
planted bug finds it; the type is recorded but not required. Score = F1 (precision and recall
together), so reporting every line doesn't pay. The results list found/missed per bug type and the
false-alarm rate. `./bench validate` checks every plain C# bug with a test that fails while that bug
alone is present and passes once it's fixed, checks the clean files pass their tests, and compiles
the Unity scripts against small UnityEngine stubs.

*Fixing* plants one bug per task in the systems-hard codebase. The agent must find the cause, add a
regression test as a new file and fix the code; it can't run anything, and gets the results back
for up to 2 retries (hard tasks only learn how many hidden checks still fail, not their names).

| | Easy | Hard |
|---|---|---|
| The agent gets | A failing test and its output | A player's bug report: symptoms, sometimes a wrong guess at the cause |
| Bugs | Used-up items stay in the bag as "x0"; `look` lists dead enemies; layout errors give the wrong line number | Saved gems are replaced instead of added (report blames the save file); mistyped commands use turns (report blames scoring); bomb kills never pay out (`Hp < 0` while damage stops at 0) |

Score per task: hidden share × (50 fixed + 20 existing tests still pass + 10 focused fix) + 20 for a
real regression test, minus 10% per retry (at most half off). *Real* means it builds, fails on the
buggy code and passes on the fixed code. *Focused* means at most 2 × the reference fix's lines + 4
changed. Changing an existing test file scores 0. `./bench validate` checks that each planted bug
slips past all 55 existing tests, fails the hidden tests, and that the original code plus a
reference regression test scores 100.

**Tools (`tools-git`, `tools-sqlite`, `tools-unity`).** Whether the agent gets real work done through
a tool: its commands and file formats, checking its own results, recovering from errors. Only the end
state is checked, not how the agent got there. Score per task: the share of checks passed, minus 10%
per retry (at most half off); failed checks go back to the agent for up to 2 retries. The reports
also show tool calls, broken tool calls and *repeated* tool calls (the same tool with the same
arguments within 3 replies, a sign of being stuck).

| Tool | Tasks | Where it runs |
|---|---|---|
| Git | Branch and commit with an exact message; find the commit that broke a test among 30 (e.g. `git bisect`); merge two branches that changed the same function and combine both (hidden tests); revert an old commit on a shared branch without rewriting history; split mixed uncommitted changes, including two hunks of one file, into two commits | Throwaway repos built by a script with fixed authors and dates (identical hashes every time), no remote. Your repos and git identity are never used. |
| SQLite | Answer 5 questions as exact CSV files; add a `seasons` table with a foreign key, fill it from run dates and index it; clean duplicates, negative heights and impossible times by given rules; add the index a slow query needs (`EXPLAIN QUERY PLAN`) | A telemetry database built from a fixed seed (600 players, 6,000 sessions, about 30,000 runs). Checks compare against an untouched copy the agent never sees. |
| Unity | An editor script that builds a scene (camera, 2D physics objects, Build Settings); a ScriptableObject table and a prefab that uses it; a uGUI menu with a layout group; a `Health` component with EditMode tests | Unity 6000.3 in the GameCI container: it runs the agent's editor method and a hidden checker, or the Unity test runner with hidden tests. Compile errors go back to the agent. |

The Git and SQLite starting points are built, and checked, in a small pinned tools container
(`tools/`: Python 3.12, git, sqlite3), so a machine needs only Docker. The agent's container has git
and sqlite3 too. `./bench validate` checks that the untouched start fails each task, a reference
solution passes every check, and two setups of a task are identical.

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
