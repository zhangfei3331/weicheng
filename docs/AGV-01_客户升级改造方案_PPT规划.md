# AGV-01 无人叉车两阶段升级改造方案（客户介绍 PPT 规划与 Agent 执行文档）

> **受众定位**：非技术背景业务/管理层客户  
> **核心目标**：用 4 页极简、直观、视觉化的 PPT，清晰讲透“两阶段分别做什么工作、带来什么实际业务价值、如何保障现场安全不停产”  
> **使用方式**：本文档可直接作为提示词/输入源，交由具备 PPT 生成或绘图能力的其他 Agent 一键制作 `.pptx` 演示文稿；配套 3 张无字高清概念配图已同步生成于 `docs/proposal_assets/` 目录，可直接插图并叠加清晰中文标题。

---

## 一、全局视觉与排版规范（供 PPT Agent 统一遵循）

- **画幅比例**：16:9 宽屏（`1920×1080`）
- **配色体系**：
  - 主色（深科技蓝）：`#0F2942`（标题、核心卡片边框、图标主色）
  - 强调色（激光亮青）：`#00A8E8`（阶段一标签、高亮数据/关键词、连接箭头）
  - 进阶色（安全活力橙）：`#FF6B00`（阶段二标签、安全保障徽章、重点强调）
  - 背景色（极简浅灰白）：`#F5F7FA`（主背景，卡片采用纯白 `#FFFFFF` + 轻微阴影）
  - 正文色：`#2C3E50`（主文案）、`#64748B`（辅助说明）
- **字体建议**：微软雅黑 / 思源黑体（标题 Bold 28–36pt，核心结论 18–20pt，要点正文 14–16pt）
- **极简原则**：每页严格控制在 **1 句核心结论 + 2–3 条短要点 + 1 张主视觉图**，避免底层技术术语，突出“工作内容”与“业务效果”。

---

## 二、4 页 PPT 逐页内容规划

### P1：老车焕新 · 两阶段平滑升级总览

- **页面标题**：现有叉车智能化升级方案：两步走，迈向 3D 无人搬运
- **核心结论（副标题）**：保留原车底盘与安全系统，“换脑不换手脚”，分阶段低风险升级，先扩域降本、再实现 3D 自主装卸。
- **页面布局**：上方标题与核心结论（占 20%）；中部大图展示两阶段演进主视觉图（占 50%）；下方三列卡片横向对应“原车现状 → 阶段一 → 阶段二”（占 30%）。
- **精简文案**：
  - **改造起点（现有车辆）**：保留原车机械车体、驱动电控与安全刹车系统，复用既有托盘识别能力。
  - **阶段一（扩域降本）**：更换控制主板 + 加装 1 颗 3D 激光雷达 + 升级调度系统 → 摆脱贴码限制，实现大范围自由运行、大幅降低部署成本。
  - **阶段二（3D 进阶）**：加装 ToF 相机 + 两侧激光雷达 → 具备立体拆码垛、车厢感知与车厢内自动装卸能力。
- **配图文件**：`docs/proposal_assets/01_two_stage_overview.png`（三段式演进无字图，PPT 可在三段正上方分别叠加浅底胶囊标签：`原车基础` / `阶段一 · 广域导航与调度升级` / `阶段二 · 3D 拆码垛与车厢装卸`）
- **讲者口播提示**（约 45 秒）：这套方案的核心思路是“不换车、分两步”。第一阶段先解决老车主板老化、跑不远、前期部署麻烦的问题，快速见效；第二阶段再给车辆装上 3D 慧眼，解决立体拆码垛和货车车厢自动装卸这两大高价值难题。

---

### P2：阶段一 · 核心升级、大范围运行与调度升级

