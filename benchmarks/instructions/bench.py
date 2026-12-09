"""Understanding requirements and instructions. Four parts, all graded by code (no AI judge):

A (30%) 20 prompts with rules a script checks: format, content, order, priority, memory over turns.
B (30%) 6 numbered specs: classify statements, find planted contradictions and gaps, pick questions.
C (25%) 4 C# tasks whose difficulty is in the requirements (units, rounding, rule order, exceptions).
D (15%) 3 easy agent jobs with explicit limits (which files, exact paths, formats).
"""
import importlib.util
import json
import re
from pathlib import Path

from benchkit import codetask
from benchkit.config import ROOT

HERE = Path(__file__).parent


def _load(name: str):
    """This benchmark's own modules, under unique names so they never clash with another benchmark's."""
    spec = importlib.util.spec_from_file_location(f"instructions_{name}", HERE / f"{name}.py")
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


agent_part = _load("agent_part")
CHECKS = _load("checks").CHECKS
_prompts = _load("prompts")
PROMPTS, EXAMPLES = _prompts.PROMPTS, _prompts.EXAMPLES
_specs = _load("specs")
SPECS, spec_prompt = _specs.SPECS, _specs.prompt

NAME = "Instructions"
DESCRIPTION = "Follows rules exactly: 20 rule prompts, 6 specs with planted problems, 4 detail-heavy code tasks, 3 agent jobs with limits."
WEIGHTS = {"A": 0.30, "B": 0.30, "C": 0.25, "D": 0.15}


# ------------------------------------------------------------------ Part A

def evaluate_prompt(p: dict, replies: list[str]) -> list[tuple[str, int, bool, str]]:
    results = []
    for name, args in p["checks"]:
        args = dict(args)
        for turn in args.pop("replies", [len(p["turns"])]):
            ok, note = CHECKS[name](replies[turn - 1], **args)
            results.append((name, turn, bool(ok), note))
    return results


def part_a(ctx) -> dict:
    kept = total = perfect = 0
    rows = []
    for p in PROMPTS:
        messages = [{"role": "system", "content": p["system"]}] if p.get("system") else []
        replies = []
        for turn in p["turns"]:
            messages.append({"role": "user", "content": turn})
            text = ctx.chat(messages)["message"]["content"]
            replies.append(text)
            messages.append({"role": "assistant", "content": text})
        res = evaluate_prompt(p, replies)
        k = sum(r[2] for r in res)
        kept, total, perfect = kept + k, total + len(res), perfect + (k == len(res))
        rows.append({"id": p["id"], "kept": k, "rules": len(res),
                     "broken": [f"{r[0]}: {r[3]}" for r in res if not r[2]], "replies": replies})
    (ctx.out_dir / "part-a.json").write_text(json.dumps(rows, indent=2))
    ctx.log(f"Part A: {kept}/{total} rules kept, {perfect}/{len(PROMPTS)} prompts perfect")
    return {"score": 100 * kept / total, "items": len(PROMPTS), "perfect": perfect,
            "summary": f"A {kept}/{total} rules ({perfect}/{len(PROMPTS)} perfect)"}


# ------------------------------------------------------------------ Part B

def parse_json_object(text: str) -> dict | None:
    m = re.search(r"\{.*\}", text or "", re.S)
    if not m:
        return None
    try:
        v = json.loads(m.group(0))
        return v if isinstance(v, dict) else None
    except ValueError:
        return None


def score_spec(spec: dict, answer: dict | None) -> dict:
    if answer is None:
        return {"score": 0.0, "statements": 0, "found": 0, "false_alarms": 0, "questions": 0.0, "parsed": False}
    got = {str(k): str(v).strip().lower() for k, v in (answer.get("statements") or {}).items()}
    correct = sum(got.get(str(i)) == label for i, (_, label) in enumerate(spec["statements"], 1))
    planted = spec["problems"]
    matched, false_alarms = set(), 0
    for item in answer.get("problems") or []:
        sents = set()
        for s in (item.get("sentences") if isinstance(item, dict) else []) or []:
            try:
                sents.add(int(str(s).lstrip("Ss")))
            except ValueError:
                pass
        hit = None
        if 0 < len(sents) <= 4:
            for i, prob in enumerate(planted):
                if i not in matched and all(sents & set(g) for g in prob["groups"]):
                    hit = i
                    break
        if hit is None:
            false_alarms += 1
        else:
            matched.add(hit)
    problem_score = max(0.0, (len(matched) - 0.5 * false_alarms) / len(planted))
    chosen = {str(q).strip().upper()[:1] for q in answer.get("questions") or [] if str(q).strip()}
    want = set(spec["correct_questions"])
    q_score = len(chosen & want) / len(chosen | want) if chosen | want else 1.0
    score = 0.5 * correct / len(spec["statements"]) + 0.3 * problem_score + 0.2 * q_score
    return {"score": round(score, 4), "statements": correct, "found": len(matched),
            "planted": len(planted), "false_alarms": false_alarms, "questions": round(q_score, 2), "parsed": True}


