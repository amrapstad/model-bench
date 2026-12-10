# The tools container: builds the starting Git repos and SQLite databases, and runs the checks on
# what the agent left behind. A machine needs only Docker, not its own git or sqlite, and every
# machine checks with the same versions. No network at run time.
FROM python:3.12.8-slim-bookworm

RUN apt-get update \
 && apt-get install -y --no-install-recommends git sqlite3 \
 && rm -rf /var/lib/apt/lists/*

# Fixed identity and no user config, so commits made here never carry anyone's real name.
ENV HOME=/tmp \
    GIT_CONFIG_NOSYSTEM=1 \
    GIT_AUTHOR_NAME="Bench Setup" GIT_AUTHOR_EMAIL="setup@example.invalid" \
    GIT_COMMITTER_NAME="Bench Setup" GIT_COMMITTER_EMAIL="setup@example.invalid" \
    TZ=UTC

WORKDIR /work
