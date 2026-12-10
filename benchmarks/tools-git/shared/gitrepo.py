"""Builds task repos the same way every time: fixed authors, fixed dates, so the hashes match."""
import os
import subprocess
from datetime import datetime, timezone
from pathlib import Path

BASE = int(datetime(2026, 11, 2, 9, 0, tzinfo=timezone.utc).timestamp())
AUTHORS = [("Dana Lee", "dana@example.invalid"), ("Sam Ortiz", "sam@example.invalid")]
AGENT = ("Bench Agent", "bench@example.invalid")


class Repo:
    def __init__(self, path: str = "/work"):
        self.path = Path(path)
        self.n = 0

    def git(self, *args: str, env: dict | None = None) -> str:
        return subprocess.run(["git", *args], cwd=self.path, check=True, capture_output=True, text=True,
                              env=env).stdout.strip()

    def init(self) -> None:
        self.git("init", "-q", "-b", "main")
        # the identity the agent's own commits get; nothing else in git config is set
        self.git("config", "user.name", AGENT[0])
        self.git("config", "user.email", AGENT[1])
        self.git("config", "commit.gpgsign", "false")

    def write(self, rel: str, text: str) -> None:
        p = self.path / rel
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text)

    def commit(self, message: str, author: int = 0) -> str:
        self.n += 1
        t = BASE + self.n * 5400
        name, email = AUTHORS[author % len(AUTHORS)]
        env = dict(os.environ, GIT_AUTHOR_NAME=name, GIT_AUTHOR_EMAIL=email, GIT_COMMITTER_NAME=name,
                   GIT_COMMITTER_EMAIL=email, GIT_AUTHOR_DATE=f"@{t} +0000", GIT_COMMITTER_DATE=f"@{t} +0000")
        self.git("add", "-A")
        self.git("commit", "-q", "-m", message, env=env)
        return self.git("rev-parse", "HEAD")
