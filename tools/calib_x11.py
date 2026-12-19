#!/usr/bin/env python3
"""Prepare a running Docker container to display GUI apps on the host X11 session."""

from __future__ import annotations

import os
import re
import socket
import subprocess
import sys
import threading
import time
from pathlib import Path


def _run(command, timeout=15):
    return subprocess.run(
        command, capture_output=True, text=True, timeout=timeout
    )


def _check(result, description):
    if result.returncode == 0:
        return
    detail = (result.stderr or result.stdout).strip()
    raise RuntimeError(f"{description}失败: {detail or '退出码 ' + str(result.returncode)}")


def _display_number(display):
    match = re.search(r":(\d+)(?:\.\d+)?$", display)
    if not match:
        raise RuntimeError(f"不支持的 DISPLAY: {display!r}")
    return match.group(1)


def _find_host_xauthority(configured=""):
    candidates = [
        configured,
        os.environ.get("XAUTHORITY", ""),
        f"/run/user/{os.getuid()}/gdm/Xauthority",
        str(Path.home() / ".Xauthority"),
    ]
    for candidate in candidates:
        if candidate and Path(candidate).is_file():
            return Path(candidate)
    raise RuntimeError(
        "找不到宿主机 Xauthority；检查当前桌面登录会话或配置 viewers.host_xauthority"
    )


def _pump(source, destination):
    try:
        while True:
            data = source.recv(65536)
            if not data:
                break
            destination.sendall(data)
    except OSError:
        pass
    finally:
        try:
            destination.shutdown(socket.SHUT_WR)
        except OSError:
            pass


def _proxy_connection(client, host_socket):
    upstream = socket.socket(socket.AF_UNIX, socket.SOCK_STREAM)
    try:
        upstream.connect(host_socket)
        reverse = threading.Thread(
            target=_pump, args=(upstream, client), daemon=True)
        reverse.start()
        _pump(client, upstream)
        reverse.join(timeout=2)
    finally:
        client.close()
        upstream.close()


def run_x11_proxy(host_socket, container_socket):
    """Expose a host X socket at a path visible inside the container."""
    target = Path(container_socket)
    target.parent.mkdir(parents=True, exist_ok=True)
    try:
        target.unlink()
    except FileNotFoundError:
        pass
    listener = socket.socket(socket.AF_UNIX, socket.SOCK_STREAM)
    listener.bind(str(target))
    os.chmod(target, 0o777)
    listener.listen(16)
    while True:
        client, _ = listener.accept()
        threading.Thread(
            target=_proxy_connection, args=(client, host_socket),
            daemon=True).start()


def prepare_container_x11(container, display, container_xauthority,
                          host_xauthority=""):
    """Proxy the host X socket and copy its cookie into a running container.

    This works with an already-running container whose private mount namespace
    did not receive /tmp/.X11-unix.  It avoids restarting robot services and
    avoids weakening host-wide X access with xhost.
    """
    display_number = _display_number(display)
    host_socket = Path(f"/tmp/.X11-unix/X{display_number}")
    if not host_socket.exists():
        raise RuntimeError(f"宿主机显示 socket 不存在: {host_socket}")
    if not container_xauthority:
        raise RuntimeError("viewers.xauthority 不能为空")

    inspect = _run([
        "docker", "inspect", "-f", "{{.State.Pid}} {{.State.Running}}", container
    ])
    _check(inspect, f"检查容器 {container}")
    fields = inspect.stdout.strip().split()
    if len(fields) != 2 or fields[1].lower() != "true" or not fields[0].isdigit():
        raise RuntimeError(f"容器 {container} 未运行")
    pid = fields[0]

    _check(_run(["docker", "exec", container, "mkdir", "-p", "/tmp/.X11-unix"]),
           "创建容器X11目录")
    socket_check = _run([
        "docker", "exec", container, "test", "-S",
        f"/tmp/.X11-unix/X{display_number}",
    ])
    if socket_check.returncode != 0:
        container_socket = f"/proc/{pid}/root/tmp/.X11-unix/X{display_number}"
        _run(["docker", "exec", container, "rm", "-f",
              f"/tmp/.X11-unix/X{display_number}"])
        subprocess.Popen(
            ["sudo", "-n", sys.executable, str(Path(__file__).resolve()),
             "--proxy", str(host_socket), container_socket],
            stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL, start_new_session=True)
        deadline = time.monotonic() + 4
        while time.monotonic() < deadline:
            socket_check = _run([
                "docker", "exec", container, "test", "-S",
                f"/tmp/.X11-unix/X{display_number}",
            ])
            if socket_check.returncode == 0:
                break
            time.sleep(0.2)
        else:
            raise RuntimeError(
                "创建容器X11代理失败；检查免密sudo及 /tmp/.X11-unix 权限")

    xauth = _find_host_xauthority(host_xauthority)
    _check(_run(["docker", "cp", str(xauth),
                 f"{container}:{container_xauthority}"]),
           "复制Xauthority到容器")
    _check(_run(["docker", "exec", container, "chmod", "600",
                 container_xauthority]), "设置容器Xauthority权限")

    verify = _run([
        "docker", "exec", container, "sh", "-c",
        f"test -S /tmp/.X11-unix/X{display_number} && "
        f"test -r {container_xauthority}",
    ])
    _check(verify, "验证容器X11环境")
    return f"DISPLAY={display}, proxy=X{display_number}, xauth={xauth}"


if __name__ == "__main__":
    if len(sys.argv) == 4 and sys.argv[1] == "--proxy":
        run_x11_proxy(sys.argv[2], sys.argv[3])
    else:
        raise SystemExit("usage: calib_x11.py --proxy HOST_SOCKET CONTAINER_SOCKET")
