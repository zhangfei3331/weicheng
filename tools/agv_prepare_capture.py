#!/usr/bin/env python3
"""Validate a passive dual capture and select a captured idle baseline."""

import argparse
import collections
import json
import struct
from pathlib import Path

from agv_serial_protocol import decode_command, scan_stream


def command_signature(frame_hex):
    frame = bytes.fromhex(frame_hex)
    # Ignore DataIndex and CRC.  All actual controls, reserved and output bits
    # remain in the signature.
    return frame[:17]


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("capture_dir", type=Path)
    parser.add_argument("--output", type=Path, default=Path("baseline.hex"))
    args = parser.parse_args()

    tx_path = args.capture_dir / "pc_to_board.bin"
    rx_path = args.capture_dir / "board_to_pc.bin"
    commands = scan_stream(tx_path.read_bytes(), "command")
    feedback = scan_stream(rx_path.read_bytes(), "feedback")
    if not commands:
        raise SystemExit(f"no valid 24-byte command frames in {tx_path}")
    if not feedback:
        raise SystemExit(f"no valid 70-byte feedback frames in {rx_path}")

    groups = collections.Counter(command_signature(item["hex"]) for item in commands)
    signature, count = groups.most_common(1)[0]
    selected = next(item for item in commands if command_signature(item["hex"]) == signature)
    frame = bytes.fromhex(selected["hex"])
    decoded = decode_command(frame)
    move = decoded["move"]["raw"]
    lift = decoded["lift"]["raw"]
    if abs(move) > 50 or abs(lift) > 50:
        raise SystemExit(
            f"dominant command is not idle: move={move}, lift={lift}; "
            "capture again without touching controls"
        )

    output = args.output
    if not output.is_absolute():
        output = args.capture_dir / output
    output.write_text(frame.hex(" ").upper() + "\n", encoding="ascii")
    summary = {
        "valid_command_frames": len(commands),
        "valid_feedback_frames": len(feedback),
        "command_patterns": len(groups),
        "dominant_pattern_frames": count,
        "baseline_file": str(output),
        "baseline": {
            "move_raw": move,
            "steering_raw": decoded["steering"]["raw"],
            "lift_raw": lift,
            "outputs_hex": frame[11:17].hex().upper(),
            "data_index": struct.unpack_from(">i", frame, 17)[0],
        },
    }
    print(json.dumps(summary, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
