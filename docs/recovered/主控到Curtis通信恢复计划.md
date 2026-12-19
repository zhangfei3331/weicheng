# 主控板到 Curtis / 执行器通信恢复计划

## 当前结论

现有部署包已经足够恢复 Linux 工控机与原主控板之间的通信，但不足以直接还原
主控板固件内部的 Curtis 协议。

已确认的证据：

- `AGV.exe` 只通过 `COM1`、115200、8N1 与主控板交换 24/70 字节帧；完整格式见
  `主控串口协议.md`。
- 软件配置没有启用 PC 侧 CAN 设备。`AGV.Sensor.CAN` 只是通用的 4 字节 ID、
  8 字节数据展示类，并未参与当前车辆控制。
- `ErrorCode.config` 同时出现 `CANComInitFail`、运行/转向电机故障、
  `DACCommunicationError`，并明确写有“CAN 通信反馈的舵角”。这证明下位主控同时
  存在 CAN 和 DAC/模拟量通道，但不能证明牵引、转向命令都经 CAN 下发。
- 部署目录中没有 DBC、EDS、DCF、主控固件、Curtis 参数文件或 VCL 源码。
- 已扫描 51 个、合计约 1.38 GB 的内存转储，没有发现 CRC 有效的 24/70 字节帧；
  这些转储来自视觉/定位模块，不能代替现场抓包。

因此应优先保留原下位主控，让 Linux 复现已经恢复的 COM1 协议。只有确实要替换
下位主控板时，才需要完整逆向 Curtis 总线和模拟量接口。

## 路径 A：保留原下位主控（推荐）

通信链路为：

```text
Linux 工控机 --COM1 24/70字节协议--> 原下位主控 --现有线束--> Curtis/阀组/IO
```

这条路径不需要猜 Curtis 私有协议，也保留原车的互锁、抱闸和安全逻辑。实施顺序：

1. 在 Windows 正常运行时，用隔离的双通道串口监听设备同时记录 TX、RX。先记录
   上电后静止 30 秒，得到真实的“安全空闲命令帧”，不要凭字段名猜测输出位的
   高低有效含义。
2. 分别记录急停、复位、手动/自动、前进、后退、左转、右转、举升、下降；每种
   动作单独保存，并记录准确起止时间。
3. 在 Linux 上先只监听主控反馈，不发送任何数据，验证串口电平类型、波特率、
   70 字节帧和 CRC。
4. 再连续发送从 Windows 捕获到的原始空闲帧，只递增 `DataIndex` 并重算 CRC；确认
   主控不报“工控通信中断”，且接触器、抱闸和执行器均不产生意外动作。
5. 车辆架空、清空测试区并有人守住急停后，才逐级测试很小的行走/转向控制量。

Linux 只读监听（不会发送数据）：

```bash
python3 tools/agv_linux_serial.py monitor --port /dev/ttyS0
```

获得 Windows 原机的 CRC 正确空闲命令帧后，可以原样重放其控制值、保留位和输出位；
工具只更新消息序号与 CRC：

```bash
python3 tools/agv_linux_serial.py replay-idle --port /dev/ttyS0 \
  --baseline 'AA ... 55'
```

`replay-idle` 并不自行定义“安全状态”。它拒绝无效基线，但无法判断捕获帧是否确实
来自车辆安全静止状态，所以不得用手工拼出的帧作为基线。

车辆架空、测试区清空、急停有人值守，并已验证空闲重放后，可做受限的短时动作测试：

```bash
# 低速直行；正负方向必须首次现场确认
python3 tools/agv_linux_serial.py control --port /dev/ttyS0 \
  --baseline 'AA ... 55' --velocity 0.05 --steering-deg 0 \
  --duration 1 --confirm-motion CONTROL_AGV

# 低速、目标舵角 +3 度
python3 tools/agv_linux_serial.py control --port /dev/ttyS0 \
  --baseline 'AA ... 55' --velocity 0.03 --steering-deg 3 \
  --duration 1 --confirm-motion CONTROL_AGV
```

初测命令硬限制为速度 ±0.10、舵角 ±5 度、持续 0.1 至 5 秒。程序先用空闲帧建立
通信且必须收到 CRC 正确的反馈，然后以小步斜坡进入控制值；正常结束或 Ctrl+C 时
恢复捕获的空闲帧。它不能替代机械急停、架空测试和现场监护。

注意：PC 的 COM1 可能是 RS-232，也可能经转换板接 TTL/RS-485。必须先看接口芯片、
标签或用示波器确认电平；不要把 USB-TTL 直接接到未确认的 RS-232 线上。

