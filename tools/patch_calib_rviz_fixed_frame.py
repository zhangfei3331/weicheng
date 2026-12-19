#!/usr/bin/env python3
from pathlib import Path


path = Path("/home/nvidia/workspaces/mantis/calib_data_picker/calib_view.rviz")
text = path.read_text(encoding="utf-8")
old = "    Fixed Frame: base_link\n"
new = "    Fixed Frame: centor_livox_frame\n"
if new not in text:
    if text.count(old) != 1:
        raise RuntimeError(f"fixed-frame anchor count: {text.count(old)}")
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("patched RViz fixed frame to centor_livox_frame")
else:
    print("RViz fixed frame already patched")
