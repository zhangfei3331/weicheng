#!/usr/bin/env python3
"""Decode recovered 24-byte command and 70-byte feedback frames."""

import argparse
import json
import math
import struct
import sys


INPUT_BITS = {
    0: "stop", 1: "pause", 2: "reset", 3: "continue", 4: "manual_mode",
    5: "forward_collision", 6: "charge_stopped", 8: "lift_top", 9: "lift_bottom",
    10: "left_back_obstacle", 11: "right_back_obstacle", 12: "overhead_obstacle",
    16: "laser_left_close", 17: "laser_left_medium", 18: "laser_left_far",
    19: "laser_left_breakdown", 20: "laser_right_close", 21: "laser_right_medium",
    22: "laser_right_far", 23: "laser_right_breakdown", 24: "laser_front_close",
    25: "laser_front_medium", 26: "laser_front_far", 27: "laser_front_breakdown",
    28: "touch_goods_left", 29: "left_fork_constriction", 30: "touch_goods_right",
    31: "right_fork_constriction", 32: "low_layer_stop", 33: "ipc_comm_lost",
    34: "gyro_comm_lost", 35: "vehicle_power_on", 36: "charging",
    37: "photoelectric_lost", 38: "ipc_force_brake", 39: "ipc_force_shutdown",
    41: "steering_coder_error", 42: "height_coder_error",
}

OUTPUT_BITS = {
    0: "torque_off", 2: "shutdown", 3: "camera_led_up", 4: "brake",
    5: "charging", 6: "camera_output_up", 8: "light_red", 9: "light_green",
    10: "light_yellow", 11: "turn_left", 12: "turn_right",
    16: "laser_left_1", 17: "laser_left_2", 18: "laser_left_3", 19: "laser_left_4",
    20: "laser_right_1", 21: "laser_right_2", 22: "laser_right_3", 23: "laser_right_4",
    26: "floodlight", 32: "low_layer_stop_reset", 41: "steering_coder_reset",
    42: "height_coder_reset",
}


def crc16(data):
    crc = 0xFFFF
    for value in data:
        crc ^= value
        for _ in range(8):
            crc = ((crc >> 1) ^ 0x8408) if crc & 1 else (crc >> 1)
            crc &= 0xFFFF
    return crc


def bits(data, names):
    value = int.from_bytes(data, "little")
    return {name: bool(value & (1 << bit)) for bit, name in names.items()}


def real_value(raw, zero, dead, scale):
    centered = raw - zero
    if abs(centered) <= dead:
        return 0.0
    return (1 if centered > 0 else -1) * (abs(centered) - dead) * scale


def validate(frame, length):
    errors = []
    if len(frame) != length: errors.append(f"length={len(frame)}, expected={length}")
    if len(frame) >= 1 and frame[0] != 0xAA: errors.append("header is not AA")
    if len(frame) >= 1 and frame[-1] != 0x55: errors.append("tail is not 55")
    if len(frame) == length:
        expected = int.from_bytes(frame[-3:-1], "big")
        actual = crc16(frame[:-3])
        if expected != actual: errors.append(f"crc={expected:04X}, calculated={actual:04X}")
    return errors


