# 统一模型选择与卡牌渲染状态

本阶段让生成、初始化和变形共用同一套模型选择规则，并让每张卡的主控制器、主渲染层和辅助层有一个管理者。验收范围是 Act 1、Act 3、Grimora 和 Magnificus 的原版 3D 卡。保留 Act 2、像素卡与其他原有卡牌入口的行为。InscryptionAPI 和 Community Patch 继续作为软依赖。

## 选定方案

| 方案 | 取舍 |
| --- | --- |
| **渐进收拢渲染职责，已选定** | 沿用原版预制体、现有控制器和分支，先收拢每张卡上的状态。后续可按具体冲突适配 API。 |
| 保留原结构，逐项修补 | 单个修复改动小，生成、换模、辅助层和相机补丁仍需要共同维护同一套规则。 |
| 重建独立视觉子树 | 视觉对象边界更清晰，需要重新验证原版动画及 Community Patch 对组件和预制体路径的访问。 |

## 模型选择

对已识别的 3D 卡，以传入的 `CardInfo.temple` 选模型。`Trait.Giant` 只为 `PlayableCard` 选择巨型控制器和相应的生成预制体。棋盘章节、玩家或对手一侧、是否安装 API 均与模型选择无关。

| `CardTemple` | 普通主控制器 | 主渲染层 | `PlayableCard` 巨型控制器 |
| --- | --- | --- | --- |
| Nature | `PaperCardAnimationController` | Paper（可被原版实时渲染层替换） | `GiantCardAnimationController` |
| Undead | `GravestoneCardAnimationController` | Gravestone | `GiantGravestoneCardAnimationController` |
| Tech | `DiskCardAnimationController` | Disk | `GiantDiskCardAnimationController` |
| Wizard | `WizardCardAnimationController` | Canvas | `GiantWizardCardAnimationController` |

- `CardSpawner.SpawnPlayableCard` 和 `SelectableCardArray.CreateAndPlaceCard` 从同一份规则得到当次实例化的预制体。沿用现有资源选择，包括 Wizard 可选卡从 Paper 预制体初始化、非 Nature 巨型牌沿用对应神殿的预制体并在初始化时切换控制器。预制体选择只影响当次调用，嵌套生成也各自得到正确结果。 [生成补丁](../../../Patches/CardSpawnerPatches.cs) · [可选卡生成](../../../Patches/SelectableCardArrayPatches.cs)
- `Card.SetInfo` 使用传入的 `info`，在原版应用外观和首次渲染前选好模型并完成卡背、图标和动画引用的绑定。原对象、原版 `SetInfo` 和后续能力挂载流程继续使用。重复设置相同模型时重用分支，并允许外观或肖像内容随新的 `CardInfo` 刷新。 [卡牌入口](../../../Patches/CardPatches.cs) · [现有模型切换](../../../Patches/CardAnimationControllerManager.cs)
- 像素卡、未知神殿和无法识别的自定义预制体首次进入时走原有路径。以已知预制体或能验证的原版结构作为接管依据。API 注册的卡只要使用可识别的原版结构，就与原版卡共用模型规则。检查整张卡的组件，已有第三方组件出现启用冲突、类型重复、超出层数或争用同一渲染表面时，整张卡继续原有路径。相容的第三方组件保留原配置，由创建方管理。

## 每张卡的渲染状态

沿用 `CardAnimationControllerManager`。它负责确认可接管的布局、创建或复用模型分支、切换主控制器、绑定主渲染层，并按需提供辅助层。Harmony 补丁通过该管理器读写这些状态。卡牌原对象继续保存 `CardInfo`、`Card.RenderInfo`、能力和槽位。