本车枚举结果为 `COM1 = ACPI\\PNP0501\\0`、`COM2 = ACPI\\PNP0501\\1`，说明它们
是板载 UART，而非 USB 串口。AGV.exe 运行时 Windows 报 COM1 当前不可用，符合端口
被程序独占的情况。ACPI 枚举不能证明外部接口一定是 RS-232 电平，仍需检查连接器和
收发器。

若确认 PC 端是标准 DB9 RS-232 DTE，通常 2 脚为 RXD、3 脚为 TXD、5 脚为 GND。
使用带 RS-232 电平接收器的串口分线板：一个只读通道监听 PC 的 TXD，另一个只读
通道监听主控的 TXD。监听器只能并接接收输入，不能把任何 TX 输出接到原线路上。

两路接到 Ubuntu 后可用以下工具采集；该工具以只读方式打开设备，没有串口写操作：

```bash
python3 tools/agv_dual_serial_capture.py \
  --pc-tx /dev/ttyUSB0 --board-tx /dev/ttyUSB1 \
  --output-dir capture_idle --seconds 30

python3 tools/agv_serial_protocol.py command --stream \
  < capture_idle/pc_to_board.bin
python3 tools/agv_serial_protocol.py feedback --stream \
  < capture_idle/board_to_pc.bin
```

## 路径 B：替换下位主控，恢复 Curtis 侧协议

### 1. 先确认物理接口

需要记录并拍照：

- 主控板完整型号、PCB 丝印、每个连接器和线号；
- Curtis 牵引控制器、转向控制器的完整铭牌型号和序列号；
- CANH/CANL、钥匙开关、互锁、方向、抱闸、油门/转矩模拟输入、编码器和故障输出
  的端子对应关系；
- Curtis 手持编程器导出的参数、应用/VCL 版本和故障历史。

断电后测 CANH-CANL 电阻。约 60 欧通常表示已有两个 120 欧终端；抓包适配器应关闭
额外终端。电阻和线色只能辅助判断，最终以控制器端子定义为准。

### 2. CAN 只听抓包

使用隔离 USB-CAN，并强制 listen-only。先从设备配置/示波器确定波特率；若资料完全
缺失，可只听尝试常见的 125/250/500 kbit/s，但不得在未知波特率下发送。

```bash
sudo apt install can-utils
sudo ip link set can0 down
sudo ip link set can0 type can bitrate 250000 listen-only on
sudo ip link set can0 up
candump -L can0 > idle.log
```

每次只做一个动作，建议日志集：

```text
idle.log  key_off.log  key_on.log  estop.log
forward_1.log  forward_2.log  reverse_1.log
left_1.log  right_1.log  steer_hold.log
lift_up.log  lift_down.log  induced_fault.log
```

对比日志：

```bash
python3 tools/can_trace_compare.py \
  idle=idle.log forward=forward_1.log reverse=reverse_1.log \
  left=left_1.log right=right_1.log
```

候选报文必须通过重复实验确认：方向翻转时符号/位应稳定翻转，两个速度档应呈单调
变化，松手后应回到空闲值，并能和 COM1 命令及舵角反馈在时间上对应。仅凭某个字节
“看起来像速度”不能建立协议。

### 3. 同步检查 DAC/模拟量路径

抓 CAN 的同时，用高阻抗差分示波器记录主控到 Curtis 的模拟命令线、方向/互锁和
抱闸线。若动作时 CAN 只有状态反馈，而模拟电压随速度命令单调变化，则牵引很可能是
DAC/模拟油门控制；若转向目标只在 CAN 上变化，则可能形成“牵引模拟量 + 转向 CAN”
的混合架构。

不要用普通示波器地夹任意夹接动力电池负极或浮地控制回路，也不要通过短接端子测试。

## 最小可交付数据

要完成可验证的 Linux 实现，至少需要：

1. Windows 正常状态下的 COM1 双向原始抓包，包含空闲和各单动作；
2. 同期 CAN 的 `candump -L` 日志；
3. 主控板和 Curtis 完整型号、端子/线束照片；
4. Curtis 参数/VCL 导出；
5. 若命令走模拟量，则需动作—电压标定表以及互锁、方向、抱闸的电平真值表。

在这些数据到齐前，可以完成 Linux 到原主控板的串口适配，但不能安全、诚实地声称
已经复现了“新主控板直接控制 Curtis”的全部通信。
