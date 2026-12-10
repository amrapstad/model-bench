"""Turns a benchmark's calls.jsonl and system.jsonl into the Plan 1 measurements."""
import json
import statistics
from pathlib import Path

PAGE_MB = 4096 / 1024**2
SWAP_UNRELIABLE_MB = 256          # more disk swap than this: the machine ran out of memory


def _load(path: Path) -> list[dict]:
    if not path.exists():
        return []
    return [json.loads(l) for l in path.read_text().splitlines() if l.strip()]


def _stats(values: list[float], digits: int = 1) -> dict | None:
    values = [v for v in values if v is not None]
    if not values:
        return None
    return {"avg": round(statistics.fmean(values), digits), "min": round(min(values), digits),
            "max": round(max(values), digits)}


def calls_summary(calls: list[dict], context_limit: int) -> dict:
    ok = [c for c in calls if not c.get("error")]
    tokens = sum(c.get("completion_tokens") or 0 for c in ok)
    gen_ms = sum(c.get("predicted_ms") or 0 for c in ok)
    prompt = sum(c.get("prompt_tokens") or 0 for c in ok)
    prompt_ms = sum(c.get("prompt_ms") or 0 for c in ok)
    ctx = [c.get("prompt_tokens") for c in ok if c.get("prompt_tokens")]
    big = [c for c in ok if (c.get("completion_tokens") or 0) >= 20]      # tiny replies are noisy
    think = sum(c.get("think_chunks") or 0 for c in ok)
    answer = sum(c.get("answer_chunks") or 0 for c in ok)
    return {
        "calls": len(calls),
        "writing_tps": {"overall": round(tokens / gen_ms * 1000, 1) if gen_ms else None,
                        **(_stats([c.get("writing_tps") for c in big]) or {})},
        "reading_tps": {"overall": round(prompt / prompt_ms * 1000, 1) if prompt_ms else None},
        "first_token_s": _stats([c.get("first_token_s") for c in ok], 2),
        "context": {
            "max": max(ctx) if ctx else None,
            "avg": round(statistics.fmean(ctx)) if ctx else None,
            "growth_per_call": round((ctx[-1] - ctx[0]) / (len(ctx) - 1)) if len(ctx) > 1 else 0,
            "limit": context_limit,
            "cutoff_warnings": sum(1 for t in ctx if t >= 0.98 * context_limit),
        },
        "tokens_written": tokens,
        "thinking": {
            "total_s": round(sum(c.get("think_s") or 0 for c in ok), 1),
            "per_call_s": _stats([c.get("think_s") for c in ok]),
            "share_of_tokens": round(think / (think + answer), 3) if think + answer else 0,
        },
        "problems": {
            "errors": sum(1 for c in calls if c.get("error")),
            "empty_replies": sum(1 for c in ok if c.get("empty")),
            "bad_tool_calls": sum(c.get("bad_tool_args") or 0 for c in ok),
            "hit_token_limit": sum(1 for c in ok if c.get("finish_reason") == "length"),
        },
        "tool_calls": sum(c.get("tool_calls") or 0 for c in ok),
        "repeated_tool_calls": _repeats(ok),
    }


def _repeats(calls: list[dict], window: int = 3) -> int:
    """Tool calls identical (same tool and arguments) to one in the previous `window` replies: an
    agent that is stuck tends to run the same command again and again."""
    recent, count = [], 0
    for c in calls:
        sigs = c.get("tool_sigs") or []
        count += sum(1 for s in sigs if any(s in r for r in recent))
        recent = (recent + [set(sigs)])[-window:]
    return count


