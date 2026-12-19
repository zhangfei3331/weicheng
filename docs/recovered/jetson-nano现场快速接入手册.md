# jetson-nano（实际为 Jetson AGX Orin）现场快速接入手册

## 已确认环境

- SSH：`jetson-nano` / `jetson-nano-wan`；
- 设备树型号：`Jetson AGX Orin Developer Kit`；
- Ubuntu 20.04、Python 3.8；
- `/dev/ttyUSB0..3` 属于 LONGSUNG USB Modem，不可用于车辆控制；
- AGV 工具目录：`/home/nvidia/agv-control`；
- 操作入口：`agvctl`。

## 接线主方案

复用原 Windows PC 的 COM1 整根车辆线缆，不改原下位主控端线序。最终使用工业
隔离 USB-RS232 DTE 适配器连接 Jetson USB 与原车辆线缆。

标准 DB9 PC DTE：

| DB9 针脚 | 信号 | 连接 |
|---:|---|---|
| 2 | RXD | 原下位主控 TXD |
| 3 | TXD | 原下位主控 RXD |
| 5 | Signal GND | 原下位主控通信地 |
| 其他 | 不使用 | 不新增连接 |

双向监听器必须只接收：

| 监听通道 | 监听输入 | 数据方向 |
|---|---|---|
| SNIFFER-A RX | 原 PC DB9 pin 3 | Windows PC → 主控 |
| SNIFFER-B RX | 原 PC DB9 pin 2 | 主控 → Windows PC |
| 两通道 SGND | 原 PC DB9 pin 5 | 信号参考 |
| 两通道 TX | 悬空并绝缘 | 禁止接入原线路 |

## 现场采集

车辆断电后插入直通分线器，保持 Windows PC 与原主控的主通道不变。恢复供电并确认
AGV.exe 正常后：

```bash
ssh jetson-nano
agvctl preflight
```

只选择新插入且不包含 `LONGSUNG`、`Modem` 的 `/dev/serial/by-id/...`：

```bash
agvctl capture /dev/serial/by-id/SNIFFER_A \
  /dev/serial/by-id/SNIFFER_B idle 30
agvctl prepare idle
```

`prepare` 必须同时发现 CRC 有效的 24 字节命令和 70 字节反馈，并确认空闲基线的
`move_raw`、`lift_raw` 接近零。

## 切换控制器

1. 车辆断电；
2. 将原 COM1 整根线缆从 Windows PC 拔下；
3. 直接插到 Jetson 的最终隔离 USB-RS232 DTE 适配器；
4. 原下位主控端不作任何改线；
5. 上电后运行 `agvctl preflight`，记下最终适配器的 `/dev/serial/by-id/...`。

先只读验证：

```bash
agvctl monitor /dev/serial/by-id/VEHICLE_RS232
```

车辆架空、测试区清空并有人守急停后，重放空闲基线：

```bash
agvctl idle /dev/serial/by-id/VEHICLE_RS232 idle
```

稳定一分钟且车辆无非预期动作后，依次测试：

```bash
# 只转向
agvctl control /dev/serial/by-id/VEHICLE_RS232 idle 0 3 1

# 低速两个方向
agvctl control /dev/serial/by-id/VEHICLE_RS232 idle 0.03 0 1
agvctl control /dev/serial/by-id/VEHICLE_RS232 idle -0.03 0 1
```

首次必须在驱动轮架空状态确认速度和舵角正负方向。

## 停止条件

- 监听器任一 TX 误接原线路；
- 实测并非 RS-232 电平；
- 插入分线器后原 Windows 系统异常；
- 抓包中没有同时出现有效 24/70 字节帧；
- 空闲帧行走或举升值不接近零；
- Linux 只读阶段反馈不稳定；
- 空闲重放产生任何非预期动作；
- 急停、断通信或进程退出不能使车辆进入安全状态。
