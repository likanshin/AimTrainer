# AimTrainer - FPS瞄准训练器

一款基于Unity开发的FPS瞄准训练工具，帮助玩家提升射击精准度与反应速度。支持多难度配置、自定义音效包，并与《无畏契约》(Valorant)灵敏度标准对齐，实现训练成果无缝迁移。

---

## 功能特性

### 核心玩法
- **精准瞄准训练**：单目标生成机制，确保每次只出现一个球体，强化专注力
- **连击系统**：连续命中可获得分数加成，最高支持15连击
- **实时数据反馈**：游戏内显示分数、连击、命中率、剩余时间

### 多难度体系
| 难度 | 球体存在时间 | 生成间隔 | 移动 | 球体大小 |
|------|-------------|---------|------|---------|
| 简单 | 3秒 | 0.5秒 | 无 | 大 |
| 普通 | 1.5秒 | 0.3秒 | 无 | 中 |
| 困难 | 0.5秒 | 0.15秒 | 有 | 小 |
| 地狱 | 2秒 | 1秒 | 有（快速） | 极小 |

### 音效系统
- **4套音效包**：Chaos / Gaia / Champion_21/ CS，可在开始界面自由切换
- **5级连击音效**：根据连击次数播放对应等级的击杀音效
- **音量独立控制**：主音量与音效音量分别可调

### 灵敏度系统
- **Valorant标准对齐**：采用Yaw=0.122的灵敏度换算系数
- **数值1:1映射**：在Valorant中使用的灵敏度数值可直接在本游戏中使用
- **范围0.1-5.0**：覆盖主流FPS玩家的灵敏度需求

---

## 技术架构

```
├── Core/           # 核心系统
│   ├── GameManager      # 游戏状态机（Menu/Playing/Paused/GameOver）
│   └── GameInitializer  # 系统初始化入口
├── Player/         # 玩家控制
│   ├── FPSController      # 第一人称视角与鼠标灵敏度
│   └── ShootingController # 射线检测射击与连击逻辑
├── Target/         # 目标系统
│   ├── TargetSpawner      # 球体生成与生命周期管理
│   └── TargetBall         # 球体行为与超时销毁
├── Data/           # 数据管理
│   ├── DifficultyConfig   # ScriptableObject难度配置
│   ├── GameTimer          # 倒计时计时器
│   └── ScoreManager       # 分数与命中率计算
├── Audio/          # 音频系统
│   ├── AudioManager       # 音效播放与音效包管理
│   └── SoundGenerator     # 程序化音效生成（兜底方案）
├── UI/             # 界面系统
│   ├── UIManager          # 面板管理与设置回调
│   └── CrosshairUI        # 准星渲染
└── Effects/        # 视觉反馈
    └── HitEffect          # 命中粒子效果
```

### 架构亮点
- **事件驱动**：模块间通过C#事件解耦，降低依赖
- **数据驱动**：难度配置外置为`.asset`文件，无需改代码即可调整参数
- **单例模式**：核心管理器采用单例，确保全局唯一访问点
- **ScriptableObject**：利用Unity原生数据容器实现配置化管理

---

## 快速开始

### 环境要求
- Unity 2022 或更高版本
- 支持 Windows 平台

### 运行项目
1. 克隆或下载本项目
2. 使用Unity Hub打开项目根目录
3. 打开 `Assets/Scenes/newscene.scene`
4. 点击Play按钮即可运行

### 构建发布
1. `File → Build Settings`
2. 选择 **PC, Mac & Linux Standalone**
3. 点击 **Build** 生成可执行文件

---

## 配置说明

### 添加新难度
1. 在 `Assets/Resources/` 下创建新的 `.asset` 文件
2. 继承 `DifficultyConfig` ScriptableObject
3. 在Unity Inspector中配置参数

### 添加新音效包
1. 将音效文件放入 `Assets/Audio/` 下的新文件夹
2. 在Hierarchy中找到AudioManager
3. 在Inspector的 **Combo Sound Packs** 列表中新增元素
4. 设置Pack Name并拖入对应的Kill 1~5音效

### 调整灵敏度
- 在游戏内按ESC打开暂停菜单 → Settings → 拖动Sensitivity滑块
- 数值与Valorant保持一致，直接输入相同数值即可

---

## 项目结构

```
AimTrainer/
├── Assets/
│   ├── Audio/              # 音效资源
│   ├── Fonts/              # 字体文件
│   ├── Prefabs/            # 预制体
│   ├── Resources/          # 难度配置文件
│   ├── Scenes/             # 场景文件
│   ├── Scripts/            # C#脚本
│   └── TextMesh Pro/       # 文本渲染插件
├── Library/                # Unity自动生成
├── 1.0/                    # 已构建版本
└── AimTrainer.sln          # Visual Studio解决方案
```

---

## 开发说明

### 代码规范
- 使用Pascal命名法（类名、方法名、属性名）
- 私有字段使用camelCase
- 公共属性使用Property封装
- 所有Manager类采用单例模式

### 扩展方向
- [ ] 添加更多音效包
- [ ] 支持自定义准星样式
- [ ] 添加排行榜功能
- [ ] 支持更多FPS游戏灵敏度标准（CS2、Apex等）
- [ ] 添加训练数据统计与趋势分析

---

## 技术栈

- **引擎**：Unity 2022
- **语言**：C#
- **UI框架**：Unity UI + TextMeshPro
- **架构模式**：事件驱动 + 单例 + 数据驱动

---

## 许可

本项目仅供学习与参考使用。音效资源版权归属原作者所有。
