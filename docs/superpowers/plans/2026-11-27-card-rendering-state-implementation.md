# 统一模型选择与卡牌渲染状态实施计划

> 执行时使用 `superpowers:executing-plans`，或在选择委派执行后使用 `superpowers:subagent-driven-development`。按任务逐项验证并标记复选框。

**目标**　先修复 Renderer 独立运行时可验证的生成和渲染缺陷，再完成已确认的卡牌状态收拢，最后检查 API 共存回归。

**架构**　模型映射给出本次生成和初始化所需的预制体及控制器。现有 `CardAnimationControllerManager` 管理每张卡的模型、主渲染层和辅助绑定。Harmony 补丁把这些决策接入原版调用，在旧快照写入纹理前核验其提交时的绑定。

**技术栈**　C#、.NET Standard 2.0、Unity 2019.4、BepInEx 5、HarmonyX。

**设计**　[统一模型选择与卡牌渲染状态](../specs/2026-11-27-card-rendering-state-design.md)

## 全局约束

- `cyantist.inscryption.api` 与 `community.inscryption.patch` 保持 `SoftDependency`。沿用同一个 DLL、BepInEx 发布依赖和当前配置键。验收最后使用 API 2.24.1 及该包附带的 Community Patch。
- Act 1、Act 3、Grimora 和 Magnificus 独立模式保持原玩法。模型始终由已识别卡的 `CardInfo.temple` 决定。`Trait.Giant` 仅为 `PlayableCard` 选择巨型模型。像素卡及 Act 2 沿用原路径。
- 每张受管理的卡恰有一个启用的主控制器，每个控制器具体类型至多一个。至多四个渲染层且同类型至多一个。Paper 与 Canvas 共用模型时先关闭旧层，再启用目标层，其余已启用层保留至卡销毁。
- 保留原版 `SetInfo`、外观、能力挂载和主渲染流程。保留已有场景相机、纹理和 Wizard 槽位管理。合成、图腾使用同一个辅助 Paper 或 Canvas 绑定及对应交互对象。
- 保留现有工作树的评审改动和讨论。代码和源码注释用英文，动画控制器变量用 `anim`。按 `AGENTS.md` 加评审标记并保留被替换的原行。交付各任务的工作树差异和验收结果，提交由维护者另行要求。

## 文件职责

| 路径 | 本阶段职责 |
| --- | --- |
| `Patches/CardModelSelection.cs` | 新增。统一解析控制器类型与生成用预制体路径。 |
| `Patches/CardSpawnerPatches.cs`、`Patches/SelectableCardArrayPatches.cs` | 仅在原版实例化调用点选择当次预制体。 |
| `Patches/CardAnimationControllerManager.cs`、`Patches/CardPatches.cs` | 管理接管条件、主绑定、换模和渲染层。`Card` 的 Harmony 入口保留原版流程。 |
| `Patches/CardRenderCameraPatches.cs` | 延用现有快照排队和纹理赋值，按请求核验原目标是否仍有效。 |
| `Patches/CardAbilityIconsPatches.cs`、`Patches/CardDisplayerPatches.cs` | 从统一绑定借用图标和交互引用，并按本次请求的辅助用途绘制。 |
| `Plugin.cs`、`manifest.json` | 核验软依赖及发布清单。 |

## 重点核验

- 选取跨系卡后，预制体字段及下次生成仍以各自的原始入口为准。任务 1。
- 同一个 Paper 层在 Paper → Canvas → Paper 后重新启用。旧请求仍应失效，后续排队照常。任务 2。
- 原版外观销毁普通 Paper 层并换成实时层。主层查询须及时解析新组件，旧层销毁后也可换回普通层。任务 3。
- 已接管卡的目标资源缺失，或未接管卡含冲突的外部组件。旧布局可以呈现新数据，外部组件保持原设置。任务 3。
- 辅助层借用对象在翻面或换模后继续存在。显示和交互从同一绑定更新，不留下重复图标或命中区域。任务 4。

