using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardAnimationController))]
public static class CardAnimationControllerExtension
{
    public static T ValidateComponent<T>(this Component __instance) where T : Component => __instance.GetComponent<T>() ?? __instance.gameObject.AddComponent<T>();
    extension(CardAnimationController __instance)
    {
        public Transform WeaponParent => (__instance as DiskCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true))?.WeaponParent;
        public WizardBattle3DPortrait WizardPortrait
        {
            get
            {
                return (__instance as WizardCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<WizardCardAnimationController>(true))?.WizardPortrait;
            }
            set
            {
                (__instance as WizardCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<WizardCardAnimationController>(true))?.WizardPortrait = value;
            }
        }
        public RenderStatsLayer StatsLayer
        {
            get
            {
                if (__instance is PaperCardAnimationController)
                {
                    return __instance.GetComponentsInChildren<PaperRenderStatsLayer>(true).FirstOrDefault(x => x is not CanvasRenderStatsLayer);
                }
                else if (__instance is GravestoneCardAnimationController)
                {
                    return __instance.GetComponentInChildren<GravestoneRenderStatsLayer>(true);
                }
                else if (__instance is DiskCardAnimationController)
                {
                    return __instance.GetComponentInChildren<DiskRenderStatsLayer>(true);
                }
                else if (__instance is WizardCardAnimationController)
                {
                    return __instance.GetComponentInChildren<CanvasRenderStatsLayer>(true);
                }
                return __instance.GetComponentInChildren<RenderStatsLayer>(true);
            }
        }
    }
    public static void PlayGlitchOutAnimation(this CardAnimationController __instance)
    {
        if (__instance is PaperCardAnimationController)
        {
            (__instance as PaperCardAnimationController).PlayGlitchOutAnimation();
        }
        else if (__instance is GravestoneCardAnimationController)
        {
            (__instance as GravestoneCardAnimationController).PlayGlitchOutAnimation();
        }
        else
        {
            if (__instance is WizardCardAnimationController)
            {
                CustomCoroutine.WaitThenExecute(0.2f, delegate
                {
                    WizardBattle3DPortrait portrait = (__instance as WizardCardAnimationController).WizardPortrait;
                    if (portrait != null)
                    {
                        UnityEngine.Object.Destroy(portrait.gameObject);
                    }
                }, unscaledTime: true);
            }
            GlitchOutAssetEffect.GlitchModel(__instance.Card.StatsLayer.Renderer.transform);
        }
    }
    public static void PlayBloodCostParticles(this CardAnimationController __instance)
    {
        if (__instance is CardAnimationController3D)
        {
            (__instance as PaperCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<PaperCardAnimationController>(true))?.PlayBloodCostParticles();
        }
    }
    public static void SetMarkedForFishHook(this CardAnimationController __instance, bool marked)
    {
        (__instance as PaperCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<PaperCardAnimationController>(true))?.SetMarkedForFishHook(marked);
    }
    public static void SpawnHoloPortrait(this CardAnimationController __instance, GameObject prefab)
    {
        (__instance as DiskCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true))?.SpawnHoloPortrait(prefab);
    }
    public static void SetWeaponMesh(this CardAnimationController __instance, DiskCardWeapon weapon)
    {
        (__instance as DiskCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true))?.SetWeaponMesh(weapon);
    }
    public static void ShowWeaponAnim(this CardAnimationController __instance)
    {
        (__instance as DiskCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true))?.ShowWeaponAnim();
    }
    public static void HideWeaponAnim(this CardAnimationController __instance)
    {
        (__instance as DiskCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true))?.HideWeaponAnim();
    }
    public static void AimWeaponAnim(this CardAnimationController __instance, Vector3 target)
    {
        (__instance as DiskCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true))?.AimWeaponAnim(target);
    }
    public static void Expand(this CardAnimationController __instance, bool immediate = false)
    {
        (__instance as DiskCardAnimationController)?.Expand(immediate);
    }
    public static void Contract(this CardAnimationController __instance)
    {
        (__instance as DiskCardAnimationController)?.Contract();
    }
    public static void SetHologramShown(this CardAnimationController __instance, bool shown, Material hologramMaterial = null)
    {
        (__instance as DiskCardAnimationController ?? __instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true))?.SetHologramShown(shown, hologramMaterial);
    }
    [HarmonyPostfix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.SetRendererYPos))]
    private static void SetRendererYPos(CardAnimationController3D __instance, float yPos)
    {
        if (__instance.enabled)
        {
            __instance.GetComponent<CardAnimationControllerManager>()?.intendedRendererYPos = yPos - CardAnimationControllerManager.GetGiantRendererYOffset(__instance);
        }
    }
    [HarmonyPrefix, HarmonyPriority(0), HarmonyPatch(typeof(PaperCardAnimationController), nameof(PaperCardAnimationController.PlayGlitchOutAnimation))]
    private static bool PlayGlitchOutAnimation(CardAnimationController __instance, bool __runOriginal)
    {
        if (__runOriginal)
        {
            if (__instance.PlayableCard != null)
            {
                return true;
            }
            if (__instance.Card != null && __instance.Card.StatsLayer != null && __instance.Card.StatsLayer.Renderer != null)
            {
                GlitchOutAssetEffect.GlitchModel(__instance.Card.StatsLayer.Renderer.transform);
            }
        }
        return false;
    }
}

