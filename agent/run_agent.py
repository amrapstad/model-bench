"""Runs one task with the OpenHands agent against a model served by Ollama.

Runs inside the agent container: the workspace is mounted at /workspace and the task at
/task/task.md. Settings come from environment variables (set by benchkit/agent.py).
"""
import os
import sys
from pathlib import Path

from openhands.sdk import LLM, Agent, Conversation, Tool
from openhands.tools.file_editor import FileEditorTool
from openhands.tools.task_tracker import TaskTrackerTool
from openhands.tools.terminal import TerminalTool

TASK_FILE = Path(os.getenv("TASK_FILE", "/task/task.md"))
WORKSPACE = os.getenv("WORKSPACE", "/workspace")

if not os.getenv("LLM_MODEL"):
    sys.exit("LLM_MODEL is not set (e.g. openai/qwen4:35b-a3b)")
if not TASK_FILE.exists():
    sys.exit(f"Task file not found: {TASK_FILE}")

llm = LLM(
    # "openai/" prefix + Ollama's OpenAI-compatible endpoint, as the OpenHands docs use it.
    model=os.environ["LLM_MODEL"],
    base_url=os.getenv("LLM_BASE_URL", "http://host.docker.internal:11434/v1"),
    api_key=os.getenv("LLM_API_KEY", "local-llm"),
)

agent = Agent(
    llm=llm,
    tools=[
        Tool(name=TerminalTool.name),
        Tool(name=FileEditorTool.name),
        Tool(name=TaskTrackerTool.name),
    ],
)

conversation = Conversation(agent=agent, workspace=WORKSPACE)
conversation.send_message(TASK_FILE.read_text())
conversation.run()
print("AGENT_DONE")