## 开始前记录独立基线

- [ ] 用 `git status --short --branch`、`git diff --name-only` 和 `git diff --check` 记录基线，按项目要求阅读涉及改动的评审块。运行 `dotnet build .\3DRenderer.csproj -c Debug`。通过标准是退出码 `0`、无编译错误。保留此 DLL 及其 SHA-256，供最终共存对照。基线若已因本范围内的缺陷无法构建，先做独立最小修复并记录原错误。
- [ ] 游戏内使用 r2modman 的 Inscryption `debug` 配置，通过 **Start modded** 启动。独立基线只用 BepInEx 和 Renderer。测试时将 DLL 复制到 `C:\Users\39042\AppData\Roaming\r2modmanPlus-local\Inscryption\profiles\debug\BepInEx\plugins\3DRenderer.dll`，以 `Get-FileHash -Algorithm SHA256` 核对源 DLL 和部署 DLL。记录该配置下 `BepInEx\LogOutput.log` 中的加载和运行时错误。使用同一卡组、场景、起始动作对比修复前后结果。疑似缺陷若未能复现，记录实际观察及尚缺的条件，继续其他独立用例。

## 任务 1　修复生成后共享预制体被改写

**文件**　`CardModelSelection.cs`（新增）、`CardSpawnerPatches.cs`、`SelectableCardArrayPatches.cs`，均位于 `Patches/`。

**接口**　`internal static bool TryResolve(CardInfo info, bool playable, out Type animType, out string prefabPath)` 定义在 `CardModelSelection`，返回当前调用所需的模型类型和预制体路径。输入为空或神殿未知时返回 `false`。两个生成补丁与任务 3 的 `SetInfo` 共用此方法。

- [ ] **先验证缺陷。** 在未装 API 的 3D 场景记录 `CardSpawner.PlayableCardPrefab`、`GiantPlayableCardPrefab` 和选卡数组上的 `selectableCardPrefab` 原始引用，生成与场景神殿不同的普通、巨型及可选卡，再读原字段。预期旧代码至少改写其一。用 `Tech → Nature → Wizard` 的生成序列检查前一次生成不会成为后一次的默认模板。必要时用临时 Debug 诊断读取字段。
- [ ] **统一映射。** `Nature / Undead / Tech / Wizard` 的 `animType` 与设计表一致。`prefabPath` 均以 `Prefabs/Cards/` 开头。Playable 对应 `PlayableCard`、`PlayableCard_Grimora`、`PlayableCard_Part3`、`PlayableCard_Magnificus`。仅 Nature 巨型 Playable 使用 `PlayableCard_Giant`，其余巨型使用各自普通 Playable 预制体。Selectable 对应 `SelectableCard`、`SelectableCard_Grimora`、`SelectableCard_Part3`、`SelectableCard`。
- [ ] **限制替换位置。** 在已核对的原版 `SpawnPlayableCard` 两条 `Instantiate<GameObject>` 分支及 `CreateAndPlaceCard` 的单条实例化路径中，给实例化调用提供所选预制体。保留原版巨型分支、组件获取、`SetInfo` 和数组放置流程。原预制体保存在本次调用的参数或栈上。保留像素卡、未知神殿和无法识别的自定义预制体的原选择。巨型原字段为空时，只有普通原预制体能确认属于原版 3D 路径才尝试补齐。目标资源缺失时传回原选择。每处匹配数量不符时保留该方法原指令并记录诊断。
- [ ] **复验。** 原三处字段前后引用完全相同。四系普通 Playable、四系巨型 Playable、四系 Selectable 保持现有对应关系。检验未知神殿、像素可选卡及一次嵌套生成，确认外层、内层各使用自己的卡牌信息。本任务通过 Debug 构建、独立运行和 `git diff --check` 后再进入任务 2。

## 任务 2　修复重新启用 Paper 层后旧快照回写

**文件**　`Patches/CardRenderCameraPatches.cs`、`Patches/CardAnimationControllerManager.cs`、`Patches/CardAbilityIconsPatches.cs`。

