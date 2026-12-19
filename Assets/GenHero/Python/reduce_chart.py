"""
Difficulty reduction for GenHero charts.

This script creates an easier version of an Expert chart, it can be called directly with:

    python reduce_chart.py notes.chart --difficulty medium

The Expert chart is saved as notes_expert.chart before notes.chart is replaced.

Each difficulty has the following rules:
    - min_gap: minimum seconds between notes
    - max_chord: maximum notes in a chord
    - lane_map: which lanes are moved to another lane (7 is an open note)
"""

import argparse
import shutil
from pathlib import Path

# Rules for difficulties hand tuned by play testing
RULES = {
    "hard": {"min_gap": 0.15, "max_chord": 2, "lane_map": {7: 0}},
    "medium": {"min_gap": 0.25, "max_chord": 2, "lane_map": {4: 3, 7: 0}},
    "easy": {"min_gap": 0.40, "max_chord": 1, "lane_map": {3: 2, 4: 2, 7: 0}},
}
FRET_LANES = {0, 1, 2, 3, 4, 7}


def read_chart(text):
    """Return the resolution, BPM and Expert chords of a chart."""
    section = ""
    resolution = 0
    bpm = 0
    chords = {}

    for line in text.split("\n"):
        line = line.strip()
        if line.startswith("["):
            section = line
            continue
        if "=" not in line:
            continue

        key, value = line.split("=", 1)
        key = key.strip()
        parts = value.split()

        if section == "[Song]" and key == "Resolution":
            resolution = int(parts[0])
        elif section == "[SyncTrack]" and parts[0] == "B":
            if bpm != 0:
                raise ValueError("Only charts with a single BPM are supported")
            bpm = int(parts[1]) / 1000.0
        elif section == "[ExpertSingle]" and parts[0] == "N":
            # Group notes at the same tick into chords
            tick = int(key)
            lane = int(parts[1])
            if lane in FRET_LANES:
                if tick not in chords:
                    chords[tick] = {}
                chords[tick][lane] = int(parts[2])

    if resolution == 0 or bpm == 0:
        raise ValueError("Chart is missing its resolution or BPM")
    return resolution, bpm, chords


def reduce_notes(chords, resolution, bpm, rules):
    """Return the chart lines for the notes to keep."""
    # Seconds per tick = (60 ÷ BPM) seconds per beat ÷ resolution ticks per beat
    sec_per_tick = 60.0 / bpm / resolution
    lines = []
    last_time = None

    for tick in sorted(chords):
        # Skip notes that are too close to the last one
        time = tick * sec_per_tick
        if last_time is not None and time - last_time < rules["min_gap"]:
            continue
        last_time = time

        # Move notes to the lanes used by this difficulty
        lanes = {}
        for lane, sustain in chords[tick].items():
            if lane in rules["lane_map"]:
                lane = rules["lane_map"][lane]
            if lane not in lanes or sustain > lanes[lane]:
                lanes[lane] = sustain

        keep = sorted(lanes)
        if len(keep) > rules["max_chord"]:
            # Keep the lowest note, and the highest if two are allowed
            if rules["max_chord"] == 1:
                keep = [keep[0]]
            else:
                keep = [keep[0], keep[-1]]

        for lane in keep:
            lines.append(f"  {tick} = N {lane} {lanes[lane]}")

    return lines


def reduce_text(text, difficulty):
    """Return chart text with [ExpertSingle] thinned to the given difficulty."""
    resolution, bpm, chords = read_chart(text)
    new_notes = reduce_notes(chords, resolution, bpm, RULES[difficulty])

    # Copy the chart, replacing the notes in [ExpertSingle]
    section = ""
    lines = []
    for line in text.split("\n"):
        if line.strip().startswith("["):
            section = line.strip()
        if section == "[ExpertSingle]" and "=" in line:
            continue
        lines.append(line)
        if section == "[ExpertSingle]" and line.strip() == "{":
            lines.extend(new_notes)
    return "\n".join(lines)


def main():
    """
    Command line entry point for reducing an existing chart.
    """
    p = argparse.ArgumentParser(description="Reduce the difficulty of an Expert chart.")
    p.add_argument("chart", help="Path to notes.chart")
    p.add_argument("--difficulty", choices=RULES, default="medium")
    args = p.parse_args()

    chart = Path(args.chart)
    backup = chart.with_name("notes_expert.chart")
    if not backup.exists():  # never overwrite the original Expert chart
        shutil.copyfile(chart, backup)
    text = backup.read_text(encoding="utf-8")  # always reduce from Expert

    chart.write_text(reduce_text(text, args.difficulty), encoding="utf-8")
    print(f"{args.difficulty}: written to {chart}; Expert saved at {backup}")


if __name__ == "__main__":
    main()