def decode_feedback(f):
    if len(f) != 70: raise ValueError("feedback frame must contain 70 bytes")
    steer = struct.unpack_from(">h", f, 3)[0]
    holzer = struct.unpack_from(">H", f, 7)[0]
    height = struct.unpack_from(">i", f, 17)[0]
    move_handle = struct.unpack_from(">h", f, 21)[0]
    steer_handle = struct.unpack_from(">H", f, 23)[0]
    gyro = struct.unpack_from(">i", f, 35)[0]
    lift_handle = struct.unpack_from(">h", f, 39)[0]
    voltage = struct.unpack_from(">H", f, 47)[0]
    current = struct.unpack_from(">h", f, 49)[0]
    battery = struct.unpack_from(">h", f, 51)[0]
    return {
        "valid": not validate(f, 70), "errors": validate(f, 70),
        "steering": {"raw": steer, "radian": (steer - 69) * 0.000196349540849362},
        "holzer": {"raw": holzer, "meter_per_count": 0.00020355590238403},
        "height": {"raw": height, "value": (height + 43318) * 8.7721960520589e-7},
        "move_handle": {"raw": move_handle, "velocity": real_value(move_handle, 0, 10, 0.00049055678194751)},
        "steering_handle": {"raw": steer_handle, "radian_unclamped": steer_handle * -0.00208052493615218},
        "error_code": struct.unpack_from(">i", f, 31)[0],
        "gyroscope": {"raw": gyro, "radian_per_count": 0.000174533},
        "lift_handle": {"raw": lift_handle, "velocity": real_value(lift_handle, 0, 30, -7.50938673341677e-5)},
        "inputs": bits(f[41:47], INPUT_BITS),
        "voltage": {"raw": voltage, "volt": voltage * 0.0152},
        "current": {"raw": current, "ampere": (current + 400) * 0.1},
        "battery": {"raw": battery, "fraction": ((battery // 5) * 5) / 100.0},
        "image_index": struct.unpack_from(">i", f, 55)[0],
        "returned_data_index": struct.unpack_from(">i", f, 59)[0],
        "data_index": struct.unpack_from(">i", f, 63)[0],
        "crc": f[67:69].hex().upper(),
    }


def decode_command(f):
    if len(f) != 24: raise ValueError("command frame must contain 24 bytes")
    move, steering, lift = struct.unpack_from(">hhh", f, 1)
    return {
        "valid": not validate(f, 24), "errors": validate(f, 24),
        "move": {"raw": move, "velocity_approx": move / (2314.46 if move >= 0 else 2312.22)},
        "steering": {"raw": steering, "radian_approx": (steering - 69) / 5729.0},
        "lift": {"raw": lift},
        "reserved_1": f[7:9].hex().upper(), "reserved_2": f[9:11].hex().upper(),
        "outputs": bits(f[11:17], OUTPUT_BITS),
        "data_index": struct.unpack_from(">i", f, 17)[0],
        "crc": f[21:23].hex().upper(),
    }


def encode_command(move, steering, lift, outputs, data_index,
                   reserved_1=b"\x00\x00", reserved_2=b"\x00\x00"):
    """Build one 24-byte PC-to-mainboard command frame.

    ``outputs`` is the six-byte wire representation.  Its active levels are
    intentionally not guessed here; obtain them from a captured idle frame.
    """
    if len(outputs) != 6:
        raise ValueError("outputs must contain exactly 6 bytes")
    if len(reserved_1) != 2 or len(reserved_2) != 2:
        raise ValueError("reserved fields must contain exactly 2 bytes")
    frame = bytearray(24)
    frame[0] = 0xAA
    struct.pack_into(">hhh", frame, 1, move, steering, lift)
    frame[7:9] = reserved_1
    frame[9:11] = reserved_2
    frame[11:17] = outputs
    struct.pack_into(">i", frame, 17, data_index)
    struct.pack_into(">H", frame, 21, crc16(frame[:21]))
    frame[23] = 0x55
    return bytes(frame)


def command_from_baseline(baseline, data_index, move=None, steering=None, lift=None):
    """Copy a captured valid command, changing only requested controls/index."""
    errors = validate(baseline, 24)
    if errors:
        raise ValueError("invalid baseline command: " + "; ".join(errors))
    frame = bytearray(baseline)
    current = struct.unpack_from(">hhh", frame, 1)
    struct.pack_into(
        ">hhh", frame, 1,
        current[0] if move is None else move,
        current[1] if steering is None else steering,
        current[2] if lift is None else lift,
    )
    struct.pack_into(">i", frame, 17, data_index)
    struct.pack_into(">H", frame, 21, crc16(frame[:21]))
    return bytes(frame)


def velocity_to_raw(velocity):
    """Convert configured vehicle velocity to the mainboard int16 command."""
    scale = 2314.46 if velocity >= 0 else 2312.22
    return max(-8000, min(8000, round(scale * velocity)))


def steering_radian_to_raw(radian):
    """Convert absolute configured steering angle to the mainboard command."""
    if not math.isfinite(radian):
        raise ValueError("steering angle must be finite")
    return max(-9000, min(9000, round(5729.0 * radian + 69.0)))


def parse_hex(text):
    cleaned = "".join(c for c in text if c in "0123456789abcdefABCDEF")
    if len(cleaned) % 2: raise ValueError("hex input has an odd number of digits")
    return bytes.fromhex(cleaned)


def scan_stream(data, kind):
    length = 24 if kind == "command" else 70
    decoder = decode_command if kind == "command" else decode_feedback
    frames = []
    offset = 0
    while offset + length <= len(data):
        start = data.find(b"\xAA", offset)
        if start < 0 or start + length > len(data):
            break
        candidate = data[start:start + length]
        if not validate(candidate, length):
            item = decoder(candidate)
            item["stream_offset"] = start
            item["hex"] = candidate.hex().upper()
            frames.append(item)
            offset = start + length
        else:
            offset = start + 1
    return frames


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("kind", choices=["command", "feedback"])
    ap.add_argument("hex", nargs="?", help="hex frame; read stdin when omitted")
    ap.add_argument("--stream", action="store_true", help="scan a byte stream and return every CRC-valid frame")
    args = ap.parse_args()
    frame = parse_hex(args.hex if args.hex is not None else sys.stdin.read())
    if args.stream:
        result = scan_stream(frame, args.kind)
    else:
        result = decode_command(frame) if args.kind == "command" else decode_feedback(frame)
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
