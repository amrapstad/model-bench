"""The call log: one JSON line per model call, written by the proxy (agent calls) and by
Context.chat (direct calls). The runner points it at the current benchmark's calls.jsonl."""
import json
import threading
import time
from pathlib import Path

_lock = threading.Lock()
_target: Path | None = None


def set_target(path: Path | None) -> None:
    global _target
    with _lock:
        _target = path


def record(entry: dict) -> None:
    entry.setdefault("t", round(time.time(), 3))
    with _lock:
        if _target is not None:
            with _target.open("a") as fh:
                fh.write(json.dumps(entry) + "\n")


class CallTimer:
    """Timestamps one streamed call: when anything arrived, when thinking started, when the real
    answer (text or a tool call) started, and when it ended."""

    def __init__(self, kind: str, model: str):
        self.kind, self.model = kind, model
        self.start = time.monotonic()
        self.first_any = self.first_think = self.first_answer = None
        self.think_chunks = self.answer_chunks = 0
        self.tool_calls = 0

    def thinking(self) -> None:
        now = time.monotonic()
        self.first_any = self.first_any or now
        self.first_think = self.first_think or now
        self.think_chunks += 1

    def answer(self, tool_calls: int = 0) -> None:
        now = time.monotonic()
        self.first_any = self.first_any or now
        self.first_answer = self.first_answer or now
        self.answer_chunks += 1
        self.tool_calls += tool_calls

    def finish(self, **fields) -> dict:
        end = time.monotonic()
        rel = lambda t: None if t is None else round(t - self.start, 3)
        think_end = self.first_answer or end
        entry = {
            "kind": self.kind, "model": self.model,
            "total_s": round(end - self.start, 3),
            "first_token_s": rel(self.first_any),
            "think_s": round(think_end - self.first_think, 3) if self.first_think else 0.0,
            "think_chunks": self.think_chunks, "answer_chunks": self.answer_chunks,
            "tool_calls": self.tool_calls,
        }
        entry.update(fields)
        record(entry)
        return entry