- **页面标题**：阶段一：换新大脑 + 3D 激光定位 + 调度系统全面升级
- **核心结论（副标题）**：升级核心控制与广域定位能力，彻底摆脱天花板贴码束缚，让车辆跑得更广、部署更快、调度更顺畅。
- **页面布局**：左图右文（左侧 58% 放阶段一叉车 3D 激光扫描配图；右侧 42% 上下分两块——上半部“改造工作内容”3 条，下半部“带来核心价值”3 枚高亮指标标签）。
- **精简文案**：
  - **本阶段工作内容**：
    1. **替换控制主板**：更换新一代工业控制主机，解决原主板老化与扩展受限问题。
    2. **加装 3D 激光雷达**：在门架下方吊装 1 颗 3D 激光雷达，升级车辆建图与自主定位方式（原托盘识别功能保持不变）。
    3. **升级调度与控制模块**：同步升级上层调度对接、路径规划与状态监控模块。
  - **预期业务价值**：
    - **更大运动范围**：3D 激光自主感知环境特征，不再受限于局部贴码区域。
    - **更低部署成本**：无需在屋顶大面积粘贴和维护定位码，前期实施与后期扩线更省心。
    - **更强调度协同**：对接新一代调度系统，支持多车统一派单与稳定运行。
- **配图文件**：`docs/proposal_assets/02_stage1_lidar_nav.png`（PPT 可在图中用简洁引线标注 3 处：`① 门架下方 3D 激光雷达`、`② 车内新一代控制主板`、`③ 保留原托盘识别与安全回路`）
- **讲者口播提示**（约 1 分钟）：阶段一重点做三件事：换主板、加一颗门架下方的 3D 激光雷达、升级调度系统，同时把原车好用的托盘识别保留下来。最直观的好处是以后扩充路线不用再去屋顶贴码维护，车子能在更大场地里自由运行，前期部署成本直接降下来。

---

### P3：阶段二 · 全向 3D 感知、立体拆码垛与车厢自动装卸

- **页面标题**：阶段二：加装 3D 感知套件，实现立体拆码垛与车厢装卸
- **核心结论（副标题）**：通过 ToF 相机与两侧激光雷达构建全向 3D 感知，赋予叉车真正的立体识别与自主决策能力。
- **页面布局**：上方横条展示“本阶段新增工作内容”（占 22%）；中部大图展示双场景分屏配图（占 56%）；下方左右两张能力卡片精准对应左/右场景（占 22%）。
- **精简文案**：
  - **本阶段工作内容**：
    - **加装 ToF 3D 相机 + 车身两侧激光雷达**：形成前、侧、立体全向感知覆盖，全面升级 3D 感知与作业决策能力。
  - **左场景 · 立体拆码垛**：精准识别多层货垛的立体位置与姿态，自动完成高层取货、精准码放与拆垛作业。
  - **右场景 · 车厢感知与自动装卸**：实时感知货车车厢内部轮廓与货物摆放，预期实现叉车自主进出车厢完成装卸货。
- **配图文件**：`docs/proposal_assets/03_stage2_3d_boxcar_stack.png`（PPT 可在左图左上角叠加橙色角标 `场景 1：立体拆码垛`，右图左上角叠加青色角标 `场景 2：车厢内自动装卸`）
- **讲者口播提示**（约 1 分钟）：等阶段一稳定跑起来后，阶段二直接在同一套系统上做加法——增加 ToF 相机和两侧激光雷达。这样叉车就不再只是“平地搬运”，而是真正看懂三维空间，能自动完成立体拆码垛，还能看清货车车厢内部结构，向车厢内全自动装卸货演进。

---

### P4：改造保障与分步落地方式

