"""
GenHero chart generating framework:

This script serves as the direct interface for calling chart generation methods and processing audio.

This script can be called directly with:

    python genhero_chart.py --input song.mp3
    python genhero_chart.py --input song.mp3 --output-dir out/

This script also handles setting up a fresh python environment when ran for the first time or with:

    python genhero_chart.py --setup-only

This will:
    - download audio2chart codebase
    - create python venv
    - install required packages
"""

import argparse
import subprocess
import sys
from pathlib import Path

import bootstrap
import reduce_chart

DEFAULT_MODEL = "3podi/charter-v1.0-40-M-best-acc-nonpad"

# Default home for generated charts: GenHero/GeneratedCharts/<song>/
CHARTS_DIR = bootstrap.ROOT.parent / "GeneratedCharts"

# --stem choice -> demucs sources to leave out of the mix.
STEM_DROPS = {
    "full": set(),
    "no_vocals": {"vocals"},
    "no_drums": {"drums"},
    "no_vocals_no_drums": {"vocals", "drums"},
}


def separate(audio_path, stem, device, out_wav):
    """Write audio_path minus the dropped demucs sources to out_wav (mono)."""
    import librosa
    import soundfile as sf
    import torch
    from demucs.apply import apply_model
    from demucs.pretrained import get_model

    model = get_model("htdemucs_ft").eval()
    wav, sr = librosa.load(audio_path, sr=model.samplerate, mono=False)
    if wav.ndim == 1:
        wav = [wav, wav]
    x = torch.tensor(wav)
    ref = x.mean(0)
    x = (x - ref.mean()) / ref.std()
    with torch.no_grad():
        sources = apply_model(model, x[None], device=device)[0]
    sources = sources * ref.std() + ref.mean()

    # Add together the stems we want to keep
    mix = 0
    for i in range(len(model.sources)):
        if model.sources[i] not in STEM_DROPS[stem]:
            mix = mix + sources[i]
    sf.write(out_wav, mix.mean(0).cpu().numpy(), sr)


def parse_args(argv):
    p = argparse.ArgumentParser(
        description="Generate a .chart file from audio using audio2chart."
    )
    p.add_argument(
        "--input", help="Path to the audio file (>= 30 s; wav/mp3/ogg/flac...)."
    )
    p.add_argument(
        "--output-dir",
        help="Folder to write notes.chart into. "
        "Default: <repo>/GeneratedCharts/<song name>/",
    )
    p.add_argument(
        "--setup-only",
        action="store_true",
        help="Only prepare the environment, then exit.",
    )
    p.add_argument("--model", default=DEFAULT_MODEL, help="HuggingFace model id.")
    p.add_argument("--temperature", type=float, default=0.5)
    p.add_argument(
        "--stem",
        choices=list(STEM_DROPS),
        default="full",
        help="Remove vocals and/or drums with demucs before charting.",
    )
    p.add_argument(
        "--difficulty",
        choices=["expert", "hard", "medium", "easy"],
        default="expert",
        help="Reduce the generated Expert chart to this difficulty.",
    )
    p.add_argument("--top-k", type=int, default=32)
    p.add_argument("--device", choices=["auto", "cpu", "cuda"], default="auto")
    p.add_argument("--name", help="Song title (default: input file name).")
    p.add_argument("--artist")
    p.add_argument("--bpm", type=int, default=200)
    p.add_argument("--resolution", type=int, default=480)
    args = p.parse_args(argv)
    if not args.setup_only and not args.input:
        p.error("--input is required (unless --setup-only)")
    return args


def get_output_dir(args, song_name):
    """Return the folder to write the chart into."""
    if args.output_dir:
        return Path(args.output_dir).expanduser().resolve()
    # Replace characters that are not safe in folder names
    name = ""
    for c in song_name:
        if c.isalnum() or c in " -_.()":
            name += c
        else:
            name += "_"
    name = name.strip(" .")
    if name == "":
        name = "song"
    if args.stem != "full":
        name += f" ({args.stem})"
    if args.difficulty != "expert":
        name += f" ({args.difficulty})"
    return CHARTS_DIR / name


