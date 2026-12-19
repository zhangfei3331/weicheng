#!/usr/bin/env python3
from pathlib import Path


path = Path("/home/nvidia/workspaces/mantis/calib_data_picker/calib_collector.py")
text = path.read_text(encoding="utf-8")
old = '        "--once --no-arr")\n'
new = '        "--once --no-arr --no-daemon")\n'
if new not in text:
    if text.count(old) != 1:
        raise RuntimeError(f"probe patch anchor count: {text.count(old)}")
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("patched RViz probe to bypass stale ROS 2 daemon")
else:
    print("RViz probe already patched")
