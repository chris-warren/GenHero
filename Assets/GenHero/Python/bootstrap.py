"""
Environment setup for GenHero chart generator interface.

This script runs automatically before generating a chart, can be forced with:

    python genhero_chart.py --setup-only

ensure() makes sure that:
  1. the audio2chart source exists at WORK_DIR/audio2chart (pinned commit),
  2. a virtualenv exists at WORK_DIR/.venv,
  3. requirements.txt is installed into it (re-installed when the file changes).

WORK_DIR is <Unity project>/Library/GenHero so the large files stay out of Assets.
When the scripts are not inside a Unity project, WORK_DIR is the scripts folder.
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


def find_project_root():
    """
    Finds the Unity project folder by looking for the Assets folder above this script.

    Returns None when the scripts are not inside a Unity project.
    """
    for folder in ROOT.parents:
        if folder.name == "Assets":
            return folder.parent
    return None


PROJECT_ROOT = find_project_root()

# Large files are kept out of Assets so Unity does not try to import them
if PROJECT_ROOT is not None:
    WORK_DIR = PROJECT_ROOT / "Library" / "GenHero"
else:
    WORK_DIR = ROOT

A2C_DIR = WORK_DIR / "audio2chart"
VENV_DIR = WORK_DIR / ".venv"
REQUIREMENTS = ROOT / "requirements.txt"
STAMP = VENV_DIR / "genhero_installed.txt"

# Pinned commit to ensure compatability
A2C_REPO = "3podi/audio2chart"
A2C_COMMIT = "b6abaafecd3d39a11793ca64538431263dcd99ad"

MIN_PYTHON = (3, 10)


def venv_python():
    """
    Path to the venv's Python. It's Scripts/python.exe on Windows and bin/python otherwise.

    Returns a Path.
    """
    if sys.platform == "win32":
        return VENV_DIR / "Scripts" / "python.exe"
    return VENV_DIR / "bin" / "python"


def in_venv():
    """
    True if this script is already running inside the GenHero venv.
    """
    return Path(sys.prefix).resolve() == VENV_DIR.resolve()


def _ensure_audio2chart():
    """
    Download audio2chart at the pinned commit as a zip and extracts it.
    """
    if (A2C_DIR / "inference" / "engine.py").is_file():
        return
    print("Downloading audio2chart", flush=True)
    url = f"https://github.com/{A2C_REPO}/archive/{A2C_COMMIT}.zip"
    # Extract into a temp dir to guard against using half populated download
    with tempfile.TemporaryDirectory(dir=WORK_DIR, prefix=".a2c-") as tmp:
        tmp = Path(tmp)
        zip_path = tmp / "a2c.zip"
        with urllib.request.urlopen(url, timeout=60) as resp, open(zip_path, "wb") as f:
            shutil.copyfileobj(resp, f)
        with zipfile.ZipFile(zip_path) as zf:
            zf.extractall(tmp / "x")
        extracted = list((tmp / "x").iterdir())[0]
        if A2C_DIR.exists():
            shutil.rmtree(A2C_DIR)
        extracted.rename(A2C_DIR)


def _ensure_venv():
    """
    Creates the venv in WORK_DIR with pip. It does nothing if the venv Python already exists.
    """
    if venv_python().is_file():
        return
    print("Creating Python virtual environment", flush=True)
    if VENV_DIR.exists():
        shutil.rmtree(VENV_DIR)
    venv.create(VENV_DIR, with_pip=True)


def _ensure_packages():
    """
    Installs requirements.txt into the venv
    """
    # Skip if these requirements are already installed
    requirements = REQUIREMENTS.read_text()
    if STAMP.is_file() and STAMP.read_text() == requirements:
        return
    print("Installing Python packages (first run can take several minutes)", flush=True)
    subprocess.run(
        [
            str(venv_python()),
            "-m",
            "pip",
            "install",
            "--disable-pip-version-check",
            "-r",
            str(REQUIREMENTS),
        ],
        check=True,
    )
    STAMP.write_text(requirements)


def ensure():
    """
    Runs all setup steps in order after checking the python version.
    """
    if sys.version_info < MIN_PYTHON:
        raise RuntimeError(
            f"Python {MIN_PYTHON[0]}.{MIN_PYTHON[1]}+ required, found {sys.version.split()[0]}"
        )
    WORK_DIR.mkdir(parents=True, exist_ok=True)
    _ensure_audio2chart()
    _ensure_venv()
    _ensure_packages()
