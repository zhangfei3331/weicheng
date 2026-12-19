# star-office-tztek 现场快速接入手册

## 出发前准备的器材

主方案是复用原 Windows PC 的 COM1 整根车辆线缆，不在现场重做主控板端线序。

必须携带：

1. 工业隔离 USB-RS232，DB9 接口定义应与标准 PC COM1 DTE 相同；
2. 两个额外的 RS-232 接收通道，供 Windows 运行时双向被动抓包；
3. DB9 直通分线板，必须能保证监听通道只接 RX，不接 TX；
4. DB9 公/母转接头、直通和 Null-Modem 转接头各一，但只有导通确认后才能使用；
5. 万用表、便携示波器或 RS-232 测试器、针脚探针和绝缘材料；
6. 已按车辆电池范围选型的 19 V DC-DC、保险和备用原装 19 V 电源；
7. 标签机标签：`PC-TX`、`BOARD-TX`、`SGND`、`VEHICLE-RS232`、`SNIFFER-A/B`。

## 线序

标准 DB9 PC DTE 接口：

| DB9 针脚 | 名称 | 方向（相对 star-office） | 连接 |
|---:|---|---|---|
| 2 | RXD | 输入 | 原下位主控 TXD |
| 3 | TXD | 输出 | 原下位主控 RXD |
| 5 | Signal GND | 参考地 | 原下位主控通信地 |
| 1/4/6/7/8/9 | 未使用 | — | 保持原线束状态，不新增连接 |

监听分线器：

| 监听通道 | 只允许连接的接收输入 | 观察方向 |
|---|---|---|
| SNIFFER-A RX | PC 侧 DB9 pin 3 | Windows PC → 原主控 |
| SNIFFER-B RX | PC 侧 DB9 pin 2 | 原主控 → Windows PC |
| 两通道 SGND | PC 侧 DB9 pin 5 | 信号参考 |
| 两通道 TX | **悬空并绝缘** | 禁止并入原线路 |

若原 COM1 不是 DB9，停止接线，按原连接器针脚逐线导通到 PC UART/收发器；不能按
线色猜测。

## 现场步骤

### A. 插入监听分线器

1. 车辆断电、Windows PC 和 star-office 均断电；
2. 拍照记录原 COM1 连接方向、连接器和线号；
3. 拔下原 COM1，导通确认原 PC 端 2/3/5 脚；
4. 插入直通分线器，主通道保持原 PC 与主控连接；
5. SNIFFER-A/B 只接 RX 与 SGND，两个监听 TX 悬空；
6. 恢复供电，确认原 Windows AGV.exe 行为没有变化。

### B. 在 star-office 采集

```bash
ssh star-office-tztek
newgrp dialout
/home/nvidia/agv-control/agvctl preflight
```

从 `preflight` 输出识别两个新监听器的 `/dev/serial/by-id/...`。LONGSUNG Modem
不是车辆串口。

静止状态保持 30 秒：

```bash
agvctl capture /dev/serial/by-id/SNIFFER_A \
  /dev/serial/by-id/SNIFFER_B idle 30
agvctl prepare idle
```

`prepare` 必须同时发现有效 24 字节命令和 70 字节反馈，且空闲命令的 `move_raw`、
`lift_raw` 接近零。随后可另行采集 `steer-left`、`steer-right`、`forward`、`reverse`，
但只有 `idle` 用作重放基线。

### C. 切换到 star-office

1. 车辆断电；
2. 从 Windows PC 拔下原 COM1 整根车辆线缆；
3. 把该线缆直接插到 star-office 的最终隔离 USB-RS232 DTE 适配器；
4. 不改变主控板端线束；
5. 上电后先执行 `agvctl preflight`，识别最终适配器的 `/dev/serial/by-id/...`；
6. 先只读：

```bash
agvctl monitor /dev/serial/by-id/VEHICLE_RS232
```

确认不断出现 CRC 正确反馈后 Ctrl+C。然后车辆架空、专人守急停，重放空闲帧：

```bash
agvctl idle /dev/serial/by-id/VEHICLE_RS232 idle
```

观察至少一分钟：不得出现运动，主控通信故障应消失。Ctrl+C 后再做转向和低速测试：

```bash
agvctl control /dev/serial/by-id/VEHICLE_RS232 idle 0 3 1
agvctl control /dev/serial/by-id/VEHICLE_RS232 idle 0.03 0 1
agvctl control /dev/serial/by-id/VEHICLE_RS232 idle -0.03 0 1
```

正负号第一次必须在驱动轮架空状态确认。

## 立即停止条件

- Windows 原系统在插入分线器后出现任何异常；
- 任一监听器的 TX 被接入原线路；
- 测得信号不是 RS-232 电平；
- 空闲捕获没有同时得到有效 24/70 字节帧；
- 空闲帧的行走或举升值不接近零；
- Linux 只读阶段没有稳定反馈；
- 空闲重放产生接触器、抱闸、转向或行走等非预期动作；
- 急停、断通信或进程退出不能使车辆进入安全状态。
