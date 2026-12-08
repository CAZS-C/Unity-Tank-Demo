# Unity 3D 俯视角坦克射击 Demo

一个基于 Unity 的 3D 俯视角坦克射击 Demo，包含玩家/怪物 AI、武器系统、UGUI 界面、双层缓动血条、死亡溶解特效与本地存档。

## 技术点

- **继承与多态**：抽象基类 `TankBaseObj` 统一受伤、死亡、开火流程，`PlayerObj` / `MonsterObject` 复用逻辑
- **武器系统**：多发射点、角度散射、枪口火焰、DOTween 炮管回弹
- **Shader**：`DissolveEffect` 实现坦克死亡溶解（clip 裁剪 + 噪声扰动 + 边缘发光）
- **自定义 UI 框架**：`CustomGUI` 控件体系（Button / Label / Slider / Toggle / Input / Texture），通过 C# 事件暴露交互
- **UGUI**：面板层级由泛型单例管理，双层缓动血条实现「立即扣血 + 延迟追赶」
- **数据持久化**：基于反射封装 `PlayerPrefs` 工具，支持 `List` / `Dictionary` 递归存取，int 加密
- **场景与流程**：`BeginScene`（开始/设置）→ `GameScene`（战斗），含暂停、失败、退出面板

## 环境

- Unity **2021.3.34f1c1**
- 渲染管线：Built-in

## 运行

1. 用 Unity 2021.3.34f1c1 打开项目
2. 打开 `Assets/Scenes/BeginScene.unity`
3. 点击 Play

## 截图

![GamePanel](Assets/Screenshots/ugui_verify_gamepanel.png)
![HPSlider](Assets/Screenshots/ugui_hp_slider.png)

## 项目结构说明

### 核心模块

| 路径 | 职责 | 关键类型 |
|---|---|---|
| `Scripts/实践小项目/Game/GameScene/Object` | 战斗单位：受伤、死亡、开火的公共流程 | `TankBaseObj`（抽象基类）、`PlayerObj`、`MonsterObject`、`MonsterTower` |
| `.../Game/GameScene/weapon` | 武器与子弹：射速、散射、多发射点 | `WeaponObj`、`BulletObj` |
| `.../Game/GameScene/Effect` | 死亡溶解表现 | `DissolveEffect` |
| `.../Game/GameScene/UI` | 战斗内界面：血量、失败、退出 | `GamePanel`、`LosePanel`、`QuitPanel` |
| `.../Game/BeginScene` | 开始界面与设置 | `BeginPanel`、`SettingPanel`、`BasePanel`、`BKMusic` |
| `.../Game/Data` | 游戏数据与音乐配置 | `GameDataMgr`、`MusicData` |
| `Scripts/PlayerPrefsDataMgr` | 本地存档：反射递归读写 `List` / `Dictionary`，int 加密 | `PlayerPrefsDataMgr` |
| `Scripts/实践小项目/CustomGUI` | 自研 UI 控件框架，用 C# 事件解耦逻辑与表现 | `CustomGUIControl` 基类 + Button / Label / Slider / Toggle / Input / Texture |
| `Assets/Shaders` | 坦克溶解 Shader | `DissolveTank.shader` |
| `Assets/VFX` | 枪口火焰粒子 | `MuzzleFlash.vfx` |

### 场景流程

```
BeginScene（开始 / 设置 / 音效）
        │  开始游戏
        ▼
GameScene（战斗）
        ├─ PlayerObj + WeaponObj：移动、瞄准、开火
        ├─ MonsterObject / MonsterTower：追击、射击、掉落
        ├─ GamePanel：血量、分数、暂停
        └─ 死亡 → DissolveEffect → LosePanel
```

### 设计要点

1. **战斗逻辑集中在基类**：`TankBaseObj` 定义受伤、死亡、开火的模板流程，子类只覆写差异部分，避免玩家和怪物两份重复代码。
2. **UI 与逻辑解耦**：`CustomGUI` 通过 C# 事件把点击、拖拽、数值变化暴露给业务层，面板只负责订阅。
3. **存档与配置分离**：`PlayerPrefsDataMgr` 负责序列化细节，`GameDataMgr` 只关心游戏数据本身。
4. **表现层可替换**：溶解效果由 Shader 参数驱动，替换材质不影响死亡流程。

### 目录总览

```
Assets/
├─ Scripts/
│  ├─ PlayerPrefsDataMgr/         # 反射版本地存档
│  └─ 实践小项目/
│     ├─ CustomGUI/               # 自研 UI 控件框架
│     └─ Game/
│        ├─ BeginScene/           # 开始界面、设置
│        ├─ GameScene/Object/     # TankBaseObj、Player、Monster
│        ├─ GameScene/weapon/     # Weapon、Bullet
│        ├─ GameScene/Effect/     # 溶解特效
│        ├─ GameScene/UI/         # 战斗、失败、退出面板
│        └─ Data/                 # 游戏数据与音乐数据
├─ Scenes/                        # BeginScene / GameScene
├─ Prefabs/
├─ Model/                         # 模型与贴图源文件（含 PSD）
└─ Screenshots/
```
