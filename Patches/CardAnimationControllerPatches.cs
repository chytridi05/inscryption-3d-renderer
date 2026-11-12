using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for initializing 3d card animation controllers and synchronizing their intended renderer Y positions.
/// </summary>
[HarmonyPatch(typeof(CardAnimationController))]
public static class CardAnimationControllerPatches
{
    [HarmonyPrefix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.Awake))]
    private static bool Awake(CardAnimationController3D __instance)
    {
        if (__instance.GetComponent<CardAnimationControllerManager>() == null)
        {
            __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        }
        return __instance.cardRenderer != null;
    }
    /// <summary>
    /// Extension methods for using temple-specific card animation effects across card models.
    /// </summary>
    [HarmonyPatch(typeof(CardAnimationController3D))]
    public static class CardAnimationControllerExtensions
    {
        [HarmonyTargetMethods]
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(BountyHunter), nameof(BountyHunter.Awake));
            yield return AccessTools.Method(typeof(DiskTalkingCard), nameof(DiskTalkingCard.SetWeaponMesh));
            yield return AccessTools.Method(typeof(FishHookGrab), nameof(FishHookGrab.SetHookTargetSlot));
            yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeStartSniperAbility));
            yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeAimSniperAbility));
            yield return AccessTools.Method(typeof(PlayerHand), nameof(PlayerHand.OnCardSelected));
            yield return AccessTools.Method(typeof(Sentry), nameof(Sentry.Awake));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Latch), nameof(Latch.OnPreDeathAnimation)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.ShowCardBlocked)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Sentry), nameof(Sentry.FireAtOpposingSlot)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
        }
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> codes = instructions.ToList();
            MethodInfo method = SymbolExtensions.GetMethodInfo(() => CardExtensions.Validate<CardAnimationController3D>((CardAnimationController)null)).GetGenericMethodDefinition();
            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Isinst && codes[i].operand is Type type && typeof(CardAnimationController3D).IsAssignableFrom(type))
                {
                    codes[i].opcode = OpCodes.Ldnull;
                    codes[i].operand = null;
                    codes.Insert(++i, new CodeInstruction(OpCodes.Call, method.MakeGenericMethod(type)));
                }
            }
            return codes;
        }
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(DiskDriveModSequencer), nameof(DiskDriveModSequencer.ModifyCardSequence), MethodType.Enumerator), HarmonyPatch(typeof(ModifySideDeckSequencer), nameof(ModifySideDeckSequencer.CreateAndInsertCard), MethodType.Enumerator), HarmonyPatch(typeof(PhotographerSnapshotManager), nameof(PhotographerSnapshotManager.ApplySlotState), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> ExpandAndContractPatch(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method1 = AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.Expand));
        MethodInfo method2 = AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.Contract));
        CodeInstruction code1 = CodeInstruction.CallClosure<Action<DiskCardAnimationController, bool>>((instance, immediate) =>
        {
            if (instance != null)
            {
                instance.Expand(immediate);
            }
        });
        CodeInstruction code2 = CodeInstruction.CallClosure<Action<DiskCardAnimationController>>((instance) =>
        {
            if (instance != null)
            {
                instance.Contract();
            }
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method1))
            {
                codes[i].opcode = code1.opcode;
                codes[i].operand = code1.operand;
            }
            else if (codes[i].Calls(method2))
            {
                codes[i].opcode = code2.opcode;
                codes[i].operand = code2.operand;
            }
        }
        return codes;
    }
}

