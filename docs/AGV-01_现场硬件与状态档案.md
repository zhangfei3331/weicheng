# AGV-01 现场硬件与状态档案（技术基线备忘）

> 更新时间：2026-12-10  
> 用途：汇总截至目前在 `AGV-01` 现场实测核实的硬件配置、网络/传感器拓扑、故障排查记录与软件基线，供后续串口抓包、N150 替换及 ROS2 迁移任务直接调用。

---

## 1. 主机与访问信息

- **SSH 别名**：`AGV-01`（`192.168.8.123`，端口 `22`，用户 `AGV`）
- **主机名 / 系统**：`DESKTOP-583F80A`（Windows 10，默认 SSH Shell 为 PowerShell，未安装 Python）
- **原装硬件配置**：
  - **CPU**：`Intel(R) Core(TM) i5-6500 CPU @ 3.20GHz`（4 核 4 线程，Intel 100/C230 系列芯片组，AMT SOL 设备 ID `PCI\VEN_8086&DEV_A13D`）
  - **内存**：`8 GB` Kingston DDR4-2667（`99P5700-014.A00G`，主板共 2 条 SO-DIMM 槽，插 1 条）
  - **硬盘**：`Lenovo SSD SL700 M.2 128G`
  - **无线网卡**：`Intel(R) Dual Band Wireless-AC 7260`（Mini-PCIe，连接 `192.168.8.0/24`）

---

## 2. 网络与外设传感器拓扑（已实测确认）

| 接口名称 | 网卡型号 | 速率 / IP | 对端设备（ARP / TCP 实测） |
|---|---|---|---|
| `以太网` | Intel I219-LM | `1 Gbps` / `169.254.220.85/16` | **海康 GigE 上视相机**：`169.254.19.252`（MAC `b0-b3-53-63-fc-12`，`SN: 00F92941499`，2448×2048） |
| `以太网 2` | Intel I211 | `100 Mbps` / `192.168.0.100/24` | **SICK 2D 激光雷达**：`192.168.0.1:2111`（TCP CoLa 已连接，MAC `00-06-77-35-c6-b5`） |
| `WLAN` | Intel AC 7260 | `650 Mbps` / `192.168.8.123/24` | 无线调试 / 办公网 |

---

## 3. 串口与供电/电气柜信息