- **页面标题**：安全可靠、分步落地：零改线升级，保障现场生产不停线
- **核心结论（副标题）**：全部改造遵循“不破坏原车安全、随时可一键回退、先验证再进阶”的原则，将现场风险降至最低。
- **页面布局**：无复杂照片，采用**清爽矢量商务版式**——上半部 3 张“核心安全保障”图标卡片（盾牌 / 插头 / 阶梯图标），下半部 1 条横向 4 步实施流程条。
- **精简文案**：
  - **三大安全与无风险保障**：
    1. **原车安全全保留**：不改动原车底盘线束，原有急停按钮、安全防撞边、电磁抱闸与避障刹车回路 100% 保留。
    2. **热备无损回退**：原控制主板保留作为热备，仅通过接口插拔切换，必要时可快速恢复原系统运行。
    3. **配置化平滑扩展**：两阶段共用同一套软件底座，通过配置逐步开启新传感器与新功能，避免重复推倒重来。
  - **四步推进节奏**：
    `① 阶段一装机与安全验证` → `② 广域导航与调度上线运行` → `③ 阶段二加装 3D 感知套件` → `④ 拆码垛与车厢装卸试运行`
- **讲者口播提示**（约 45 秒）：最后请放心现场安全和停产风险——我们不动原车线束和安全刹车回路，旧主板也留作热备随时可切回；先用阶段一稳定跑通日常搬运和调度，再无缝叠加阶段二的 3D 拆码垛和车厢装卸功能，整个升级过程可控、可逆、风险极低。

---

## 三、下游 PPT / 绘图 Agent 直接执行指令包

### 1. PPT Agent 结构化大纲（JSON）

将以下 JSON 直接传给具备 `.pptx` 生成能力的 Agent 即可自动排版生成 4 页演示文稿：

```json
{
  "deck_title": "AGV-01 无人叉车两阶段升级改造方案",
  "aspect_ratio": "16:9",
  "theme": {
    "background": "#F5F7FA",
    "primary": "#0F2942",
    "accent_stage1": "#00A8E8",
    "accent_stage2": "#FF6B00",
    "text_dark": "#2C3E50",
    "text_muted": "#64748B",
    "font_family": "Microsoft YaHei"
  },
  "slides": [
    {
      "page": 1,
      "layout": "title_hero_image_3cards",
      "title": "现有叉车智能化升级方案：两步走，迈向 3D 无人搬运",
      "subtitle": "保留原车底盘与安全系统，“换脑不换手脚”，分阶段低风险升级，先扩域降本、再实现 3D 自主装卸",
      "image": "docs/proposal_assets/01_two_stage_overview.png",
      "image_overlays": ["原车基础", "阶段一 · 广域导航与调度升级", "阶段二 · 3D 拆码垛与车厢装卸"],
      "cards": [
        {"tag": "现有基础", "text": "保留原车车体、电控与安全刹车回路，复用原有托盘识别能力"},
        {"tag": "阶段一", "text": "换控制主板 + 1 颗 3D 激光雷达 + 调度升级 → 大范围运行、降部署成本"},
        {"tag": "阶段二", "text": "加装 ToF 相机 + 两侧激光雷达 → 立体拆码垛、车厢感知与车厢内自动装卸"}
      ]
    },
    {
      "page": 2,
      "layout": "left_image_right_points",
      "title": "阶段一：换新大脑 + 3D 激光定位 + 调度系统全面升级",
      "subtitle": "告别天花板贴码束缚，实现更大范围自主运行，显著降低前期部署与后期扩线成本",
      "image": "docs/proposal_assets/02_stage1_lidar_nav.png",
      "sections": [
        {
          "heading": "本阶段改造工作内容",
          "bullets": [
            "替换老旧控制主板为新一代工业控制主机",
            "门架下方吊装 1 颗 3D 激光雷达，升级自主建图与定位（原托盘识别不变）",
            "同步升级调度系统与车辆控制模块"
          ]
        },
        {
          "heading": "核心业务价值",
          "badges": [
            "更大运动范围：3D 激光广域定位，不受贴码区域限制",
            "更低部署成本：免屋顶贴码施工与日常维护，扩线灵活",
            "更强调度协同：接入新一代调度系统，多车运行更稳定"
          ]
        }
      ]
    },
    {
      "page": 3,
      "layout": "top_bar_center_split_image_2cards",
      "title": "阶段二：加装 3D 感知套件，实现立体拆码垛与车厢装卸",
      "subtitle": "增加 ToF 相机与两侧激光雷达，赋予叉车真正的 3D 感知与自主决策能力",
      "top_banner": "本阶段工作内容：加装 ToF 3D 相机 + 车身两侧激光雷达，升级全向 3D 环境感知与作业决策能力",
      "image": "docs/proposal_assets/03_stage2_3d_boxcar_stack.png",
      "cards": [
        {"tag": "场景 1 · 立体拆码垛", "text": "精准识别多层货垛三维位姿，自动完成高层取放与立体拆码垛作业"},
        {"tag": "场景 2 · 车厢内自动装卸", "text": "智能感知货车车厢内部结构与货物状态，预期实现自主进厢装卸货"}
      ]
    },
    {
      "page": 4,
      "layout": "3_pillars_plus_4step_flow",
      "title": "安全可靠、分步落地：零改线升级，保障现场生产不停线",
      "subtitle": "不破坏原车安全、随时可无损回退、同一底座平滑叠加，确保项目低风险推进",
      "pillars": [
        {"icon": "shield", "title": "原车安全全保留", "text": "不动原车线束，原有急停、防撞触边、电磁抱闸与避障安全回路完整保留"},
        {"icon": "swap", "title": "热备无损回退", "text": "原控制主板保留作热备，插拔切换即可恢复原系统运行，不影响日常生产"},
        {"icon": "layers", "title": "配置化平滑演进", "text": "两阶段共用同一软件平台，按阶段通过配置启用新传感器与新能力"}
      ],
      "flow_steps": [
        "1. 阶段一装机与安全验证",
        "2. 广域导航与调度上线",
        "3. 阶段二加装 3D 感知套件",
        "4. 拆码垛与车厢装卸试运行"
      ]
    }
  ]
}
```