**接口**　管理器提供 `internal uint RenderBindingRevision { get; }` 和 `internal void EnablePaperStatsLayer(PaperRenderStatsLayer layer)`。任务 3 发布新的主绑定时更新同一版本。其余同层重绘复用当前版本。

- [ ] **先验证缺陷。** 在 Renderer 独立配置中，用已有 Paper/Canvas 共享模型的卡排队一次 Paper 主纹理及发光纹理。当原版相机已显示本次 Paper 内容、迭代器正在等待帧尾回写时，完成 `Paper → Canvas → Paper`。诊断记录提交、切换、纹理回写这三个时点的目标层引用。预期旧代码会接收重新启用后的第一个 Paper 请求。另放一张等待渲染的卡，给排队停滞检查保留观察点。
- [ ] **集中 Paper/Canvas 写入。** `EnablePaperStatsLayer` 只处理目标所在共享模型上的同级层，先关闭另一层，再启用目标。绑定实际交替时增加 `RenderBindingRevision`。当前的主模型切换和借用图标入口调用它。已有其他分支继续保持启用。
- [ ] **在快照回写点校验。** 给受管理的 `QueueStatsLayerForRender` 请求记录提交时的管理器、目标层、辅助用途和绑定版本，复用现有按 `CardRenderInfo` 传递标记的机制，每个带标记请求使用自己的信息实例。将 `UpdateTextureWhenReady` 迭代器中主、发光两处纹理赋值交给一个有请求信息的检查，再决定是否执行原赋值。失效时释放该请求产生的新快照，使原迭代器照常完成队列移除。实时相机共享纹理继续走现有赋值路径。辅助 Paper 层显示更新由实际成功的赋值触发。
- [ ] **复验。** Paper 旧版本的主纹理与发光纹理均无回写。相同绑定下后续渲染顺利完成，另一张卡也能继续出图。额外验证切换一次、在排队后销毁卡和原版实时 Paper。以 Debug 构建、独立运行及 `git diff --check` 收尾。

## 任务 3　统一主控制器与主渲染层

**文件**　`Patches/CardAnimationControllerManager.cs`、`Patches/CardPatches.cs`。检查 `CardAnimationControllerExtension.cs` 和 `CardAnimationControllerPatches.cs` 里会自动添加管理器的现有入口，只修改绕过接管条件的调用点。

**接口**　保留现有 `SetInfo(CardInfo info)`、`SetAnim(...)`、`AddAnim(...)`。增加 `internal bool TryGetMainRenderBinding(out CardAnimationController anim, out RenderStatsLayer layer)` 供 `Card.Anim`、`Card.StatsLayer` 的补丁读取已就绪的绑定。`SetInfo` 调用任务 1 的映射，切换时使用任务 2 的共享层逻辑和版本。

- [ ] **固定接管边界。** 在挂载管理器前确认是可识别的原版 3D 结构，并核对整张卡的启用控制器、具体类型、层数及写入表面。记录可复现用例，包括像素卡、一个带外部启用控制器或冲突层的 3D 预制体，以及已经接管后外部组件使绑定失效的卡。查询仅在存在有效主绑定时改写原版返回值。无效时停用该卡后续换模和辅助注入，原版及外部代码继续运行。
- [ ] **准备并发布绑定。** 在 `Card.SetInfo` Prefix 中用新 `info` 准备目标分支，在原版应用外观之前发布主控制器、主层、卡背、图标、动画引用。新分支先验证目标组件及资源，再切换主状态。用现有逻辑传递翻面、翻转、位置和巨型高度。无目标映射或准备失败时保留旧有效布局，让原版仍应用新 `info`。同模型重复设置复用组件，外观和现有 Wizard 肖像按新数据及实际启用模型更新。旧层和肖像留到现有外观或肖像流程释放。
- [ ] **跟随实时 Paper。** 主层查询基于实际模型及当前组件。原版 `LiveRenderCard.ApplyAppearance` 替换普通 Paper 层后，`Card.StatsLayer` 返回新 `RenderLiveStatsLayer`。实时层离开时沿用已有的材质、纹理和外观清理，再按实际布局绑定普通层。组件更换与主绑定更改均让旧请求失效，普通重绘不改变版本。
- [ ] **复验。** 对一张牌执行 Nature → Tech → Wizard → Undead → Nature，同系换一张牌的数据，再进入普通、实时及巨型 Paper。核对任一稳定时点只有一个启用的主控制器、层数不超过四、没有重复具体类型、`Card.Anim` 与 `Card.StatsLayer` 符合当前模型。验证目标资源准备失败后旧布局应用新卡数据，以及原先因冲突拒绝接管的外部组件维持原设置。重跑任务 1、2 的用例和 Debug 构建。

