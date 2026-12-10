"""Unity in the GameCI container (unityci/editor), for the tools-unity benchmark.

The Unity login comes from a local, git-ignored `.env` (UNITY_EMAIL, UNITY_PASSWORD), the same pair
the to-the-top deploy gives GameCI. `./bench unity-activate` activates once; the license is kept in
two Docker volumes, and every Unity container gets the same hostname, MAC address and machine id, so
Unity sees the same machine each time and no new activation is used. `./bench unity-release` gives
the seat back. Without a login the Unity benchmark is skipped, not scored 0.
"""
import os
import re
import shutil
import subprocess
import uuid
from pathlib import Path

from .config import ROOT

IMAGE = "unityci/editor:ubuntu-6000.3.29f1-base-4"
VOLUMES = {"model-bench-unity-share": "/root/.local/share/unity3d",
           "model-bench-unity-config": "/root/.config/unity3d"}
HOSTNAME = "model-bench-unity"
MAC = "02:42:ac:11:00:42"
STATE = ROOT / ".cache" / "unity"
_ERROR = re.compile(r"(Assets/[^\s(]+\(\d+,\d+\)): error (CS\d+): (.*)")


def credentials() -> dict | None:
    values = {}
    env = ROOT / ".env"
    if env.exists():
        for line in env.read_text().splitlines():
            if "=" in line and not line.lstrip().startswith("#"):
                k, v = line.split("=", 1)
                values[k.strip()] = v.strip().strip('"').strip("'")
    for k in ("UNITY_EMAIL", "UNITY_PASSWORD"):
        values.setdefault(k, os.environ.get(k, ""))
    return values if values["UNITY_EMAIL"] and values["UNITY_PASSWORD"] else None


def image_exists() -> bool:
    return subprocess.run(["docker", "image", "inspect", IMAGE], capture_output=True).returncode == 0


def pull_image() -> None:
    subprocess.run(["docker", "pull", IMAGE], check=True)


def _machine_id() -> Path:
    """A fixed machine id for every Unity container, made once per checkout."""
    STATE.mkdir(parents=True, exist_ok=True)
    path = STATE / "machine-id"
    if not path.exists():
        path.write_text(uuid.uuid4().hex + "\n")
    return path


def _docker(mounts: list[str], script: str, env_file: Path | None = None, timeout_s: int = 1800) -> subprocess.CompletedProcess:
    cmd = ["docker", "run", "--rm", "--hostname", HOSTNAME, "--mac-address", MAC,
           "-v", f"{_machine_id().resolve()}:/etc/machine-id:ro"]
    for vol, target in VOLUMES.items():
        cmd += ["-v", f"{vol}:{target}"]
    for m in mounts:
        cmd += ["-v", m]
    if env_file:
        cmd += ["--env-file", str(env_file)]
    cmd += [IMAGE, "bash", "-c", script]
    try:
        return subprocess.run(cmd, capture_output=True, text=True, timeout=timeout_s)
    except subprocess.TimeoutExpired:
        return subprocess.CompletedProcess(cmd, 124, "", f"timed out after {timeout_s} s")


def _env_file() -> Path:
    creds = credentials()
    if not creds:
        raise RuntimeError("no Unity login: put UNITY_EMAIL and UNITY_PASSWORD in .env")
    path = STATE / "login.env"
    STATE.mkdir(parents=True, exist_ok=True)
    path.write_text(f"UNITY_EMAIL={creds['UNITY_EMAIL']}\nUNITY_PASSWORD={creds['UNITY_PASSWORD']}\n")
    path.chmod(0o600)
    return path


CLIENT = "/opt/unity/Editor/Data/Resources/Licensing/Client/Unity.Licensing.Client"


def activated() -> bool:
    """True when the stored license lets the editor run headless (batch mode). A Personal seat
    is an entitlement, not a Unity_lic.ulf file, so ask the licensing client rather than look
    for files: a stray file in licenses/ does not mean the editor will start."""
    r = _docker([], f"{CLIENT} --showEntitlements 2>&1", timeout_s=300)
    return "com.unity.editor.headless" in r.stdout


def activate() -> tuple[bool, str]:
    """Activates a seat the way GameCI does for a Personal license: the licensing client takes
    any seat the account has (Personal if none), and stores the entitlement in the volume.
    The editor's own -username/-password route returns a license without headless mode."""
    env = _env_file()
    try:
        r = _docker([], f'{CLIENT} --activate-all --include-personal '
                        '--username "$UNITY_EMAIL" --password "$UNITY_PASSWORD"', env_file=env, timeout_s=900)
    finally:
        env.unlink(missing_ok=True)
    return activated(), (r.stdout + r.stderr)[-3000:]


def release() -> tuple[bool, str]:
    """Gives the seat back to the Unity account."""
    env = _env_file()
    try:
        r = _docker([], f'{CLIENT} --deactivate-all --username "$UNITY_EMAIL" --password "$UNITY_PASSWORD"',
                    env_file=env, timeout_s=600)
    finally:
        env.unlink(missing_ok=True)
    return r.returncode == 0, (r.stdout + r.stderr)[-2000:]


def status() -> tuple[bool, str]:
    """(ready, why not). Ready means login, image and an activated license are all there."""
    if not credentials():
        return False, "no Unity login in .env (UNITY_EMAIL, UNITY_PASSWORD): the Unity benchmark is skipped"
    if not image_exists():
        return False, f"{IMAGE} not pulled (./bench setup pulls it; several GB)"
    if not activated():
        return False, "Unity license not activated (./bench unity-activate)"
    return True, "ready"


def run(project: Path, out: Path, args: str, timeout_s: int = 1800) -> tuple[int, str]:
    """Runs the editor in batch mode on `project` with extra arguments. The log goes to out/unity.log.
    Files made in the container are handed back to you afterwards."""
    out.mkdir(parents=True, exist_ok=True)
    uid, gid = os.getuid(), os.getgid()
    script = (f"unity-editor -batchmode -nographics -logFile /out/unity.log -projectPath /project {args}; "
              f"code=$?; chown -R {uid}:{gid} /project /out; exit $code")
    r = _docker([f"{project.resolve()}:/project", f"{out.resolve()}:/out"], script, timeout_s=timeout_s)
    log = (out / "unity.log").read_text(errors="replace") if (out / "unity.log").exists() else r.stdout + r.stderr
    return r.returncode, log


def compile_errors(log: str) -> list[str]:
    seen = []
    for m in _ERROR.finditer(log):
        text = f"{m.group(1)}: error {m.group(2)}: {m.group(3).strip()}"
        if text not in seen:
            seen.append(text)
    return seen


def library_cache() -> Path:
    return STATE / "Library"


def prime(project_template: Path) -> tuple[bool, str]:
    """Imports the empty project once and keeps its Library folder, so later runs start fast."""
    work = STATE / "prime"
    if work.exists():
        shutil.rmtree(work)
    shutil.copytree(project_template, work)
    code, log = run(work, STATE / "prime-out", "-quit", timeout_s=3600)
    if code != 0 or not (work / "Library").exists():
        return False, log[-2000:]
    if library_cache().exists():
        shutil.rmtree(library_cache())
    shutil.move(str(work / "Library"), library_cache())
    shutil.rmtree(work, ignore_errors=True)
    return True, "ok"
