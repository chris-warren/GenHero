"""Self-healing environment setup for GenHero's chart generator.

Standard library only: this runs under whatever system Python launched us,
before any third-party package is installed.

ensure() makes sure that:
  1. the audio2chart source exists at python/audio2chart (pinned commit),
  2. a virtualenv exists at python/.venv,
  3. requirements.txt is installed into it (re-installed when the file changes).
"""

import hashlib
import json
import shutil
import subprocess
import sys
import tempfile
import urllib.request
import venv
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent
A2C_DIR = ROOT / "audio2chart"
VENV_DIR = ROOT / ".venv"
REQUIREMENTS = ROOT / "requirements.txt"
STAMP = VENV_DIR / "genhero_installed.txt"

# Pinned upstream commit so upstream changes can't silently break us.
A2C_REPO = "3podi/audio2chart"
A2C_COMMIT = "b6abaafecd3d39a11793ca64538431263dcd99ad"

MIN_PYTHON = (3, 10)


def emit(obj):
    """Write one protocol message (JSON line) to stdout."""
    sys.stdout.write(json.dumps(obj) + "\n")
    sys.stdout.flush()


def setup_status(detail):
    emit({"type": "status", "stage": "setup", "detail": detail})


def venv_python():
    if sys.platform == "win32":
        return VENV_DIR / "Scripts" / "python.exe"
    return VENV_DIR / "bin" / "python"


def in_venv():
    return Path(sys.prefix).resolve() == VENV_DIR.resolve()


def _ensure_audio2chart():
    if (A2C_DIR / "inference" / "engine.py").is_file():
        return
    setup_status("Downloading audio2chart")
    url = f"https://github.com/{A2C_REPO}/archive/{A2C_COMMIT}.zip"
    # Extract into a temp dir next to the target, then rename, so an interrupted
    # download never leaves a half-populated audio2chart folder behind.
    with tempfile.TemporaryDirectory(dir=ROOT, prefix=".a2c-") as tmp:
        tmp = Path(tmp)
        zip_path = tmp / "a2c.zip"
        with urllib.request.urlopen(url, timeout=60) as resp, open(zip_path, "wb") as f:
            shutil.copyfileobj(resp, f)
        with zipfile.ZipFile(zip_path) as zf:
            zf.extractall(tmp / "x")
        (extracted,) = list((tmp / "x").iterdir())  # audio2chart-<sha>/
        if A2C_DIR.exists():
            shutil.rmtree(A2C_DIR)  # stale/partial copy
        extracted.rename(A2C_DIR)


def _ensure_venv():
    if venv_python().is_file():
        return
    setup_status("Creating Python virtual environment")
    if VENV_DIR.exists():
        shutil.rmtree(VENV_DIR)  # broken venv
    venv.create(VENV_DIR, with_pip=True)


def _ensure_packages():
    want = hashlib.sha256(REQUIREMENTS.read_bytes()).hexdigest()
    if STAMP.is_file() and STAMP.read_text().strip() == want:
        return
    setup_status("Installing Python packages (first run can take several minutes)")
    # pip's chatter goes to stderr so stdout stays pure protocol.
    subprocess.run(
        [str(venv_python()), "-m", "pip", "install", "--disable-pip-version-check",
         "-r", str(REQUIREMENTS)],
        stdout=sys.stderr, check=True,
    )
    STAMP.write_text(want)


def ensure():
    if sys.version_info < MIN_PYTHON:
        raise RuntimeError(
            f"Python {MIN_PYTHON[0]}.{MIN_PYTHON[1]}+ required, found {sys.version.split()[0]}"
        )
    _ensure_audio2chart()
    _ensure_venv()
    _ensure_packages()
