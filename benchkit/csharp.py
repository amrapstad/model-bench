"""Grades C# in the pinned .NET container (grader/): compile, run NUnit tests, read the results.

The container has no network, runs as your user, and only sees one work folder.
"""
import os
import re
import shutil
import subprocess
import xml.etree.ElementTree as ET
from dataclasses import dataclass, field
from pathlib import Path

from .config import ROOT

IMAGE = "model-bench-dotnet:8.0.404"
_ERROR = re.compile(r"(?:/opt/template/)?(?P<where>[^\s:]*\(\d+,\d+\))?:? ?error (?P<code>CS\d+): (?P<msg>.*?)(?: \[.*\])?$")


@dataclass
class Grade:
    status: str                                   # "build-failed", "tested" or "timeout"
    errors: list[str] = field(default_factory=list)          # compile errors, deduplicated
    tests: dict[str, dict] = field(default_factory=dict)     # name -> {"passed": bool, "message": str}

    @property
    def compiled(self) -> bool:
        return self.status != "build-failed"

    @property
    def passed(self) -> int:
        return sum(1 for t in self.tests.values() if t["passed"])

    @property
    def total(self) -> int:
        return len(self.tests)

    @property
    def all_passed(self) -> bool:
        return self.status == "tested" and self.total > 0 and self.passed == self.total

    def feedback(self, limit: int = 3000) -> str:
        """What a model gets back on a retry: compile errors, or failing tests with expected/actual."""
        if self.status == "build-failed":
            text = "The code does not compile:\n" + "\n".join(self.errors[:25])
        elif self.status == "timeout":
            text = "The tests did not finish in time (an endless loop or very slow code?)."
        else:
            failed = [f"- {name}: {t['message']}" for name, t in self.tests.items() if not t["passed"]]
            text = f"{len(failed)} of {self.total} tests failed:\n" + "\n".join(failed)
        return text[:limit]


def image_exists() -> bool:
    return subprocess.run(["docker", "image", "inspect", IMAGE], capture_output=True).returncode == 0


def build_image() -> None:
    subprocess.run(["docker", "build", "-t", IMAGE, str(ROOT / "grader")], check=True)


def _put(files, dest: Path) -> None:
    """files: {name: source}, a folder (only its .cs files are taken, keeping subfolders), or a
    list of those."""
    dest.mkdir(parents=True, exist_ok=True)
    if files is None:
        return
    if isinstance(files, list):
        for part in files:
            _put(part, dest)
        return
    if isinstance(files, Path):
        for src in files.rglob("*.cs"):
            if any(p in ("bin", "obj") or p.startswith(".") for p in src.relative_to(files).parts):
                continue
            target = dest / src.relative_to(files)
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(src, target)
        return
    for name, text in files.items():
        (dest / name).parent.mkdir(parents=True, exist_ok=True)
        (dest / name).write_text(text)


def grade(core: dict[str, str] | Path | None, tests: dict[str, str] | Path | None,
          work_dir: Path, timeout_s: int = 90) -> Grade:
    """Compiles `core` (the code under test) with `tests` and runs them. Both are either
    {file name: source} or a folder of .cs files. work_dir must be inside your home folder
    (Docker Desktop only shares that) and is replaced."""
    if work_dir.exists():
        shutil.rmtree(work_dir)
    _put(core, work_dir / "core")
    _put(tests, work_dir / "tests")
    (work_dir / "out").mkdir(parents=True)
    cmd = ["docker", "run", "--rm", "--network", "none", "--memory", "2g",
           "--user", f"{os.getuid()}:{os.getgid()}", "-e", f"GRADE_TIMEOUT={timeout_s}",
           "-v", f"{work_dir.resolve()}:/work", IMAGE]
    try:
        subprocess.run(cmd, capture_output=True, text=True, timeout=timeout_s + 180)
    except subprocess.TimeoutExpired:
        return Grade("timeout")
    out = work_dir / "out"
    status = (out / "status").read_text().strip() if (out / "status").exists() else "build-failed"
    result = Grade(status)
    if status == "build-failed":
        seen = []
        log = (out / "build.log").read_text(errors="replace") if (out / "build.log").exists() else ""
        for line in log.splitlines():
            m = _ERROR.search(line)
            if m:
                where = m.group("where") or ""
                text = f"{where}: error {m.group('code')}: {m.group('msg')}".lstrip(": ")
                if text not in seen:
                    seen.append(text)
        result.errors = seen or [log[-1500:] or "build failed (no output)"]
        return result
    trx = out / "results.trx"
    if trx.exists():
        ns = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
        for r in ET.parse(trx).getroot().iterfind(".//t:UnitTestResult", ns):
            msg = r.find(".//t:ErrorInfo/t:Message", ns)
            name = r.get("testName", "?").split(".")[-1] if "(" not in r.get("testName", "") else r.get("testName")
            result.tests[name] = {"passed": r.get("outcome") == "Passed",
                                  "message": " ".join((msg.text or "").split())[:400] if msg is not None else ""}
    return result
