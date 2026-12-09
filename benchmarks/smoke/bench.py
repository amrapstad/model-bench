"""Smoke test: proves the whole setup works for a model, end to end.

1. Chat: the model answers a simple question with a checkable answer (Ollama works).
2. Speed: writing and reading tokens per second (recorded, not scored).
3. Agent: the OpenHands container creates a file in its workspace (Docker + agent + model work).

Also an example of how a benchmark is written: copy this folder to start a new one.
"""
NAME = "Smoke test"
DESCRIPTION = "Chat answer, speed, and one tiny agent task: does the setup work for this model?"

from benchkit.ollama import tokens_per_second


def run(ctx) -> dict:
    # 1. Chat (a recorded direct call)
    reply = ctx.chat([{"role": "user", "content": "What is 17 * 23? Reply with the number only."}])
    answer = reply["message"]["content"].strip()
    chat_ok = "391" in answer
    write_tps, read_tps = tokens_per_second(reply)
    ctx.log(f"chat: {'right' if chat_ok else 'wrong'} ({answer[-40:]!r}), writes {write_tps} tok/s")

    # 2. Agent
    run = ctx.run_agent(
        "Create a file named hello.txt in the current folder containing exactly the text "
        "`model-bench ok` (no quotes, one line). Then finish.")
    hello = ctx.out_dir / "workspace" / "hello.txt"
    agent_ok = hello.exists() and hello.read_text().strip() == "model-bench ok"
    ctx.log(f"agent: {'PASS' if agent_ok else 'FAIL'} in {run.seconds:.0f}s (exit {run.exit_code})")

    score = 50 * chat_ok + 50 * agent_ok
    return {
        "passed": chat_ok and agent_ok, "first_try": chat_ok and agent_ok, "attempts": 1,
        "score": score,
        "summary": f"chat {'ok' if chat_ok else 'wrong'}, agent {'ok' if agent_ok else 'failed'}, "
                   f"{write_tps} tok/s writing",
        "details": {"chat_answer": answer, "writing_tps": write_tps, "reading_tps": read_tps,
                    "agent_seconds": run.seconds, "agent_exit": run.exit_code},
    }
