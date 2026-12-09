# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Unity 2021.3.34f1c1 tank combat game. The Chinese folder name `实践小项目` means "Practice Small Project." Product name in Unity Player Settings is `心流迷阵`.

## Build & Development

- Open `Tank.sln` in Rider/Visual Studio, or open the project root in Unity Editor (`H:\Unity\Editor\2021.3.34f1c1\Editor\Unity.exe`)
- C# language version: 9.0, target framework: .NET Standard 2.1 / .NET Framework 4.7.1
- Unity package manager dependencies include TextMeshPro, Timeline, Visual Scripting, and the Test Framework
- There is no CI/CD or automated build pipeline configured

## Architecture

### Scene Flow

`GameScene` is the only gameplay scene and the build entry point. Death shows `LosePanel`; "Try Again" reloads `GameScene` via `SceneManager.LoadScene()`. The early `BeginScene` IMGUI menu and `CustomGUI` framework were removed when the UI was unified on UGUI; the old implementation remains in git history.

### UI System (`Assets/Scripts/实践小项目/Game/GameScene/UI/`)

The final project uses UGUI only: `GamePanel` (HUD), `SettingPanel`, `LosePanel`, `QuitPanel`, with `BasePanel<T>` providing generic singleton and Canvas sorting-order management.

### Gameplay System (`Assets/Scripts/实践小项目/Game/`)

**Tank Hierarchy:**
- **`TankBaseObj`** (abstract) — Base class for all tank entities. Fields: `atk`, `def`, `maxHp`, `hp`, `moveSpeed`, `roundSpeed`, `HeadDofRoundSpeed`, `tankHead` (turret transform), `deadEffect` (explosion prefab). Key methods:
  - `abstract Fire()` — Subclasses define how they shoot.
  - `virtual Wound(TankBaseObj other)` — Damage formula: `dmg = other.atk - this.def`. Destroys GameObject on death, spawns death effect with audio settings from `GameDataMgr`.
  - `virtual Dead()` — Destroys `this.gameObject`, instantiates `deadEffect` prefab.
- **`PlayerObj`** — Player tank. WASD movement (`Input.GetAxis`), mouse-X rotates turret, left-click fires via `weaponNowWeapon.Fire()`. Overrides `Dead()` to set `Time.timeScale = 0` and show `LosePanel`. Overrides `Wound()` to update the HP bar on `GamePanel`.
- **`MonsterObject`** — Roaming enemy. Picks random patrol waypoints from `randomPos[]`, uses `LookAt` + forward translation for movement. Tracks `lookAtTarget` with turret, fires when within `fireDis` range (rate-limited by `fireOffsetTime`). Spawns bullets from multiple `shootPos[]`.
- **`MonsterTower`** — Stationary turret. Fires on a timer from multiple `shootPos[]`.

**Weapons:**
- **`WeaponObj`** — Attached to a tank. Holds a `bullet` prefab, multiple `shootPos[]` transforms, and a `fatherObj` reference (the owning `TankBaseObj`). `Fire()` instantiates bullets and calls `bulletObj.SetFather(fatherObj)` so bullets know who shot them.
- **`BulletObj`** — Moves forward at `moveSpeed`. On `OnTriggerEnter`, checks tag combinations to determine valid hits (player bullets hit monsters, monster bullets hit player). Calls `other.GetComponent<TankBaseObj>().Wound(fatherObj)` on hit, spawns hit effect, destroys self.

**Rewards:**
- **`PropReward`** — Trigger pickup. On player collision, modifies player stats (`atk`, `def`, `maxHp`, `hp`) based on `E_PropType` enum, then self-destructs with an effect.

**Utilities:**
- **`AutoDestroy`** — `Destroy(this.gameObject, time)` in `Start()`. Used for temporary effect objects.
- **`RotateObj`** — Continuously rotates the GameObject. Used for visual decoration on the begin scene.

### UI Panel System (`Assets/Scripts/实践小项目/Game/`)