### 2. 绘图 Agent 配图 Prompt 备份（如需重新出图或微调风格）

| 文件名 | 对应页码 | 尺寸 | 英文生图 Prompt（统一风格，严格无字） |
|---|---|---|---|
| `01_two_stage_overview.png` | P1 | 16:9 | `Isometric 3D corporate tech-brochure illustration on clean light background (#F5F7FA), 3-step horizontal progression of a yellow-and-navy counterbalanced forklift: left small legacy zone with ceiling markers; middle upgraded with mast-suspended cyan 3D LiDAR emitting wide 360-degree scan rings across an open warehouse; right upgraded with cyan side LiDARs and front 3D ToF camera scanning stacked pallets and truck boxcar interior. Deep navy #0F2942, cyan #00A8E8, orange #FF6B00. No text, no letters, no numbers.` |
| `02_stage1_lidar_nav.png` | P2 | 16:9 | `Crisp 3/4 isometric 3D corporate render of a yellow-and-navy autonomous counterbalanced forklift driving in a wide bright modern warehouse with a clean marker-free ceiling. Compact 3D LiDAR suspended under front mast emitting bright cyan (#00A8E8) 360-degree laser scanning dome across aisles, subtle orange (#FF6B00) glow on rear pallet sensor. Clean #F5F7FA atmosphere, minimalist, no text, no labels.` |
| `03_stage2_3d_boxcar_stack.png` | P3 | 16:9 | `Clean two-panel side-by-side isometric 3D corporate illustration on light #F5F7FA background. Left: autonomous counterbalanced forklift with mast 3D LiDAR, side LiDARs, and front 3D ToF camera scanning multi-tier stacked pallets with cyan/orange 3D bounding boxes for automated stacking. Right: same forklift perceiving open truck boxcar interior with cyan 3D mesh and driving in for automated truck loading/unloading. Deep navy #0F2942, cyan #00A8E8, orange #FF6B00. No text, no watermarks.` |