def trim_last_chunk(seqs, grid_ms, duration):
    """Remove the part of the last chunk that overlaps the chunk before it."""
    remainder = int((duration - 30 * (len(seqs) - 1)) * 1000 / grid_ms)
    if 0 < remainder < len(seqs[-1]):
        seqs[-1] = seqs[-1][-remainder:]


def generate_tokens(args, audio_path, out_dir):
    """Run the model on the song and return its note tokens and grid size (ms)."""
    import librosa
    import torch
    from inference.engine import Charter

    device = args.device
    if device == "auto":
        device = "cuda" if torch.cuda.is_available() else "cpu"

    model_input = audio_path
    if args.stem != "full":
        model_input = out_dir / "stem.wav"
        separate(str(audio_path), args.stem, device, model_input)

    model = Charter.from_pretrained(args.model)
    seqs = model.generate(
        str(model_input), temperature=args.temperature, top_k=args.top_k, device=device
    )
    if model_input != audio_path:
        model_input.unlink()

    grid_ms = model.config.grid_ms
    trim_last_chunk(seqs, grid_ms, librosa.get_duration(path=str(audio_path)))
    return torch.cat(seqs).flatten().cpu().tolist(), grid_ms


def build_chart(args, audio_path, song_name, tokens, grid_ms):
    """Convert note tokens to the text of a .chart file."""
    from chart.chart_writer import fill_expert_single
    from chart.time_conversion import convert_notes_to_ticks
    from chart.tokenizer import SimpleTokenizerGuitar

    # Convert tokens to chart notes
    times = [i * grid_ms / 1000 for i in range(len(tokens))]
    ticked = convert_notes_to_ticks(
        tokens, times, fixed_bpm=args.bpm, resolution=args.resolution
    )
    notes = SimpleTokenizerGuitar().decode(ticked)

    model_tag = args.model.split("/")[-1]
    metadata = {
        "name": song_name,
        "artist": args.artist or "audio2chart",
        "album": "audio2chart",
        "genre": "audio2chart",
        "charter": f"audio2chart/{model_tag}-{args.temperature}-{args.top_k}",
        "bpm": args.bpm,
        "resolution": args.resolution,
    }
    chart_text = fill_expert_single(notes, metadata=metadata)

    # Point the chart at the original song
    chart_text = chart_text.replace(
        'MusicStream = "song.ogg"', f'MusicStream = "{audio_path.as_posix()}"'
    )
    if args.difficulty != "expert":
        chart_text = reduce_chart.reduce_text(chart_text, args.difficulty)
    return chart_text


def run_inference(args):
    """Generate a chart for the input song and save it as notes.chart."""
    audio_path = Path(args.input).expanduser().resolve()
    if not audio_path.is_file():
        raise FileNotFoundError(f"Input audio not found: {audio_path}")
    song_name = args.name or audio_path.stem
    out_dir = get_output_dir(args, song_name)
    out_dir.mkdir(parents=True, exist_ok=True)

    sys.path.insert(0, str(bootstrap.A2C_DIR))
    tokens, grid_ms = generate_tokens(args, audio_path, out_dir)
    chart_text = build_chart(args, audio_path, song_name, tokens, grid_ms)
    (out_dir / "notes.chart").write_text(chart_text, encoding="utf-8")


def main(argv):
    args = parse_args(argv)

    # Set up the environment, then rerun this script inside the venv.
    if not bootstrap.in_venv():
        bootstrap.ensure()
        if args.setup_only:
            return 0
        cmd = [str(bootstrap.venv_python()), str(Path(__file__).resolve()), *argv]
        return subprocess.run(cmd).returncode

    if not args.setup_only:
        run_inference(args)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