- **控制器。** 同一张卡每个具体运行时类型至多有一个控制器。初始化完成后，恰有一个控制器启用，`Card.Anim` 返回它。借用效果可以附加或复用禁用的控制器，主控制器切换时继承牌面朝向、翻转和渲染位置等已有视觉状态。尽可能先准备新分支，再发布新的主控制器和引用，确保重复调用和准备失败时仍能使用原有效模型。
- **渲染层。** 管理器按目标模型分支及实际渲染对象定位主层，`Card.StatsLayer` 返回当前主渲染层。接管的卡总共至多四层，且每个具体类型至多一个。Paper 与 Canvas 共用模型时先关掉同模型上的另一层，再开启目标层。其他已启用层保留到卡对象销毁。控制器是否启用、渲染层是否启用和模型是否可见分别处理。
- **原版实时外观。** 原版 `LiveRenderCard.ApplyAppearance` 会用 `RenderLiveStatsLayer` 替换原组件。Paper 的实时版占用同一个 Paper 渲染位置。管理器以当前组件为准，保留已有的原版实时外观切换和清理行为，避免缓存被销毁的组件。检查应覆盖普通 Paper 与实时 Paper 双向切换、巨型动画肖像，以及切换后仍可渲染的 Canvas 同级层。自定义外观拥有的数据和组件沿用其原有生命周期。 [API 外观钩子](https://inscryptionmodding.github.io/InscryptionAPI/wiki/card_management.html#card-appearance-behaviours)
- **辅助图标。** Gravestone 和 Disk 的合成、图腾图标共用一个辅助层。管理器先复用已建立且有效的 Paper 或 Canvas 绑定，新建绑定时默认用 Paper。卡上的 `AbilityIconInteractable` 来自该卡的同一模型分支。重复渲染、翻面和切回主模型时，通过同一绑定更新图标可见性和交互。已有的 Disk latch 和各系效果复用路径继续使用。 [图标补丁](../../../Patches/CardAbilityIconsPatches.cs)
- **渲染请求。** 原版照常处理主渲染和可交互图标。辅助请求复用现有相机与排队流程，按提交时的具体层和用途执行。辅助渲染需要局部修改的输入留在本次请求。回写时确认目标层和绑定仍有效，Paper → Canvas → Paper 也要让第一次 Paper 绑定挂起的请求失效。相机和纹理的场景级管理、Wizard 肖像的槽位生命周期继续由现有补丁负责。 [辅助请求及纹理回写](../../../Patches/CardRenderCameraPatches.cs)

首次准备失败时保留该卡原有入口和组件。已接管的卡若收到未知神殿，或新模型因结构冲突、资源缺失而无法准备，则沿用上一个有效的控制器和渲染布局。原版 `SetInfo` 仍使用新 `CardInfo`，外观和 Wizard 肖像按新数据与实际启用的模型更新。准备阶段保留仍在使用的实时层和肖像，需要释放时走现有外观或肖像流程。第三方在接管后改写组件导致既有绑定失效时，停止对此卡做后续模型切换及辅助层注入，由该卡已有的原版和第三方入口继续处理。原版和其他模组的异常仍按原调用传播。

## InscryptionAPI 共存边界

- 保留插件 GUID `cyantist.inscryption.api` 和 `community.inscryption.patch` 的两条 `SoftDependency` 声明。此阶段沿用同一个 DLL、BepInEx 包依赖和当前配置键，本项目无需引用 API 程序集。API 2.24.1 与随包发布的 Community Patch 用作第一轮共存基线。 [插件声明](../../../Plugin.cs) · [发布清单](../../../manifest.json) · [API 发行页](https://thunderstore.io/c/inscryption/p/API_dev/API/)
- API 继续注册和挂载卡牌内容，原版和 Community Patch 继续执行主渲染的外观、图标及费用钩子。本阶段保留这些调用路径及预制体能够兼容的组件层级。设计不依赖同时安装 API，也无需用全局 Harmony 优先级覆盖第三方补丁。
- 自定义费用在 Gravestone 和 Canvas 上的显示、扩展图标的完整布局以及 `AssignCardToSlot` 的 API 协程嵌套冲突，留给后续各自验证和修复。此阶段记录原有问题，验收时检查看是否因模型及状态改动新增回归。 [API 卡牌注册与外观](https://inscryptionmodding.github.io/InscryptionAPI/wiki/card_management.html) · [API 自定义触发](https://inscryptionmodding.github.io/InscryptionAPI/wiki/triggers.html)

## 实施与验收

先把生成和 `SetInfo` 的模型选择统一，并对照现有预制体映射。随后把主层、辅助层及其绑定交还给管理器，再用现有相机流程核对换层和延迟渲染。具体的私有方法边界、模型映射的代码形式及每个生成入口的 Harmony 写法由实施时决定。下一份实现计划以本文的行为约定为准。

| 配置与场景 | 通过标准 |
| --- | --- |
| Renderer 独立运行，Act 1、Act 3、Grimora、Magnificus | 四系模型与神殿一致。在生成、手牌、棋盘、选卡和原版非数组入口上显示正确。巨型选卡仍使用普通模型。像素卡和 Act 2 路径维持原样。 |
| 跨系变形、同系重复 `SetInfo`、快速换层和翻面 | 检查控制器和渲染层数量、唯一主控制器、Paper/Canvas 切换顺序。原本已启用的其他层继续启用。实时肖像替换后还能渲染。已排队的旧请求无法覆盖新主层。 |
| 未知神殿、预制体不相容、目标模型准备失败 | 未接管的卡继续原有流程。已有有效布局的卡使用该布局显示新卡牌数据，旧外观及肖像按新数据更新。第三方的控制器和渲染层维持原设置。 |
| 墓碑和磁盘带合成、图腾或 latch | 辅助层仅显示其负责的图标。合成和图腾位于同一辅助层，交互对象与显示属于同一来源。翻面、恢复和换模后无重复图标或残留交互。 |
| Renderer 与 API 2.24.1、随包 Community Patch 共存 | 使用原版结构的 API 注册卡仍按神殿选模。自定义外观进入正常钩子，主卡能力可点击且能打开规则书，费用组件和已支持模型上的费用显示无新增回归。Wizard 换位与离场和同配置基线对照，日志无本阶段新增的补丁或运行时错误。 |
