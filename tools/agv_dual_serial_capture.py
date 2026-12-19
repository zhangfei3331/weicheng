#!/usr/bin/env python3
"""Passively capture both directions of the AGV RS-232 link on Linux.

Use two receive-only RS-232 channels.  This program opens both devices read
only and has no code path that writes to either serial device.
"""

import argparse
import json
import os
from pathlib import Path
import select
import termios
import time


def open_receiver(path):
    fd = os.open(path, os.O_RDONLY | os.O_NOCTTY | os.O_NONBLOCK)
    attrs = termios.tcgetattr(fd)
    attrs[0] = 0
    attrs[1] = 0
    attrs[2] = termios.CLOCAL | termios.CREAD | termios.CS8
    attrs[3] = 0
    attrs[4] = termios.B115200
    attrs[5] = termios.B115200
    attrs[6][termios.VMIN] = 0
    attrs[6][termios.VTIME] = 0
    termios.tcsetattr(fd, termios.TCSANOW, attrs)
    termios.tcflush(fd, termios.TCIFLUSH)
    return fd


def main():
    parser = argparse.ArgumentParser(
        description="Receive-only, two-channel capture of the AGV COM1 link"
    )
    parser.add_argument("--pc-tx", required=True,
                        help="receiver connected to the PC TX line")
    parser.add_argument("--board-tx", required=True,
                        help="receiver connected to the mainboard TX line")
    parser.add_argument("--output-dir", required=True)
    parser.add_argument("--seconds", type=float, default=30.0)
    args = parser.parse_args()
    if args.seconds <= 0:
        parser.error("--seconds must be positive")

    output = Path(args.output_dir)
    output.mkdir(parents=True, exist_ok=False)
    endpoints = {
        open_receiver(args.pc_tx): "pc_to_board",
        open_receiver(args.board_tx): "board_to_pc",
    }
    raw_files = {
        name: (output / f"{name}.bin").open("wb")
        for name in endpoints.values()
    }
    events = (output / "capture.jsonl").open("w", encoding="utf-8")
    started_wall = time.time()
    started_mono = time.monotonic()
    deadline = started_mono + args.seconds
    counts = {name: 0 for name in endpoints.values()}
    try:
        while time.monotonic() < deadline:
            ready, _, _ = select.select(
                list(endpoints), [], [], min(0.1, deadline - time.monotonic())
            )
            for fd in ready:
                data = os.read(fd, 4096)
                if not data:
                    continue
                name = endpoints[fd]
                raw_files[name].write(data)
                counts[name] += len(data)
                event = {
                    "unix_time": time.time(),
                    "elapsed": time.monotonic() - started_mono,
                    "direction": name,
                    "hex": data.hex().upper(),
                }
                events.write(json.dumps(event, separators=(",", ":")) + "\n")
    except KeyboardInterrupt:
        pass
    finally:
        for stream in raw_files.values():
            stream.close()
        events.close()
        for fd in endpoints:
            os.close(fd)

    summary = {
        "started_unix_time": started_wall,
        "duration": time.monotonic() - started_mono,
        "settings": "115200 8N1 receive-only",
        "pc_tx_device": args.pc_tx,
        "board_tx_device": args.board_tx,
        "byte_counts": counts,
    }
    (output / "summary.json").write_text(
        json.dumps(summary, indent=2) + "\n", encoding="utf-8"
    )
    print(json.dumps(summary, indent=2))


if __name__ == "__main__":
    main()
