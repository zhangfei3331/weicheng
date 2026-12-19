#!/usr/bin/env python3
"""Compare SocketCAN/candump logs captured during different AGV actions.

The tool is deliberately read-only: it never opens a CAN interface and never
transmits a frame.  It accepts both `candump -L` and classic candump text.
"""

import argparse
import collections
import math
import re
from pathlib import Path


LOG_RE = re.compile(
    r"^\s*(?:\((?P<time>[0-9.]+)\)\s+)?(?P<bus>\S+)\s+"
    r"(?P<id>[0-9A-Fa-f]{3,8})(?P<ext>##|#)(?P<data>[0-9A-Fa-f]*)\s*$"
)
CLASSIC_RE = re.compile(
    r"^\s*(?P<bus>\S+)\s+(?P<id>[0-9A-Fa-f]{3,8})\s+"
    r"\[(?P<dlc>\d+)\]\s*(?P<data>(?:[0-9A-Fa-f]{2}\s*)*)$"
)


def parse_line(line):
    match = LOG_RE.match(line)
    if match:
        # CAN FD uses ## plus a flags nibble.  Remove that nibble here.
        encoded = match.group("data")
        if match.group("ext") == "##" and encoded:
            encoded = encoded[1:]
        if len(encoded) % 2:
            return None
        return int(match.group("id"), 16), bytes.fromhex(encoded)
    match = CLASSIC_RE.match(line)
    if match:
        encoded = "".join(match.group("data").split())
        return int(match.group("id"), 16), bytes.fromhex(encoded)
    return None


def read_log(path):
    frames = collections.defaultdict(list)
    ignored = 0
    with path.open("r", encoding="utf-8", errors="replace") as stream:
        for line in stream:
            parsed = parse_line(line)
            if parsed is None:
                if line.strip():
                    ignored += 1
                continue
            can_id, data = parsed
            frames[can_id].append(data)
    return frames, ignored


def entropy(values):
    if not values:
        return 0.0
    counts = collections.Counter(values)
    total = len(values)
    return -sum((n / total) * math.log2(n / total) for n in counts.values())


def byte_profile(frames, can_id, index):
    values = [data[index] for data in frames.get(can_id, ()) if len(data) > index]
    if not values:
        return "-"
    return f"{min(values):02X}..{max(values):02X}/{len(set(values))}v/H{entropy(values):.2f}"


def main():
    parser = argparse.ArgumentParser(
        description="Compare CAN IDs and byte activity between named candump logs"
    )
    parser.add_argument(
        "logs", nargs="+", metavar="NAME=FILE",
        help="capture name and path, e.g. idle=idle.log forward=forward.log",
    )
    args = parser.parse_args()

    captures = []
    for item in args.logs:
        if "=" not in item:
            parser.error(f"expected NAME=FILE, got {item!r}")
        name, filename = item.split("=", 1)
        path = Path(filename)
        frames, ignored = read_log(path)
        captures.append((name, path, frames))
        print(
            f"# {name}: {path} frames={sum(map(len, frames.values()))} "
            f"ids={len(frames)} ignored_lines={ignored}"
        )

    all_ids = sorted(set().union(*(set(frames) for _, _, frames in captures)))
    print("\n# Per-ID frame counts and payload diversity")
    header = ["CAN_ID"]
    for name, _, _ in captures:
        header.extend((f"{name}:count", f"{name}:payloads"))
    print("\t".join(header))
    for can_id in all_ids:
        row = [f"0x{can_id:X}"]
        for _, _, frames in captures:
            values = frames.get(can_id, ())
            row.extend((str(len(values)), str(len(set(values)))))
        print("\t".join(row))

    print("\n# Byte profiles: MIN..MAX/distinct-values/entropy-bits")
    for can_id in all_ids:
        max_len = max(
            (len(data) for _, _, frames in captures for data in frames.get(can_id, ())),
            default=0,
        )
        print(f"\n[0x{can_id:X}]")
        print("byte\t" + "\t".join(name for name, _, _ in captures))
        for index in range(max_len):
            profiles = [byte_profile(frames, can_id, index) for _, _, frames in captures]
            if len(set(profiles)) > 1 or any("/1v/" not in value for value in profiles):
                print(f"{index}\t" + "\t".join(profiles))


if __name__ == "__main__":
    main()
