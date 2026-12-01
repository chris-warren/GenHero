"""
Environment setup for GenHero chart generator interface.

This script runs automatically before generating a chart, can be forced with:

    python genhero_chart.py --setup-only

ensure() makes sure that:
  1. the audio2chart source exists at python/audio2chart (pinned commit),
  2. a virtualenv exists at python/.venv,
  3. requirements.txt is installed into it (re-installed when the file changes).
"""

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

# Pinned commit to ensure compatability
A2C_REPO = "3podi/audio2chart"
A2C_COMMIT = "b6abaafecd3d39a11793ca64538431263dcd99ad"

MIN_PYTHON = (3, 10)


def venv_python():
    if sys.platform == "win32":
        return VENV_DIR / "Scripts" / "python.exe"
    return VENV_DIR / "bin" / "python"


def in_venv():
    return Path(sys.prefix).resolve() == VENV_DIR.resolve()


def _ensure_audio2chart():
    if (A2C_DIR / "inference" / "engine.py").is_file():
        return
    print("Downloading audio2chart", flush=True)
    url = f"https://github.com/{A2C_REPO}/archive/{A2C_COMMIT}.zip"
    # Extract into a temp dir to guard against using half populated download
    with tempfile.TemporaryDirectory(dir=ROOT, prefix=".a2c-") as tmp:
        tmp = Path(tmp)
        zip_path = tmp / "a2c.zip"
        with urllib.request.urlopen(url, timeout=60) as resp, open(zip_path, "wb") as f:
            shutil.copyfileobj(resp, f)
        with zipfile.ZipFile(zip_path) as zf:
            zf.extractall(tmp / "x")
        extracted = list((tmp / "x").iterdir())[0]  # audio2chart-<sha>/
        if A2C_DIR.exists():
            shutil.rmtree(A2C_DIR)  # stale/partial copy
        extracted.rename(A2C_DIR)


def _ensure_venv():
    if venv_python().is_file():
        return
    print("Creating Python virtual environment", flush=True)
    if VENV_DIR.exists():
        shutil.rmtree(VENV_DIR)  # broken venv
    venv.create(VENV_DIR, with_pip=True)


def _ensure_packages():
    # Skip if these requirements are already installed
    requirements = REQUIREMENTS.read_text()
    if STAMP.is_file() and STAMP.read_text() == requirements:
        return
    print("Installing Python packages (first run can take several minutes)", flush=True)
    subprocess.run(
        [str(venv_python()), "-m", "pip", "install", "--disable-pip-version-check",
         "-r", str(REQUIREMENTS)],
        check=True,
    )
    STAMP.write_text(requirements)


def ensure():
    if sys.version_info < MIN_PYTHON:
        raise RuntimeError(
            f"Python {MIN_PYTHON[0]}.{MIN_PYTHON[1]}+ required, found {sys.version.split()[0]}"
        )
    _ensure_audio2chart()
    _ensure_venv()
    _ensure_packages()