def system_summary(samples: list[dict]) -> dict:
    col = lambda k: [s[k] for s in samples if k in s]
    swap_in = sum(col("swap_in_pages")) * PAGE_MB
    swap_out = sum(col("swap_out_pages")) * PAGE_MB
    loads = [s["event"] for s in samples if str(s.get("event", "")).startswith("loaded")]
    last_model = next((s for s in reversed(samples) if s.get("model_size_gb")), {})
    size, vram = last_model.get("model_size_gb"), last_model.get("model_vram_gb")
    return {
        "samples": len(samples),
        "cpu_util": _stats(col("cpu_util")),
        "ram_used_gb": _stats(col("ram_used_gb")),
        "model_process_gb": _stats(col("model_rss_gb")),
        "gpu_util": _stats(col("gpu_util")),
        "vram_used_gb": _stats([v / 1024 for v in col("vram_used_mb")], 2),
        "gpu_power_w": _stats(col("gpu_power_w")),
        "gpu_temp_c": _stats(col("gpu_temp_c")),
        "swapping": {
            # 1. how the model is split between VRAM and RAM
            "model_size_gb": size, "model_in_vram_gb": vram,
            "model_in_ram_gb": round(size - vram, 2) if size is not None and vram is not None else None,
            # 2. traffic between RAM and VRAM over PCIe
            "pcie_to_gpu_mbs": _stats(col("pcie_rx_mbs")),
            "pcie_from_gpu_mbs": _stats(col("pcie_tx_mbs")),
            # 3. the model reloaded during the benchmark (the warm-up load happens before sampling)
            "reloads": len(loads),
            # 4. the operating system moving RAM to disk
            "disk_swap_in_mb": round(swap_in, 1), "disk_swap_out_mb": round(swap_out, 1),
        },
        "unreliable": swap_in + swap_out > SWAP_UNRELIABLE_MB,
    }


def summarize(out_dir: Path, context_limit: int) -> dict:
    return {"calls": calls_summary(_load(out_dir / "calls.jsonl"), context_limit),
            "system": system_summary(_load(out_dir / "system.jsonl"))}


def combine(results: list[dict]) -> dict:
    """Average over repeats: score mean and spread, and the main measurements' means."""
    scores = [r["score"] for r in results if r.get("score") is not None]
    out = {"repeats": len(results), "errors": sum(1 for r in results if r.get("score") is None)}
    if scores:
        out["score"] = round(statistics.fmean(scores), 1)
        out["score_spread"] = round(statistics.stdev(scores), 1) if len(scores) > 1 else 0.0
        out["score_min"], out["score_max"] = min(scores), max(scores)
        # 95% margin of error of the mean, used by early stopping
        out["margin"] = round(1.96 * out["score_spread"] / len(scores) ** 0.5, 1) if len(scores) > 1 else None
    else:
        out["score"] = None
    pick = lambda f: [f(r) for r in results if r.get("metrics")]
    def mean(values):
        values = [v for v in values if v is not None]
        return round(statistics.fmean(values), 1) if values else None
    out["minutes"] = mean([r.get("minutes") for r in results])
    out["writing_tps"] = mean(pick(lambda r: r["metrics"]["calls"]["writing_tps"].get("overall")))
    out["reading_tps"] = mean(pick(lambda r: r["metrics"]["calls"]["reading_tps"].get("overall")))
    out["context_max"] = max([v for v in pick(lambda r: r["metrics"]["calls"]["context"]["max"]) if v] or [0]) or None
    out["think_s"] = mean(pick(lambda r: r["metrics"]["calls"]["thinking"]["total_s"]))
    out["cpu_util"] = mean(pick(lambda r: (r["metrics"]["system"]["cpu_util"] or {}).get("avg")))
    out["gpu_util"] = mean(pick(lambda r: (r["metrics"]["system"]["gpu_util"] or {}).get("avg")))
    out["ram_peak_gb"] = max([v for v in pick(lambda r: (r["metrics"]["system"]["ram_used_gb"] or {}).get("max")) if v] or [0]) or None
    out["vram_peak_gb"] = max([v for v in pick(lambda r: (r["metrics"]["system"]["vram_used_gb"] or {}).get("max")) if v] or [0]) or None
    out["pcie_to_gpu_mbs"] = mean(pick(lambda r: (r["metrics"]["system"]["swapping"]["pcie_to_gpu_mbs"] or {}).get("avg")))
    out["reloads"] = sum(pick(lambda r: r["metrics"]["system"]["swapping"]["reloads"]))
    # Benchmarks with several tasks report task-level rates; otherwise the repeat's own pass/fail counts.
    out["passed_first_try"] = mean([r.get("first_try_rate", 100.0 * bool(r.get("first_try")))
                                    for r in results if "first_try_rate" in r or "first_try" in r])
    out["passed"] = mean([r.get("pass_rate", 100.0 * bool(r.get("passed")))
                          for r in results if "pass_rate" in r or "passed" in r])
    return out
