# Hera AGV-01 / N150 接力记录

更新于 2026-12-17，Asia/Shanghai。此文供新 agent 直接恢复任务。

## 执行中的最新记录

**2026-12-17 21:48 更新：本轮 N150 构建及两项 ROS 节点验证已完成。** 以下旧的“尚未构建”描述为早期快照，以本段为准。

- 12 包构建通过，实际耗时 14m19.710s，11 个安装目标及动态库检查通过。日志 `logs/build-1797496073.log`。
- monitor 伪串口测试通过，包括命令回调、拆粘包、CRC、跳号、重复帧超时、拔线重连与零发送。日志 `logs/pty-1797497724.log`。
- TF 首次失败是测试容器非 root 用户无法对 root 所有的 /star tmpfs 执行 copytree 元数据更新。已将 validate.sh 的 /star 挂载改为 `mode=1777,uid=1000,gid=1000`，匹配 noa UID/GID。重跑通过，未标定不发 TF，合成标定只发布固定 MID-360 TF。日志 `logs/tf-1797515280.log`。
- `logs/continuation.log` 保留首次 TF 失败，不能仅依据该旧文件判断最新状态。自动后续脚本已结束，没有等待中的构建。
- 验证结束时 ws 占用 279 MiB，可用内存约 5.7 GiB，CPU 温度 34°C。这是结束时快照，没有记录编译峰值和全栈运行性能。
- 下一步继续完整栈模拟运行、定位真实数据、传感器连接与健康时效验证。实际 MCU/MID/SICK 和现场任务仍未验收。active/replay_idle 拒绝使能测试目前仅开发机完成，N150 只跑了默认 monitor。

用户已要求当前 agent 继续具体执行并持续记录。已重新确认 Docker 29.1.3 和验证脚本，启动了 `ssh noa-n150 'cd /home/noa/hera-verify.viFJGTeL && bash validate.sh build 2'`。本地工具会话 ID 为 95046。当前先校验并导入镜像，随后构建。远端日志预计位于 `logs/build-*.log`，最终状态尚未确认。接力时先检查会话或远端容器、进程和日志，不要重复启动构建。

## 当前目标与第一步

用户要求依据 `docs/HERA_AGV01_N150_MID360_TASK_PLAN.md` 改造已有叉车，现已拿到 N150，要求通过 `ssh noa-n150` 开始真机验证。最新请求为整理接力文档。

**下一步可直接进行 N150 容器构建。** 文档写入前已确认 Docker 29.1.3 可用，用户 noa 已加入 docker 组，当前无运行容器。此前缺少 Docker 的阻塞已解除。镜像传输完成并通过 gzip 完整性检查，尚未导入镜像、尚未在 N150 编译 ROS 栈。

```bash
ssh noa-n150
cd /home/noa/hera-verify.viFJGTeL
sha256sum -c image.sha256
sha256sum -c hera.sha256
bash validate.sh build 2
# 构建成功后，分别创建隔离容器运行以下测试
bash validate.sh pty
bash validate.sh tf
```

先审阅 `validate.sh`。脚本将导入已传输镜像，在独立 ws 目录构建，再检查安装产物。首次执行应持续观察日志、内存、温度和 OOM，必要时将编译任务数改为 1。建议使用持久终端保留长构建，不要因 SSH 中断误判编译结果。

## 仓库与未提交改动

- 任务书及旧车资料仓库 `/home/fred/Code/weicheng/robot`。
- 实施仓库 `/home/fred/Code/github/hera`。
- 分支 `feat/agv01-n150-mid360`，从 `feat/agv01-n150` 的 `7650970` 创建。
- 本轮代码和文档仍在工作树，未提交、未推送。保留全部改动，接手先执行 `git status -sb`、`git diff`。
- 读取 Hera 根 `AGENTS.md` 和涉及模块的 `AGENTS.md`。构建与 ROS 运行按仓库约定在容器中执行。
- Hera 根目录已有任务书副本。详细进展见 Hera 的 `docs/agv01/IMPLEMENTATION_STATUS.md`、`DECISIONS.md`、`FUNCTION_MATRIX.md`、`PARAMETER_EVIDENCE.md`、`INTERFACES.md`、`SCHEDULER_AND_CONSOLE.md`、`TASK_LIFECYCLE.md`。

## 已实现及开发机证据

|范围|本轮改动与验证|
|---|---|
|CPU 构建|裁剪 CUDA、相机/ToF SDK 和相机消息依赖，关闭 simulation 向 /star 安装旧资源。12 包干净构建通过，9 分 55 秒，11 个 launch 目标及 ldd 检查通过。最终增量构建通过。|
|底盘协议|注册 Release 有效的协议测试与七组抓包回归，CTest 8/8。保留命令保留字节，严格校验 baseline 文本长度与字符。|
|霍尔反馈|去掉历史命令符号二次翻转。连续 MCU 序号才计算差分，重复帧不刷新超时，重连重新建基准。举升跨段跳变被排除。|
|串口|monitor 用只读方式打开，首帧超时、噪声/CRC/拆粘包、重复、跳号、拔线重连测试通过。短写故障分支未做注入测试。|
|运行许可|尚无现场会话授权源，直接配置 active/replay_idle 也强制 monitor，维护复位被拒绝。三个模式在开发机伪终端均零发送。主动控制尚不可用。|
|规划|AGV-01 独立枚举，未知车型报错，保留场景 0.3 m/s 限速，修正旧 use_low_speed 覆盖为 1.4 m/s 的问题。跳过 AGV-01 启动抬叉目标。车型 2 项、轮控 4 项、速度规划 1 项通过。|
|定位与 TF|AGV-01 只加载需要的外参。未标定不发布 TF，合成 30° 标定只发布固定 base_link → centor_livox_frame，无需货叉反馈。实际标定未完成。|
|启动配置|检查车型、布尔开关、显式调度模式、地图文件存在、外参标定标记、零初始位姿等。TimerAction 仍未替换为完整就绪状态机。|