[HarmonyPatch]
internal static class CardAnimationControllerExtensionPatches
{
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(BountyHunter), nameof(BountyHunter.Awake));
        yield return AccessTools.Method(typeof(ChessboardEnemyBattleSequencer), nameof(ChessboardEnemyBattleSequencer.GlitchOutCard));
        yield return AccessTools.Method(typeof(DiskTalkingCard), nameof(DiskTalkingCard.SetWeaponMesh));
        yield return AccessTools.Method(typeof(FishHookGrab), nameof(FishHookGrab.SetHookTargetSlot));
        yield return AccessTools.Method(typeof(HologramPortrait), nameof(HologramPortrait.ApplyAppearance));
        yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeStartSniperAbility));
        yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeAimSniperAbility));
        yield return AccessTools.Method(typeof(PlayerHand), nameof(PlayerHand.OnCardSelected));
        yield return AccessTools.Method(typeof(Sentry), nameof(Sentry.Awake));
        yield return AccessTools.Method(AccessTools.Inner(typeof(CardSingleChoicesSequencer), "<>c__DisplayClass13_0"), "<CardSelectionSequence>b__2");
        yield return AccessTools.Method(AccessTools.Inner(typeof(TelegrapherBossOpponent), "<>c__DisplayClass20_0"), "<SendCardSequence>b__5");
        yield return AccessTools.Method(AccessTools.Inner(typeof(TelegrapherBossOpponent), "<>c__DisplayClass20_0"), "<SendCardSequence>b__6");
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(DiskDriveModSequencer), nameof(DiskDriveModSequencer.ModifyCardSequence)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Latch), nameof(Latch.OnPreDeathAnimation)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(LeshyGoodbyeBattleSequencer), nameof(LeshyGoodbyeBattleSequencer.EndSceneSequence)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ModifySideDeckSequencer), nameof(ModifySideDeckSequencer.CreateAndInsertCard)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.ShowCardBlocked)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PhotographerSnapshotManager), nameof(PhotographerSnapshotManager.ApplySlotState)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Sentry), nameof(Sentry.FireAtOpposingSlot)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
    }
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
    {
        List<CodeInstruction> list = instructions.ToList();
        if (__originalMethod.DeclaringType.DeclaringType == typeof(Latch))
        {
            MethodInfo resolveAnim = AccessTools.Method(typeof(CardAnimationControllerExtensionPatches), nameof(ResolveLatchAnim));
            foreach (CodeInstruction instruction in list)
            {
                if (instruction.Is(OpCodes.Isinst, typeof(DiskCardAnimationController)))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = resolveAnim;
                }
            }
            return list;
        }
        for (int i = 0; i < list.Count; i++)
        {
            if ((list[i].opcode != OpCodes.Call && list[i].opcode != OpCodes.Callvirt) || list[i].operand is not MethodInfo method || method.IsStatic || !method.IsPublic ||
                method.DeclaringType is not Type declaringType || !declaringType.IsSubclassOf(typeof(CardAnimationController3D)) || !method.Equals(method.GetBaseDefinition()) || (method.CallingConvention & CallingConventions.VarArgs) != 0)
            {
                continue;
            }
            MethodInfo replacement = typeof(CardAnimationControllerExtension).GetMethod(method.Name, BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly);
            if (replacement == null)
            {
                continue;
            }
            bool constrained = false;
            for (int j = i - 1; j >= 0 && list[j].opcode.OpCodeType == OpCodeType.Prefix; j--)
            {
                if (list[j].opcode == OpCodes.Constrained)
                {
                    constrained = true;
                    break;
                }
            }
            if (constrained)
            {
                continue;
            }
            int depth = method.GetParameters().Length;
            bool canTrace = list[i].labels.Count == 0 && list[i].blocks.Count == 0;
            for (int j = i - 1; canTrace && j >= 0; j--)
            {
                if (list[j].labels.Count > 0 || list[j].blocks.Count > 0)
                {
                    break;
                }
                int pop;
                int push;
                if (list[j].opcode == OpCodes.Call || list[j].opcode == OpCodes.Callvirt || list[j].opcode == OpCodes.Newobj)
                {
                    if (list[j].operand is not MethodBase called || (called.CallingConvention & CallingConventions.VarArgs) != 0)
                    {
                        break;
                    }
                    pop = called.GetParameters().Length;
                    if (list[j].opcode != OpCodes.Newobj && !called.IsStatic)
                    {
                        pop++;
                    }
                    push = list[j].opcode == OpCodes.Newobj || (called is MethodInfo calledMethod && calledMethod.ReturnType != typeof(void)) ? 1 : 0;
                }
                else
                {
                    if (list[j].opcode.FlowControl != FlowControl.Next)
                    {
                        break;
                    }
                    pop = list[j].opcode.StackBehaviourPop switch
                    {
                        StackBehaviour.Pop0 => 0,
                        StackBehaviour.Pop1 => 1,
                        StackBehaviour.Popi => 1,
                        StackBehaviour.Popref => 1,
                        StackBehaviour.Pop1_pop1 => 2,
                        StackBehaviour.Popi_pop1 => 2,
                        StackBehaviour.Popi_popi => 2,
                        StackBehaviour.Popi_popi8 => 2,
                        StackBehaviour.Popi_popr4 => 2,
                        StackBehaviour.Popi_popr8 => 2,
                        StackBehaviour.Popref_pop1 => 2,
                        StackBehaviour.Popref_popi => 2,
                        StackBehaviour.Popi_popi_popi => 3,
                        StackBehaviour.Popref_popi_pop1 => 3,
                        StackBehaviour.Popref_popi_popi => 3,
                        StackBehaviour.Popref_popi_popi8 => 3,
                        StackBehaviour.Popref_popi_popr4 => 3,
                        StackBehaviour.Popref_popi_popr8 => 3,
                        StackBehaviour.Popref_popi_popref => 3,
                        _ => -1
                    };
                    push = list[j].opcode.StackBehaviourPush switch
                    {
                        StackBehaviour.Push0 => 0,
                        StackBehaviour.Push1_push1 => 2,
                        StackBehaviour.Push1 => 1,
                        StackBehaviour.Pushi => 1,
                        StackBehaviour.Pushi8 => 1,
                        StackBehaviour.Pushr4 => 1,
                        StackBehaviour.Pushr8 => 1,
                        StackBehaviour.Pushref => 1,
                        _ => -1
                    };
                    if (pop < 0 || push < 0)
                    {
                        break;
                    }
                }
                if (depth < push)
                {
                    if (list[j].opcode == OpCodes.Isinst && list[j].operand is Type castType && declaringType.IsAssignableFrom(castType))
                    {
                        list[j].operand = typeof(CardAnimationController);
                    }
                    break;
                }
                depth += pop - push;
            }
            list[i].opcode = OpCodes.Call;
            list[i].operand = replacement;
        }
        return list;
    }
    private static DiskCardAnimationController ResolveLatchAnim(CardAnimationController anim)
    {
        return anim as DiskCardAnimationController ?? anim.GetComponent<CardAnimationControllerManager>()?.AddAnim<DiskCardAnimationController>(true);
    }
}