# ProjectGear

ProjectGear 是一款齿轮配装策略游戏。玩家在棋盘上布置核心、武器和支援齿轮，为武器接通动力，应对逐波来袭的敌人。

## 打开工程

使用 Unity **2022.3.62f3** 打开本目录。公开仓库的检出副本需要先通过下列渠道获取项目使用的第三方依赖，再打开 `Assets/Scenes/1.LoadingScene.unity` 并点击 **Play**。

| 依赖 | 获取渠道 |
| --- | --- |
| DOTween Pro（含 DOTween） | [Demigiant](https://dotween.demigiant.com/pro.php) |
| Odin Inspector | [Sirenix](https://odininspector.com/) |
| All In 1 Sprite Shader | [Unity Asset Store](https://assetstore.unity.com/packages/vfx/shaders/all-in-1-sprite-shader-156513) |
| Spine Unity Runtime 4.2 | [Esoteric Software](https://esotericsoftware.com/spine-unity-download) |
| Hovl Studio 激光特效 | [Hovl Studio](https://assetstore.unity.com/publishers/28391) |

现有场景与预制件使用 Unity GUID 引用资源。若官方依赖的导入路径或 GUID 与原工作副本不同，需要在 Unity 中重新关联对应组件、材质和着色器。

### 从团队工作副本补齐依赖

Windows 首次检出后，如果 Console 报 `DG.Tweening`、`Spine.Unity` 或 `Sirenix.OdinInspector` 缺失，可用下列命令从已获相应授权、在同一 Unity 版本下跑通的 ProjectGear 副本补齐依赖。公开仓库提供工具和文件清单，插件本体请通过团队授权渠道或上表的官方渠道获取。

关闭 Unity，在新检出的工程根目录用 PowerShell 运行以下命令（需要 Python 3），将路径换成可访问的工作副本根目录。

```powershell
py -3 .\Tools\restore-unity-dependencies.py "D:\TeamShare\ProjectGear"
```

也可使用保持原有目录结构的依赖目录作为来源，其中需包含 `ProjectSettings/ProjectVersion.txt` 和 [依赖清单](Tools/unity-dependencies.txt) 所列文件。工具会保留 `.meta`，遇到来源缺文件或目标已有不同版本的文件时会在复制前报出路径。完成后用 **2022.3.62f3** 重新打开工程，等 Unity 导入并编译。

## Unity 工程索引

以下路径相对于工程根目录。

| 要修改的内容 | 位置 |
| --- | --- |
| 启动、主界面、战斗场景 | `Assets/Scenes/` |
| 战斗流程、波次、敌人 | `Assets/Scripts/Game/Manager/`、`Assets/Scripts/Game/GamePlay/` |
| 齿轮、供能、合成、局内商店 | `Assets/Scripts/Game/Gear/` |
| 武器、弹道和命中效果 | `Assets/Scripts/Game/AttackSystem/` |
| 主菜单、齿轮养成、结算 UI | `Assets/Scripts/Game/Screens/` |
| 存档和局内状态 | `Assets/Scripts/Game/Data/` |
| 关卡、波次、武器、齿轮、升级和奖励表 | `Assets/MonoBehaviour/` 下的 `LevelData`、`PhaseData`、`WeaponData`、`GearsData`、`UpgradeData`、`FragmentData`、`RewardData` |
| 预制件、美术、特效和音频 | `Assets/Prefabs/`、`Assets/Sprite/`、`Assets/Sprites/`、`Assets/Texture2D/`、`Assets/Mesh/`、`Assets/Material/`、`Assets/Shader/`、`Assets/AudioClips/` |
| 资源加载与打包 | `Assets/AddressableAssetsData/`、`Assets/StreamingAssets/`、`Assets/Editor/` |

## 构建 Android 预览

在 Unity Hub 为编辑器安装 **Android Build Support**，并选装 Android SDK、NDK 和 OpenJDK。在 Unity 中切换到 Android 平台，选择 **ProjectGear → Build Android Preview**，指定 APK 输出位置。
