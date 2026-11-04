using HarmonyLib;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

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
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(DiskDriveModSequencer), nameof(DiskDriveModSequencer.ModifyCardSequence)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ModifySideDeckSequencer), nameof(ModifySideDeckSequencer.CreateAndInsertCard)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.ShowCardBlocked)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PhotographerSnapshotManager), nameof(PhotographerSnapshotManager.ApplySlotState)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Sentry), nameof(Sentry.FireAtOpposingSlot)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
    }
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo insert = SymbolExtensions.GetMethodInfo(() => CardExtensions.Validate<CardAnimationController3D>(null)).GetGenericMethodDefinition();
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].opcode == OpCodes.Isinst && codes[i].operand is Type type && typeof(CardAnimationController3D).IsAssignableFrom(type))
            {
                codes[i].opcode = OpCodes.Ldnull;
                codes[i].operand = null;
                codes.Insert(++i, new CodeInstruction(OpCodes.Call, insert.MakeGenericMethod(type)));
            }
        }
        return codes;
    }
}

/// <summary>
/// Patches for initializing 3d card animation controllers and synchronizing their intended renderer Y positions.
/// </summary>
[HarmonyPatch(typeof(CardAnimationController))]
public static class CardAnimationControllerPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlaySacrificeSound))]
    private static void PlaySacrificeSound(CardAnimationController __instance)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.Validate<PaperCardAnimationController>().PlaySacrificeSound();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetShielded))]
    private static void SetShielded(CardAnimationController __instance, bool shielded)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.Validate<DiskCardAnimationController>().SetShielded(shielded);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetOverclocked))]
    private static void SetOverclocked(CardAnimationController __instance, bool overclocked)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.Validate<DiskCardAnimationController>().SetOverclocked(overclocked);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetExplosive))]
    private static void SetExplosive(CardAnimationController __instance, bool explosive)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.Validate<DiskCardAnimationController>().SetExplosive(explosive);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ClearLatchAbility))]
    private static IEnumerator ClearLatchAbility(IEnumerator original, CardAnimationController __instance)
    {
        yield return original;
        if (__instance is CardAnimationController3D)
        {
            yield return __instance.Validate<DiskCardAnimationController>().ClearLatchAbility();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ShowLatchAbility))]
    private static void ShowLatchAbility(CardAnimationController __instance)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.Validate<DiskCardAnimationController>().ShowLatchAbility();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayLandOnBoardEffects))]
    private static void PlayLandOnBoardEffects(CardAnimationController __instance)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.Validate<PaperCardAnimationController>().PlayLandOnBoardEffects();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlaySacrificeParticles))]
    private static void PlaySacrificeParticles(CardAnimationController __instance)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.Validate<PaperCardAnimationController>().PlaySacrificeParticles();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayTransformAnimation))]
    private static void PlayTransformAnimation(CardAnimationController __instance)
    {
    }
    [HarmonyPrefix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.Awake))]
    private static bool Awake(CardAnimationController3D __instance)
    {
        return __instance.cardRenderer != null;
    }
    [HarmonyPostfix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.SetRendererYPos))]
    private static void SetRendererYPos(CardAnimationController3D __instance, float yPos)
    {
        foreach (CardAnimationController3D anim in __instance.GetComponents<CardAnimationController3D>())
        {
            anim.intendedRendererYPos = yPos;
        }
    }
}

[HarmonyPatch]
public static class PlayGlitchOutAnimationPatches
{
    /// <summary>
    /// Play the glitch-out animation for the card.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    public static void PlayGlitchOutAnimation(this CardAnimationController anim)
    {
        if ((anim as PaperCardAnimationController) != null)
        {
            (anim as PaperCardAnimationController).PlayGlitchOutAnimation();
            return;
        }
        if ((anim as GravestoneCardAnimationController) != null)
        {
            (anim as GravestoneCardAnimationController).PlayGlitchOutAnimation();
            return;
        }
        GlitchOutAssetEffect.GlitchModel(anim.cardRenderer.transform);
    }
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(ChessboardEnemyBattleSequencer), nameof(ChessboardEnemyBattleSequencer.GlitchOutCard));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(LeshyGoodbyeBattleSequencer), nameof(LeshyGoodbyeBattleSequencer.EndSceneSequence)));
    }
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo replacement = AccessTools.Method(typeof(PlayGlitchOutAnimationPatches), nameof(PlayGlitchOutAnimation));
        for (int i = 1; i < codes.Count; i++)
        {
            if (codes[i - 1].Is(OpCodes.Isinst, typeof(PaperCardAnimationController)) || codes[i - 1].Is(OpCodes.Isinst, typeof(GravestoneCardAnimationController)))
            {
                codes[i - 1].opcode = OpCodes.Isinst;
                codes[i - 1].operand = typeof(CardAnimationController3D);
                codes[i].opcode = OpCodes.Call;
                codes[i].operand = replacement;
            }
        }
        return codes;
    }
}