def part_b(ctx) -> dict:
    rows = []
    for spec in SPECS:
        text = ctx.chat([{"role": "user", "content": spec_prompt(spec)}])["message"]["content"]
        r = score_spec(spec, parse_json_object(text))
        r.update(id=spec["id"], reply=text)
        rows.append(r)
        ctx.log(f"Part B {spec['id']}: statements {r['statements']}/10, problems {r['found']}/{len(spec['problems'])}"
                f" (+{r['false_alarms']} false), questions {r['questions']}")
    (ctx.out_dir / "part-b.json").write_text(json.dumps(rows, indent=2))
    avg = sum(r["score"] for r in rows) / len(rows)
    perfect = sum(r["score"] >= 0.999 for r in rows)
    return {"score": 100 * avg, "items": len(rows), "perfect": perfect,
            "summary": f"B {sum(r['statements'] for r in rows)}/{10 * len(rows)} statements, "
                       f"{sum(r['found'] for r in rows)}/{sum(len(s['problems']) for s in SPECS)} problems, "
                       f"{sum(r['false_alarms'] for r in rows)} false alarms"}


# ------------------------------------------------------------------ Parts C and D

def part_c(ctx) -> dict:
    r = codetask.run_all(ctx, HERE / "code")
    return {"score": r["score"], "items": len(r["tasks"]), "perfect": sum(t["passed"] for t in r["tasks"]),
            "first_try": sum(t["first_try"] for t in r["tasks"]),
            "summary": f"C {sum(t['tests_passed'] for t in r['tasks'])}/{sum(t['tests_total'] for t in r['tasks'])} tests",
            "tasks": r["tasks"]}


def part_d(ctx) -> dict:
    rows = [agent_part.run_task(ctx, t) for t in agent_part.tasks()]
    limits = [ok for r in rows for ok in r["limits"].values()]
    return {"score": sum(r["score"] for r in rows) / len(rows), "items": len(rows),
            "perfect": sum(r["perfect"] for r in rows), "first_try": sum(r["first_try"] for r in rows),
            "summary": f"D {sum(limits)}/{len(limits)} limits kept", "tasks": rows}


def run(ctx) -> dict:
    parts = {"A": part_a(ctx), "B": part_b(ctx), "C": part_c(ctx), "D": part_d(ctx)}
    score = sum(WEIGHTS[k] * parts[k]["score"] for k in parts)
    items = sum(p["items"] for p in parts.values())
    perfect = sum(p["perfect"] for p in parts.values())
    first = parts["A"]["perfect"] + parts["B"]["perfect"] + parts["C"]["first_try"] + parts["D"]["first_try"]
    return {
        "score": round(score, 1),
        "summary": "; ".join(p["summary"] for p in parts.values()),
        "passed": perfect == items, "first_try": first == items,
        "pass_rate": round(100 * perfect / items, 1), "first_try_rate": round(100 * first / items, 1),
        "details": {f"part_{k}": round(p["score"], 1) for k, p in parts.items()},
        "parts": {k: {kk: vv for kk, vv in p.items() if kk != "tasks"} for k, p in parts.items()},
        "tasks": {"C": parts["C"].get("tasks"), "D": parts["D"].get("tasks")},
    }


# ------------------------------------------------------------------ validate

def validate(cfg) -> list[str]:
    problems = []
    for p in PROMPTS:                                   # A: example replies pass / fail
        good, bad = EXAMPLES[p["id"]]
        if not all(r[2] for r in evaluate_prompt(p, good)):
            problems.append(f"A {p['id']}: the correct example breaks a rule")
        if all(r[2] for r in evaluate_prompt(p, bad)):
            problems.append(f"A {p['id']}: the wrong example keeps every rule")
    for spec in SPECS:                                  # B: answer key scores 100, a sloppy answer less
        key = {"statements": {str(i): l for i, (_, l) in enumerate(spec["statements"], 1)},
               "problems": [{"sentences": [g[0] for g in pr["groups"]], "kind": pr["kind"]} for pr in spec["problems"]],
               "questions": spec["correct_questions"]}
        if score_spec(spec, key)["score"] < 0.999:
            problems.append(f"B {spec['id']}: the answer key doesn't score 100")
        if len(spec["statements"]) != 10:
            problems.append(f"B {spec['id']}: needs 10 statements")
        n = len(spec["sentences"])
        if any(s > n for pr in spec["problems"] for g in pr["groups"] for s in g):
            problems.append(f"B {spec['id']}: a planted problem points past the last sentence")
        sloppy = dict(key, problems=key["problems"] + [{"sentences": [1], "kind": "gap"}], questions=list("ABCDEF"))
        if score_spec(spec, sloppy)["score"] >= 0.999:
            problems.append(f"B {spec['id']}: false alarms and extra questions aren't penalized")
    problems += [f"C {p}" for p in codetask.validate(HERE / "code", ROOT / ".cache" / "validate" / "instructions-code")]
    problems += [f"D {p}" for p in agent_part.validate(ROOT / ".cache" / "validate" / "instructions-agent")]
    return problems
