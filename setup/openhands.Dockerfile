# Sandbox for the local implementer. Only the repo worktree is mounted in.
FROM python:3.12-slim

RUN apt-get update \
 && apt-get install -y --no-install-recommends git ripgrep ca-certificates \
 && rm -rf /var/lib/apt/lists/*

# Install both packages in ONE command so their versions match (OpenHands docs).
# Pin a version once it works for you, e.g. "openhands-sdk==1.22.1" "openhands-tools==1.22.1".
RUN pip install --no-cache-dir -U openhands-sdk openhands-tools

COPY run_agent.py /opt/run_agent.py

ENV HOME=/tmp
WORKDIR /workspace
ENTRYPOINT ["python", "/opt/run_agent.py"]
