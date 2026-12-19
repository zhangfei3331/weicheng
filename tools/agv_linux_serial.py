#!/usr/bin/env python3
"""Read the recovered AGV mainboard protocol from a Linux serial port.

Monitor mode is read-only. Replay mode requires an explicitly supplied,
CRC-valid command captured from the original Windows installation.
"""

import argparse
import json
import os
import select
import struct
import sys
import termios
import time

from agv_serial_protocol import (
    command_from_baseline,
    decode_feedback,
    parse_hex,
    steering_radian_to_raw,
    validate,
    velocity_to_raw,
)


def configure_serial(path):
    fd = os.open(path, os.O_RDWR | os.O_NOCTTY | os.O_NONBLOCK)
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


def extract_feedback(buffer):
    frames = []
    while len(buffer) >= 70:
        start = buffer.find(b"\xAA")
        if start < 0:
            buffer.clear()
            break
        if start:
            del buffer[:start]
        if len(buffer) < 70:
            break
        candidate = bytes(buffer[:70])
        if not validate(candidate, 70):
            frames.append(candidate)
            del buffer[:70]
        else:
            del buffer[0]
    return frames


def show_feedback(frame, raw):
    if raw:
        print(frame.hex(" ").upper(), flush=True)
        return
    data = decode_feedback(frame)
    active = [name for name, value in data["inputs"].items() if value]
    result = {
        "time": time.time(),
        "steering_raw": data["steering"]["raw"],
        "steering_rad": data["steering"]["radian"],
        "holzer_raw": data["holzer"]["raw"],
        "error_code": data["error_code"],
        "voltage_v": data["voltage"]["volt"],
        "current_a": data["current"]["ampere"],
        "battery_raw": data["battery"]["raw"],
        "returned_data_index": data["returned_data_index"],
        "feedback_index": data["data_index"],
        "active_inputs": active,
    }
    print(json.dumps(result, ensure_ascii=False), flush=True)


def send_for(fd, baseline, index, seconds, receive, raw=False,
             move=None, steering=None, require_feedback=False):
    """Send at 100 Hz while parsing feedback; return next index and last data."""
    started = time.monotonic()
    next_tx = started
    valid_feedback = 0
    latest = None
    next_print = started
    while time.monotonic() - started < seconds:
        now = time.monotonic()
        if now >= next_tx:
            index = -2147483648 if index == 2147483647 else index + 1
            os.write(fd, command_from_baseline(
                baseline, index, move=move, steering=steering
            ))
            next_tx += 0.01
            if next_tx < now - 0.05:
                next_tx = now + 0.01
        timeout = max(0.0, min(0.01, next_tx - time.monotonic()))
        readable, _, _ = select.select([fd], [], [], timeout)
        if readable:
            receive.extend(os.read(fd, 4096))
            for frame in extract_feedback(receive):
                valid_feedback += 1
                latest = decode_feedback(frame)
                if raw:
                    show_feedback(frame, True)
        if latest and now >= next_print and not raw:
            print(json.dumps({
                "elapsed": round(now - started, 3),
                "command_index": index,
                "steering_raw": latest["steering"]["raw"],
                "holzer_raw": latest["holzer"]["raw"],
                "error_code": latest["error_code"],
                "returned_data_index": latest["returned_data_index"],
            }, ensure_ascii=False), flush=True)
            next_print = now + 0.1
    if require_feedback and valid_feedback == 0:
        raise RuntimeError("no CRC-valid 70-byte feedback; motion was not started")
    return index, latest


