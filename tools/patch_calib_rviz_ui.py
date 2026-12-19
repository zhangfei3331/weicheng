#!/usr/bin/env python3
"""Apply the v44 RViz/X11 integration to calib_data_picker."""

from pathlib import Path


ROOT = Path("/home/nvidia/workspaces/mantis/calib_data_picker")


def replace_once(path: Path, old: str, new: str) -> None:
    text = path.read_text(encoding="utf-8")
    if new in text:
        print(f"already patched: {path.name}")
        return
    if text.count(old) != 1:
        raise RuntimeError(
            f"expected one patch anchor in {path}, found {text.count(old)}"
        )
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print(f"patched: {path.name}")


collector = ROOT / "calib_collector.py"

replace_once(
    collector,
    "from body_calib_motion_plan import describe_motion, motion_stage_enabled\n",
    "from body_calib_motion_plan import describe_motion, motion_stage_enabled\n"
    "from calib_x11 import prepare_container_x11\n",
)

replace_once(
    collector,
    'CTR_XAUTHORITY = str(VIEWERS_CONFIG.get("xauthority", "")).strip()\n',
    'CTR_XAUTHORITY = str(VIEWERS_CONFIG.get("xauthority", "")).strip()\n'
    'HOST_XAUTHORITY = str(VIEWERS_CONFIG.get("host_xauthority", "")).strip()\n'
    'RVIZ_POINTCLOUD_TOPIC = str(VIEWERS_CONFIG.get(\n'
    '    "pointcloud_topic", "/livox/lidar_centor/lidar_view"))\n',
)

replace_once(
    collector,
    "# ---- rviz2 / rqt:在容器里起,画面走宿主机的 X ----------------------------\n"
    "# 容器是 --net=host 且挂了 /tmp/.X11-unix。显式使用工具配置的 DISPLAY，\n"
    "# 避免容器创建时遗留的错误 DISPLAY（例如 :1）覆盖车机实际桌面 :0。\n",
    "# ---- rviz2 / rqt:在容器里起,画面走宿主机的 X ----------------------------\n"
    "# DISPLAY/Xauthority 由配置指定；启动前 prepare_container_x11 会把宿主机\n"
    "# X socket 绑定进正在运行的容器，并同步当前桌面 cookie。\n",
)

replace_once(
    collector,
    '    display_env = f"export DISPLAY={shlex.quote(CTR_DISPLAY)}"\n'
    "    if CTR_XAUTHORITY:\n"
    '        display_env += f" XAUTHORITY={shlex.quote(CTR_XAUTHORITY)}"\n',
    '    display_env = (f"export DISPLAY={shlex.quote(CTR_DISPLAY)} "\n'
    '                   "QT_X11_NO_MITSHM=1")\n'
    "    if CTR_XAUTHORITY:\n"
    '        display_env += f" XAUTHORITY={shlex.quote(CTR_XAUTHORITY)}"\n',
)

replace_once(
    collector,
    "def build_viewer_stop_cmd(viewer: str) -> list:\n",
    "def build_rviz_pointcloud_probe_cmd() -> list:\n"
    "    return build_ctr_cmd(\n"
    "        f\"timeout 8 ros2 topic echo {shlex.quote(RVIZ_POINTCLOUD_TOPIC)} \"\n"
    "        \"--once --no-arr\")\n\n\n"
    "def build_viewer_stop_cmd(viewer: str) -> list:\n",
)

old_start = '''            # 宿主机放行本机 X 客户端:容器是 --net=host 且挂了 X11 socket,
            # 但没这一步它连不上显示(以前是操作员手工敲的那条 xhost)。
            try:
                subprocess.run(["xhost", "+local:"], capture_output=True,
                               text=True, timeout=10)
            except Exception as error:
                self._log(f"xhost +local: 没跑成({error}),画面起不来就先手工执行一次")
            already = subprocess.run(build_viewer_check_cmd(viewer),
'''
new_start = '''            # 容器由旧版本创建时没有挂载 X11 socket。每次打开窗口前在
            # 容器 mount namespace 内补 bind mount，并同步当前桌面 cookie；
            # 容器重建后也能自动恢复，不需要开放 xhost +local:。
            try:
                detail = prepare_container_x11(
                    CONTAINER, CTR_DISPLAY, CTR_XAUTHORITY, HOST_XAUTHORITY)
                self._log(f"容器图形环境已就绪: {detail}")
            except Exception as error:
                self.root.after(
                    0, self._finish_viewer, viewer, False,
                    f"准备容器图形环境失败: {error}")
                return
            if viewer == "rviz":
                try:
                    pointcloud = subprocess.run(
                        build_rviz_pointcloud_probe_cmd(), capture_output=True,
                        text=True, timeout=12)
                except Exception as error:
                    self.root.after(
                        0, self._finish_viewer, viewer, False,
                        f"检查中心 MID360 点云失败: {error}")
                    return
                if pointcloud.returncode != 0:
                    detail = (pointcloud.stderr or pointcloud.stdout).strip()
                    self.root.after(
                        0, self._finish_viewer, viewer, False,
                        "中心 MID360 点云未到达 " + RVIZ_POINTCLOUD_TOPIC +
                        (f"：{detail}" if detail else ""))
                    return
            already = subprocess.run(build_viewer_check_cmd(viewer),
'''
replace_once(collector, old_start, new_start)

config = ROOT / "collector_config.json"
replace_once(
    config,
    '    "xauthority": "/tmp/Xauthority.nvidia",\n',
    '    "xauthority": "/tmp/Xauthority.nvidia",\n'
    '    "host_xauthority": "/run/user/1000/gdm/Xauthority",\n'
    '    "pointcloud_topic": "/livox/lidar_centor/lidar_view",\n',
)

check_environment = ROOT / "check_environment.py"
replace_once(
    check_environment,
    '    for script in ("calib_collector.py", "body_calib_session.py",\n',
    '    for script in ("calib_collector.py", "calib_x11.py",\n'
    '                   "body_calib_session.py",\n',
)

replace_once(
    collector,
    "v43 修复(2026-11-29):\n",
    "v44 修复(2026-11-29):\n"
    "- UI 打开 RViz/rqt 前自动把宿主机 X11 socket 绑定进运行中的容器并同步授权，\n"
    "  不再要求容器预先挂载 /tmp/.X11-unix，也不再使用 xhost +local:。\n"
    "- 打开点云前确认中心 MID360 的 PointCloud2 已到达，失败时直接提示话题名。\n\n"
    "v43 修复(2026-11-29):\n",
)
