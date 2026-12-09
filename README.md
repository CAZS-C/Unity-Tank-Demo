# Unity 3D 俯视角坦克射击 Demo

一个基于 Unity 的 3D 俯视角坦克射击 Demo，包含玩家/怪物 AI、武器系统、UGUI 界面、双层缓动血条、死亡溶解特效与本地存档。

## 技术点

- **继承与多态**：抽象基类 `TankBaseObj` 统一受伤、死亡、开火流程，`PlayerObj` / `MonsterObject` 复用逻辑
- **武器系统**：多发射点、角度散射、枪口火焰、DOTween 炮管回弹
- **Shader**：`DissolveEffect` 实现坦克死亡溶解（clip 裁剪 + 噪声扰动 + 边缘发光）
- **UGUI**：战斗 HUD、设置、失败、退出面板；泛型单例统一面板层级与 Canvas 排序；双层缓动血条实现「立即扣血 + 延迟追赶」
- **数据持久化**：基于反射封装 `PlayerPrefs` 工具，支持 `List` / `Dictionary` 递归存取，int 加密
- **场景与流程**：以 `GameScene` 为唯一入口，包含暂停、失败、重开与退出流程；设置面板打开时暂停游戏

> UI 演进：早期版本使用 IMGUI（`OnGUI`）+ 自研 `CustomGUI` 控件搭建开始菜单。后续统一为 UGUI 后，`BeginScene` 与 `CustomGUI` 已移除，战斗、设置、失败与退出面板全部由 UGUI 承载；旧实现可在 git 历史中查看。

## 环境

- Unity **2021.3.34f1c1**
- 渲染管线：Built-in

## 运行

1. 用 Unity 2021.3.34f1c1 打开项目
2. 打开 `Assets/Scenes/GameScene.unity`
3. 点击 Play

## 截图

![GameScene HUD](Assets/Screenshots/gamescene_hud.png)
![GameScene Settings](Assets/Screenshots/gamescene_settings.png)

## 项目结构说明

### 核心模块

| 路径 | 职责 | 关键类型 |
|---|---|---|
| `Scripts/实践小项目/Game/GameScene/Object` | 战斗单位：受伤、死亡、开火的公共流程 | `TankBaseObj`（抽象基类）、`PlayerObj`、`MonsterObject`、`MonsterTower` |
| `.../Game/GameScene/weapon` | 武器与子弹：射速、散射、多发射点 | `WeaponObj`、`BulletObj` |
| `.../Game/GameScene/Effect` | 死亡溶解表现 | `DissolveEffect` |
| `.../Game/GameScene/UI` | 战斗 HUD、设置、失败、退出面板 | `BasePanel<T>`、`GamePanel`、`SettingPanel`、`LosePanel`、`QuitPanel` |
| `.../Game/GameScene/Audio` | 背景音乐与音量同步 | `BKMusic` |
| `.../Game/Data` | 游戏数据与音乐配置 | `GameDataMgr`、`MusicData` |
| `Scripts/PlayerPrefsDataMgr` | 本地存档：反射递归读写 `List` / `Dictionary`，int 加密 | `PlayerPrefsDataMgr` |
| `Assets/Shaders` | 坦克溶解 Shader | `DissolveTank.shader` |
| `Assets/VFX` | 枪口火焰粒子 | `MuzzleFlash.vfx` |

### 场景流程

```
GameScene（战斗）
        ├─ PlayerObj + WeaponObj：移动、瞄准、开火
        ├─ MonsterObject / MonsterTower：追击、射击、掉落
        ├─ GamePanel：血量、设置、退出
        ├─ 设置 / 退出确认：Time.timeScale = 0 暂停，关闭后恢复
        └─ 死亡 → DissolveEffect → LosePanel → Try Again / Exit
```

### 设计要点

1. **战斗逻辑集中在基类**：`TankBaseObj` 定义受伤、死亡、开火的模板流程，子类只覆写差异部分，避免玩家和怪物两份重复代码。
2. **UI 与逻辑解耦**：UGUI 面板通过泛型单例 `BasePanel<T>` 管理显示与 Canvas 排序；面板只负责订阅按钮事件，战斗逻辑不直接操作控件。
3. **存档与配置分离**：`PlayerPrefsDataMgr` 负责序列化细节，`GameDataMgr` 只关心游戏数据本身；两者都是纯 C# 对象，不依赖场景生命周期。
4. **表现层可替换**：溶解效果由 Shader 参数驱动，替换材质不影响死亡流程。
5. **技术栈收敛**：移除旧的 IMGUI 菜单与自研控件，减少维护面，最终版本只保留 UGUI 一套 UI 方案。

### 目录总览

```
Assets/
├─ Scripts/
│  ├─ PlayerPrefsDataMgr/         # 反射版本地存档
│  └─ 实践小项目/
│     └─ Game/
│        ├─ GameScene/Object/     # TankBaseObj、Player、Monster
│        ├─ GameScene/weapon/     # Weapon、Bullet
│        ├─ GameScene/Effect/     # 溶解特效
│        ├─ GameScene/UI/         # 战斗、设置、失败、退出面板
│        ├─ GameScene/Audio/      # 背景音乐
│        └─ Data/                 # 游戏数据与音乐数据
├─ Scenes/                        # GameScene
├─ Prefabs/
├─ Model/                         # 模型与贴图源文件（含 PSD）
└─ Screenshots/
```