- **`BasePanel<T>`** — Generic singleton panel base. `Awake()` sets `instance = this as T`. Provides virtual `ShowMe()`/`HideMe()` via `SetActive`; `ShowMe()` also increments the Canvas sorting order so the last opened panel is on top.
- **`SettingPanel`** — Audio settings. Syncs sliders/toggles with `GameDataMgr.musicData`, delegates changes to `GameDataMgr` methods. On show, calls `UpdatePanelInfo()` to refresh from stored data. Opened from `GamePanel` while the game is paused; closing restores `Time.timeScale = 1`.
- **`GamePanel`** — In-game HUD. Shows HP bar (width scaled by `hp/maxHp`), settings button (pauses and shows `SettingPanel`), quit button (pauses and shows `QuitPanel`).
- **`LosePanel`** — Death screen. "Exit Game" quits the application; "Try Again" reloads GameScene. Both restore `Time.timeScale = 1`.
- **`QuitPanel`** — Confirm quit overlay. "Exit Game" quits the application, "Continue"/"Close" hide the panel; `HideMe()` restores `Time.timeScale = 1`.
- **`BKMusic`** — Singleton on the background music GameObject. `Awake()` captures its `AudioSource`, initializes volume/mute from `GameDataMgr`.

### Data & Persistence (`Assets/Scripts/PlayerPrefsDataMgr/` and `Assets/Scripts/实践小项目/Game/Data/`)

- **`PlayerPrefsDataMgr`** — Reflection-based serialization to Unity's `PlayerPrefs`. Saves/loads arbitrary objects by key-name convention: `keyName_TypeName_FieldType_FieldName`. Supports `int` (encrypted with +10 offset), `float`, `string`, `bool` (stored as 0/1 int), `IList` (stores count then indexed values), `IDictionary` (stores count then key-value pairs), and nested custom types (recursive). Single private constructor, accessed via `Instance`.
- **`GameDataMgr`** — Pure C# singleton (not a `MonoBehaviour`). Holds `MusicData`. On construction, loads saved music settings via `PlayerPrefsDataMgr`; applies defaults on first run. Provides `OpenOrCloseBKMusic()`, `OpenOrCloseSound()`, `ChangeBKValue()`, `ChangeSoundValue()` — each saves after modifying.
- **`MusicData`** — Pure data object (no `MonoBehaviour` base). Fields: `isOpenBK`, `isOpenSound`, `bkValue`, `soundValue`, `notFirst`.

### Third-Party Assets

- **`TDSTK/`** — The "Tank Desktop Starter Kit" asset pack. Contains tank models, textures/materials, audio, prefabs, UI assets, shaders (`BlendColorsOverlayTexture.shader`), and standard assets. This is the visual/audio source for tanks and effects in the game.

## Key Patterns & Conventions

- **Singletons**: `GameDataMgr`, `PlayerPrefsDataMgr`, `BKMusic`, and all panels via `BasePanel<T>` use the singleton pattern. Panels use `instance = this as T` in `Awake()`.
- **Collision layers**: The game relies on Unity's trigger system with Tag-based identity checks (`CompareTag("Player")`, `CompareTag("Monster")`, `CompareTag("Cube")`). The bullet's `OnTriggerEnter` uses combined tag checks: `(other.CompareTag("Player") && fatherObj.CompareTag("Monster")) || (other.CompareTag("Monster") && fatherObj.CompareTag("Player"))`.
- **Audio**: Sound settings aren't applied through an audio mixer — instead, every effect-spawn site manually reads `GameDataMgr.Instance.musicData.soundValue` and `isOpenSound` and sets them on the new `AudioSource`.
- **Pause**: `Time.timeScale = 0` is used to freeze gameplay on player death and while the settings/quit panels are open; the panels restore it to 1 on hide or scene reload.
- **Source file encoding**: Several `.cs` files contain garbled Chinese comments (likely a GBK/UTF-8 mismatch in whatever editor wrote them). The code logic is intact; only comments are affected.
- **No namespaces**: All scripts are in the global namespace. There are no `using` statements beyond the standard Unity + System + Reflection.

## Scenes

| Scene | Purpose |
|---|---|
| `Assets/Scenes/GameScene.unity` | Gameplay and build entry point |
| `Assets/Scenes/SampleScene.unity` | Unity default (unused) |