def run_control(fd, baseline, args):
    if args.confirm_motion != "CONTROL_AGV":
        raise SystemExit("control requires --confirm-motion CONTROL_AGV")
    if not (-0.10 <= args.velocity <= 0.10):
        raise SystemExit("initial-test velocity is limited to -0.10..0.10")
    if not (-5.0 <= args.steering_deg <= 5.0):
        raise SystemExit("initial-test steering is limited to -5..5 degrees")
    if not (0.1 <= args.duration <= 5.0):
        raise SystemExit("initial-test duration is limited to 0.1..5 seconds")

    base_move, base_steering, base_lift = struct.unpack_from(">hhh", baseline, 1)
    if abs(base_move) > 50 or abs(base_lift) > 50:
        raise SystemExit(
            f"baseline is not idle: move={base_move}, lift={base_lift}"
        )
    target_move = velocity_to_raw(args.velocity)
    target_steering = steering_radian_to_raw(args.steering_deg * 3.141592653589793 / 180.0)
    index = struct.unpack_from(">i", baseline, 17)[0]
    receive = bytearray()
    print(
        f"armed low-speed test: move {base_move}->{target_move}, "
        f"steering {base_steering}->{target_steering}", file=sys.stderr
    )

    # Establish communication using the captured idle state before motion.
    index, _ = send_for(
        fd, baseline, index, 1.0, receive, args.raw, require_feedback=True
    )
    try:
        # Ramp into the command in ten small steps.
        for step in range(1, 11):
            ratio = step / 10.0
            move = round(base_move + (target_move - base_move) * ratio)
            steering = round(base_steering + (target_steering - base_steering) * ratio)
            index, _ = send_for(
                fd, baseline, index, 0.05, receive, args.raw,
                move=move, steering=steering
            )
        index, _ = send_for(
            fd, baseline, index, args.duration, receive, args.raw,
            move=target_move, steering=target_steering
        )
        # Ramp movement down; retain a smooth return to the captured steering.
        for step in range(9, -1, -1):
            ratio = step / 10.0
            move = round(base_move + (target_move - base_move) * ratio)
            steering = round(base_steering + (target_steering - base_steering) * ratio)
            index, _ = send_for(
                fd, baseline, index, 0.05, receive, args.raw,
                move=move, steering=steering
            )
    finally:
        print("restoring captured idle frame", file=sys.stderr)
        send_for(fd, baseline, index, 1.0, receive, args.raw)


def run(args):
    baseline = None
    if args.mode in ("replay-idle", "control"):
        if not args.baseline:
            raise SystemExit(f"{args.mode} requires --baseline with a captured frame")
        baseline = parse_hex(args.baseline)
        errors = validate(baseline, 24)
        if errors:
            raise SystemExit("baseline is not a valid 24-byte frame: " + "; ".join(errors))
        print("TX enabled: replaying captured controls and outputs unchanged", file=sys.stderr)

    fd = configure_serial(args.port)
    if args.mode == "control":
        try:
            run_control(fd, baseline, args)
        finally:
            os.close(fd)
        return
    receive = bytearray()
    index = struct.unpack_from(">i", baseline, 17)[0] if baseline else 0
    next_tx = time.monotonic()
    try:
        while True:
            now = time.monotonic()
            if baseline is not None and now >= next_tx:
                index = -2147483648 if index == 2147483647 else index + 1
                os.write(fd, command_from_baseline(baseline, index))
                next_tx += 0.01
                if next_tx < now - 0.05:
                    next_tx = now + 0.01

            timeout = max(0.0, min(0.1, next_tx - now)) if baseline else 0.1
            readable, _, _ = select.select([fd], [], [], timeout)
            if readable:
                chunk = os.read(fd, 4096)
                receive.extend(chunk)
                for frame in extract_feedback(receive):
                    show_feedback(frame, args.raw)
    except KeyboardInterrupt:
        return
    finally:
        os.close(fd)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("mode", choices=("monitor", "replay-idle", "control"))
    parser.add_argument("--port", required=True, help="e.g. /dev/ttyS0")
    parser.add_argument(
        "--baseline",
        help="CRC-valid 24-byte idle command captured from Windows; replay-idle only",
    )
    parser.add_argument("--raw", action="store_true", help="print valid feedback as hex")
    parser.add_argument("--velocity", type=float, default=0.0,
                        help="control mode: configured velocity, limited to +/-0.10")
    parser.add_argument("--steering-deg", type=float, default=0.0,
                        help="control mode: absolute steering target, limited to +/-5 deg")
    parser.add_argument("--duration", type=float, default=1.0,
                        help="control mode: target hold time, 0.1..5 seconds")
    parser.add_argument("--confirm-motion",
                        help="control mode requires the literal CONTROL_AGV")
    run(parser.parse_args())


if __name__ == "__main__":
    main()