开发机镜像 `star-core:x86_64`，本地镜像 ID
`sha256:82a75c65e91069f32c70353a44522ff4af5d237f4ff5329527a96f02b7aa4f91`。
Ubuntu 22.04.5 / ROS 2 Humble。SDK 指纹记录在 `tools/ci/agv01_livox.sha256`，SDK 源提交和现场固件未确认。

## N150 真机现状

|项目|实测|
|---|---|
|登录|`ssh noa-n150`，用户 noa，主机 Noa-N150|
|硬件|Intel N150，4 核，7.5 GiB RAM，7.6 GiB swap，119.2 GiB NXM-128 2242 NVMe|
|系统|Ubuntu 24.04.4，内核 6.17.0-14-generic，x86_64|
|磁盘|根分区约 44 GiB，/home 独立约 65 GiB，初查空闲分别约 34/61 GiB|
|网络|双 Intel I226-V，enp3s0 为 192.168.1.6/24、协商 2500 Mb/s，enp4s0 down，另有 AX210 与 Tailscale|
|设备|初查无 /dev/serial/by-id、ttyUSB、ttyACM；存在 ttyS*，不能据此认定已连接 MCU。未访问真实串口。|
|软件|Docker 29.1.3 最新已确认可访问，noa 在 docker 组。无宿主 ROS、编译器、/star。|

sudo 曾要求密码，用户选择在真机执行 Docker 安装命令，现已通过新 SSH 会话确认完成。不要询问或记录密码。无特权 bwrap/unshare 曾因 UID 映射权限失败，无需继续该路线。

## N150 已通过的验证

开发机 Humble 容器编译的静态程序已在 N150 执行，文件校验通过。

- 协议单测通过，车型 2/2 通过，真实抓包 7/7 通过。
- JSONL 与二进制逐字节核对一致。
- 前进连续霍尔 +1456，倒车 -651，空闲 0。举升 MCU 序号 84709 → 90547，跨段原始差分 2283，连续段累计 0。
- 30 批，每批处理七组文件，含进程启动，中位 15.76 ms、最大 17.53 ms。仅为离线解析测量，不能代表实时控制或定位性能。
- N150 上 ROS 构建、ROS 节点、实际雷达、实车通信和现场业务均未验证。

## 文件与日志位置

N150 工作目录 `/home/noa/hera-verify.viFJGTeL`，内含

- `hera/` 当前源码快照，包含所需模块和未提交新增测试，不包含 .git。
- `hera.tar.gz`、`hera.sha256`，SHA-256 为 `7bf24e134b74d5bac3d96fd6d8dfa4959834d9c57fd9b5f99c500c1946c04a06`。
- `humble.tar.gz` 约 2.1 GiB，`image.sha256` 为 `d1ba62f927ec023889c3da889c63580aba23854ade61dba63449e710f47df928`。
- `validate.sh` 为准备好的 build/pty/tf 入口，尚未实际运行。限制容器 3 CPU、5 GiB 内存、内存加 swap 7 GiB，默认 2 个编译任务。断网、只读根、非 root、临时 /star，不挂设备。
- `bin/`、`run.sh`、`cases.txt`、`sources.txt`、`manifest.sha256`、`agv01.json`、`audit_agv01_feedback.py`。
- `captures/` 七组抓包，仅发送了 board_to_pc.bin、pc_to_board.bin、capture.jsonl，**未传 baseline.hex**。后续若测试 active/replay_idle 拒绝使能，测试脚本会需要该文件，须明确仅用于隔离伪终端。
- `results.log` 为真实 N150 测试输出，`hardware.txt` 为硬件记录。构建脚本将在 `logs/` 保存日志，在 `ws/` 保存构建安装产物。

开发机临时文件在 `/tmp/noa-verify`，包含同名测试包与 results.log。临时目录可能清理，优先以远端和仓库为准。之前的 `/tmp/hera-agv01-verify/install` 已不存在。镜像传输会话 93517 已正常退出，当前没有本任务持续运行的构建或传输。

## 后续边界与待办

1. 完成 N150 CPU 构建、安装产物检查、默认 monitor 伪串口与 TF 测试，记录资源和耗时。源码后续变更需重新同步，远端快照不会自动更新。
2. 实现并离线验证现场会话、控制权仲裁、各源新鲜度及故障锁存。当前强制只读是未接入授权源时的实现状态，不能当作已完成主动控制。
3. 主动命令 raw 方向、标定、MCU 制动超时、短写/断联处置仍需补证。真实车辆操作依任务书现场步骤执行。
4. MID-360 实际外参、IMU 单位、时间基准、真实地图、初始化和定位健康待验证。现有 roll=pi 来自模板，不是约 30° 实测标定。
5. SICK 托盘/后向障碍、旧路径参考点、导航和取放业务、充电、CC 调度均未端到端验收。
6. 开发机相邻 `tcs/tcswk` 有 Star TCS 后端及订单前端，运行容器曾存在，尚未连接或改动其数据库。现场默认目标仍是 CC.proto over TCP，不能默认迁移到 MQTT。

用户已授权开发与 N150 验证。未授权自动接管真实车辆、向实车串口发送控制或连接生产调度。默认验证使用隔离模拟设备。最新用户请求仅为整理交接，完成文档后可由下一位 agent 从第一节继续。