### 3.1 串口映射
- **`COM1`**（`ACPI\PNP0501\0`，标准 DB9 DTE：2-RXD、3-TXD、5-SGND）：
  - 连接原车下位主控板（`BoardName="CounterBalanced"`），`115200`、8N1、**100 Hz**、超时 `15 ms`。
  - 24 字节下发帧 / 70 字节反馈帧协议详见 [主控串口协议.md](file:///home/fred/Code/weicheng/robot/docs/recovered/主控串口协议.md)。
- **`COM2`**（`ACPI\PNP0501\1`）：板载备用。
- **`COM3`**（Prolific PL2303GT USB 转串口）：`9600` 波特率，连接语音播报模块（`Actuators.config` 中 `SerialSoundPlayer`）。
- **`COM4`**（Prolific PL2303GT USB 转串口）：备用。
- **`COM5`**：Intel AMT SOL（非物理外设串口）。

### 3.2 电源与继电器柜关键记录
- **主控供电电源**：明纬导轨 DC-DC 电源 **`DDR-240B-24`**（输入 `16.8–33.6V DC`，输出 `24V DC / 10A`）。
  - *注意*：替换 Intel N150 时需核对 N150 DC 输入电压；若 N150 仅支持 12V/19V，不可直连 24V，需在 `DDR-240B-24` 后加降压稳压 DC-DC。
- **继电器柜故障排查与恢复记录（2026-12-06 ~ 2026-12-10）**：
  - **原故障现象**：`AGV Test` 显示 `原车上电` 未打勾、电压仅 `3.952 V`（raw `260`）、`安全锁定` 亮起、错误码在 `0x0430002F`（左激光近距触发）与 `0x04300030`（右激光近距触发）间交替，手动遥控器无响应（8 根线对地 0V）。
  - **定位根因**：导轨继电器排中，下排超薄继电器最下方工位（紧挨下方 Honeywell `TMR-1C-AD240` 时间继电器上方）的**菲尼克斯 6.2mm 可插拔黑色 4 脚直流固态继电器（`OPT-24DC/24DC/2` 系列，24V DC / 2A~3A）**从底座脱落（底座橙色卡扣弹出且黄灯亮起，输出断路）。
  - **当前状态**：更换插回 24V 4 脚可插拔固态继电器后，**手动遥控与整车上电已恢复正常**；2026-12-10 实测 `AGV.exe`（PID `5744`）以 100 Hz 正常运行，日志 `20261210113640.txt` 持续记录（`V: 4392`）。

---

## 4. 原软件目录与关键配置参数

- **部署目录**：`D:\2.9.19.210625_test_wzx\`
  - 主程序：`AGV.exe`（运行时独占 `COM1`，本地监听 TCP `6542`、`2500`）
  - 底层串口调试工具：`AGVTest.exe`（可直观查看 70 字节反馈开关量、错误码及手动测试输出）
  - 配置目录：`D:\2.9.19.210625_test_wzx\config\`
- **关键参数摘录**：
  - `LRealTimeCore.config`：轴距 `wheelbase = 1314.6926 mm`（算法 `Reach_NoGyro`）
  - `agv.config`：`AGVType="CounterBalanced"`，`MaxForwardVelocity="1"`，`MaxBackwardVelocity="0.8"`，`VelocityForLaserFar="0.8"`，`VelocityForLaserMedium="0.4"`，`VelocityForSecurity="0.3"`
  - `Actuators.config`：行走 raw 限幅 `[-8000, 8000]`；转向 raw 限幅 `[-9000, 9000]`（零点 `69`）；举升 Z raw 限幅 `[-255, 255]`
  - `ControlCenter.config`：原中控地址 `192.168.30.249:6545`，AGV ID `9527`，通信间隔 `125 ms`（Protobuf 见 [CC.proto](file:///home/fred/Code/weicheng/robot/docs/recovered/CC.proto)）

---

## 5. 串口抓包成果与下一步操作衔接点

1. **已完成：30 秒双向空闲基线抓包（2026-12-12）**：
   - 监听设备映射（CH342 双串口）：
     - `PC → 主控`：`/dev/serial/by-id/usb-1a86_USB_Dual_Serial_5B08021223-if02`
     - `主控 → PC`：`/dev/serial/by-id/usb-1a86_USB_Dual_Serial_5B08021223-if00`
   - 采集目录：[captures/idle-20261212-0100/](file:///home/fred/Code/weicheng/robot/captures/idle-20261212-0100/baseline.hex)（3000/3000 帧 24B 命令 + 2999/2999 帧 70B 反馈，100 Hz，CRC 100% 通过，仅 1 种命令模式）。
   - **空闲基线帧**：`AA 00 00 00 45 FF F7 00 00 00 00 58 04 DD 00 00 00 00 00 3A B9 7F 50 55`
     - `move_raw = 0`，`steering_raw = 69`，`lift_raw = -9`，`outputs_hex = 5804DD000000`
     - 已实证输出位极性：`brake = True`（bit 4 = 1）对应反馈 `ipc_force_brake = True`（工控强制抱闸）。
2. **已完成：前后行走单动作抓包与物理方向标定（2026-12-12）**：
   - **约定方向**：以**背离货叉方向为前进（Forward）**，以**货叉方向为后退（Reverse）**。
   - **前进（背离货叉）**：[captures/forward-20261212-0106/](file:///home/fred/Code/weicheng/robot/captures/forward-20261212-0106/summary.json)（500 帧命令 + 499 帧反馈）→ `move_raw < 0`（实测 `-517 ~ 0`），`holzer_raw` **递增**（`7752 → 9208`）。
   - **后退（朝向货叉）**：[captures/reverse-20261212-0104/](file:///home/fred/Code/weicheng/robot/captures/reverse-20261212-0104/summary.json)（501 帧命令 + 500 帧反馈）→ `move_raw > 0`（实测 `0 ~ +282`），`holzer_raw` **递减**（`57532 → 56881`）。
   - **抱闸与延迟实证**：所有 `move_raw != 0` 的帧中 `brake`（bit 4）均为 `False`（松闸）；反馈 `ipc_force_brake` 滞后下发 `brake` 恰好 1 帧（10 ms）。
3. **已完成：转向与货叉举升/下降单动作抓包与反馈标定（2026-12-12）**：
   - **左转**：[captures/steer-left-20261212-0110/](file:///home/fred/Code/weicheng/robot/captures/steer-left-20261212-0110/summary.json)（500/500 帧）→ 舵角反馈 `steering_raw` 正向增大（`-10 → +5387`，`-0.89° → +59.83°`，**左转 = 正 `+`**）。
   - **右转**：[captures/steer-right-20261212-0111/](file:///home/fred/Code/weicheng/robot/captures/steer-right-20261212-0111/summary.json)（499/500 帧）→ 舵角反馈 `steering_raw` 负向减小（最低 `-8035` / `-91.17°`，**右转 = 负 `-`**）。
   - **举升**：[captures/lift-up-20261212-0112/](file:///home/fred/Code/weicheng/robot/captures/lift-up-20261212-0112/summary.json)（500/501 帧）→ 拉线高度 `height_raw` 递增（`-124 → 707326`，`0.038 m → 0.659 m`），`lift_bottom` 从 `True → False`。
   - **下降**：[captures/lift-down-20261212-0112/](file:///home/fred/Code/weicheng/robot/captures/lift-down-20261212-0112/summary.json)（500/499 帧）→ 拉线高度 `height_raw` 递减（`484989 → 388851`，`0.463 m → 0.379 m`）。
   - *注*：上述转向与举升均为手动遥控模式采集（`manual_mode = True`），上位机下发 `steering_raw` 维持 `69`、`lift_raw` 维持 `-9`；后续若通过 `AGV Test` 或自动模式做转向/举升，可再补充上位机主动下发帧校验。
3. **N150 + Ubuntu + ROS2 替换推进**：
   - 完整实施路线与验收清单见 [AGV-01_N150_ROS2升级改造计划.md](file:///home/fred/Code/weicheng/robot/docs/AGV-01_N150_ROS2升级改造计划.md)。
   - 首次控制权切换前务必严格执行：只读监听 → 空闲基线重放 1 分钟 → **驱动轮架空 + 专人守急停**低速试探 → 故障断连保护验证。
