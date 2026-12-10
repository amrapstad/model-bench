# The agent under test: OpenHands (SDK + tools) talking to the model through Ollama's
# OpenAI-compatible API. Only the task's workspace and task file are mounted in.
FROM python:3.12-slim

RUN apt-get update \
 && apt-get install -y --no-install-recommends git ripgrep sqlite3 ca-certificates \
 && rm -rf /var/lib/apt/lists/*

# Pinned so every machine runs the same agent. Bump both together, and the image tag in bench.toml.
RUN pip install --no-cache-dir "openhands-sdk==1.66.0" "openhands-tools==1.66.0"

COPY run_agent.py /opt/run_agent.py

ENV HOME=/tmp
WORKDIR /workspace
ENTRYPOINT ["python", "/opt/run_agent.py"]
