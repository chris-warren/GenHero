"""GenHero chart generator: audio file -> Clone Hero .chart via audio2chart.

Unity (or anyone) runs this with any system Python >= 3.10:

    python genhero_chart.py --input song.mp3 --output-dir out/
    python genhero_chart.py --setup-only

On first run it downloads audio2chart, creates python/.venv and installs packages
(see bootstrap.py), then re-runs itself inside the venv.

Protocol: stdout carries ONLY JSON Lines, one message per line:
    {"type": "status",   "stage": "setup" | "loading_model" | "generating" | "writing", ...}
    {"type": "progress", "stage": "generating", "current": N, "total": M, "fraction": f}
    {"type": "done",     "chart_path": "...", "audio_path": "..."}          exit code 0
    {"type": "error",    "message": "..."}                                 exit code 1
Everything else (library logs, pip output, warnings) goes to stderr.
"""

import argparse
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path

import bootstrap

DEFAULT_MODEL = "3podi/charter-v1.0-40-M-best-acc-nonpad"

# Protocol output stream. Replaced in run_inference() with a private dup of the
# real stdout so stray prints from libraries can't corrupt the protocol.
_proto = sys.stdout


def emit(obj):
    _proto.write(json.dumps(obj) + "\n")
    _proto.flush()


def parse_args(argv):
    p = argparse.ArgumentParser(description="Generate a .chart file from audio using audio2chart.")
    p.add_argument("--input", help="Path to the audio file (>= 30 s; wav/mp3/ogg/flac...).")
    p.add_argument("--output-dir", help="Folder to write notes.chart (and a copy of the audio) into.")
    p.add_argument("--setup-only", action="store_true", help="Only prepare the environment, then exit.")
    p.add_argument("--model", default=DEFAULT_MODEL, help="HuggingFace model id.")
    p.add_argument("--temperature", type=float, default=0.5)
    p.add_argument("--top-k", type=int, default=32)
    p.add_argument("--device", choices=["auto", "cpu", "cuda"], default="auto")
    p.add_argument("--name", help="Song title (default: input file name).")
    p.add_argument("--artist")
    p.add_argument("--bpm", type=int, default=200)
    p.add_argument("--resolution", type=int, default=480)
    args = p.parse_args(argv)
    if not args.setup_only and not (args.input and args.output_dir):
        p.error("--input and --output-dir are required (unless --setup-only)")
    return args


def make_progress_tqdm():
    """Drop-in replacement for tqdm(iterable, ...) that emits JSON progress."""

    def progress_tqdm(iterable, *args, **kwargs):
        items = list(iterable)
        total = len(items)
        last_pct = -1
        for i, item in enumerate(items):
            yield item
            pct = (i + 1) * 100 // total
            if pct != last_pct:  # throttle to ~1% steps
                last_pct = pct
                emit({"type": "progress", "stage": "generating",
                      "current": i + 1, "total": total, "fraction": round((i + 1) / total, 4)})

    return progress_tqdm


def run_inference(args):
    global _proto
    # Keep a private handle on the real stdout for protocol messages, then point
    # fd 1 (and sys.stdout) at stderr so nothing else can write to the protocol.
    _proto = os.fdopen(os.dup(1), "w", encoding="utf-8")
    sys.stdout.flush()
    os.dup2(2, 1)
    sys.stdout = sys.stderr

    audio_path = Path(args.input).expanduser().resolve()
    out_dir = Path(args.output_dir).expanduser().resolve()
    if not audio_path.is_file():
        raise FileNotFoundError(f"Input audio not found: {audio_path}")
    out_dir.mkdir(parents=True, exist_ok=True)

    sys.path.insert(0, str(bootstrap.A2C_DIR))
    import torch
    import inference.engine as engine
    from inference.engine import Charter
    from chart.time_conversion import convert_notes_to_ticks
    from chart.tokenizer import SimpleTokenizerGuitar
    from chart.chart_writer import fill_expert_single

    engine.tqdm = make_progress_tqdm()

    device = args.device
    if device == "auto":
        device = "cuda" if torch.cuda.is_available() else "cpu"

    emit({"type": "status", "stage": "loading_model", "model": args.model, "device": device})
    model = Charter.from_pretrained(args.model)

    emit({"type": "status", "stage": "generating"})
    seqs = model.generate(str(audio_path), temperature=args.temperature,
                          top_k=args.top_k, device=device)

    # Post-processing, mirroring audio2chart's generate.py.
    emit({"type": "status", "stage": "writing"})
    tokens = torch.cat(seqs).flatten().cpu().tolist()
    grid_ms = model.config.grid_ms
    times = [i * grid_ms / 1000 for i in range(len(tokens))]
    ticked = convert_notes_to_ticks(tokens, times, fixed_bpm=args.bpm, resolution=args.resolution)
    notes = SimpleTokenizerGuitar().decode(ticked)

    model_tag = args.model.split("/")[-1]
    metadata = {
        "name": args.name or audio_path.stem,
        "artist": args.artist or "audio2chart",
        "album": "audio2chart",
        "genre": "audio2chart",
        "charter": f"audio2chart/{model_tag}-{args.temperature}-{args.top_k}",
        "bpm": args.bpm,
        "resolution": args.resolution,
    }
    chart_path = out_dir / "notes.chart"
    chart_path.write_text(fill_expert_single(notes, metadata=metadata), encoding="utf-8")

    song_copy = out_dir / ("song" + audio_path.suffix.lower())
    if song_copy != audio_path:
        shutil.copyfile(audio_path, song_copy)

    emit({"type": "done", "chart_path": str(chart_path), "audio_path": str(song_copy)})


def main(argv):
    args = parse_args(argv)
    try:
        if not bootstrap.in_venv():
            # Outer process (system Python): make sure the environment exists,
            # then re-run this script inside the venv with the same arguments.
            bootstrap.ensure()
            if args.setup_only:
                emit({"type": "done", "setup": True})
                return 0
            cmd = [str(bootstrap.venv_python()), str(Path(__file__).resolve()), *argv]
            return subprocess.run(cmd).returncode

        if args.setup_only:
            emit({"type": "done", "setup": True})
            return 0
        run_inference(args)
        return 0
    except Exception as e:  # report every failure through the protocol
        import traceback
        traceback.print_exc(file=sys.stderr)
        emit({"type": "error", "message": f"{type(e).__name__}: {e}"})
        return 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