## 任务 4　统一借用图标和交互状态

**文件**　`Patches/CardAnimationControllerManager.cs`、`Patches/CardAbilityIconsPatches.cs`、`Patches/CardDisplayerPatches.cs`、`Patches/CardPatches.cs`。

**接口**　管理器提供 `internal bool TryGetBorrowedAbilityIcons(out PaperRenderStatsLayer layer, out CardAbilityIcons icons)`。它返回同一持有分支的层和图标组件，合成与图腾的借用逻辑共用这一结果。已有 Disk latch 仍沿用 Disk 封装及渲染途径。

- [ ] **记录现状。** 在独立配置为 Undead、Tech 各准备一张同时有合成和图腾能力的牌，记录辅助层及实际交互来源。检查翻面、恢复、再次渲染和切换主模型时的可见性及交互。记录从非 Tech 模型触发和清除 latch 的原有表现。
- [ ] **收拢借用。** 复用当前有效的 Paper 或 Canvas 绑定，新建时默认 Paper，并调用任务 2 的共享层入口。主层与辅助层的角色以任务 3 的实际绑定为准。辅助请求只显示该用途的图标，图标交互由同一张卡的持有分支提供。撤下借用时恢复本模组实际替换的引用与交互状态。主渲染照常触发原版显示和图标钩子。
- [ ] **复验。** Undead、Tech 的合成与图腾使用同一辅助层，显示和可操作对象来自同一来源。翻面后不可交互，恢复后可用。选择其他主模型后没有残留点击区或重复图标，latch 仍可显示及清除。复跑任务 2 的快照检查和 Debug 构建。

## 任务 5　独立验收后检查 API 共存

- [ ] **先验独立配置。** 在 Act 1、Act 3、Grimora 和 Magnificus 核对手牌、棋盘、选卡与原版非数组入口。覆盖巨型卡、跨系变形、Wizard 移动与死亡、离开场景后的渲染资源清理。在 Act 2 和出现像素卡的界面核对原渲染路径。检查 `LogOutput.log` 是否有新增错误，并复核 `git diff --check`。
- [ ] **再验共存基线。** 用开始前保留的 DLL 在 API 2.24.1 及随包 Community Patch 配置记录相同场景的现有表现，随后换入本阶段 DLL 复验。检查注册卡、主图标与规则书、自定义外观、费用组件和 Paper/Disk 已支持的费用显示。Wizard 换位、离场和触发行为与同配置基线对照。
- [ ] **按来源处理差异。** 独立运行也出现的问题回到所属任务修复。只在共存配置出现的差异记录插件版本、场景、最小操作和日志，标明是已存在还是本阶段引入。若本阶段引入共存回归，先审查并收窄本阶段改动的 Harmony 入口和状态写入。既有的 API 协程排序、扩展图标布局和 Gravestone/Canvas 自定义费用显示留在后续兼容任务。
- [ ] **核对交付。** 检查 `Plugin.cs` 仍声明两条 `SoftDependency`，`manifest.json` 和项目引用无 API 硬依赖。保留工作树的评审标记。交付独立和共存结果、任何未复现或未验证的事项及实际部署的 DLL 哈希。
