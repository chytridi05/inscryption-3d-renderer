using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension methods for using temple-specific card animation effects across card models.
/// </summary>
[HarmonyPatch(typeof(CardAnimationController3D))]
public static class CardAnimationControllerExtensions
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
    /// <summary>
    /// Play blood cost particles using an existing or newly instantiated paper card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    public static void PlayBloodCostParticles(this CardAnimationController anim)
    {
        (anim as PaperCardAnimationController ?? anim.GetComponent<PaperCardAnimationController>() ?? anim.Card.Instantiate<PaperCardAnimationController>()).PlayBloodCostParticles();
    }
    /// <summary>
    /// Set the fish hook marker using an existing or newly instantiated paper card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    /// <param name="marked">Whether to show the fish hook marker.</param>
    public static void SetMarkedForFishHook(this CardAnimationController anim, bool marked)
    {
        (anim as PaperCardAnimationController ?? anim.GetComponent<PaperCardAnimationController>() ?? anim.Card.Instantiate<PaperCardAnimationController>()).SetMarkedForFishHook(marked);
    }
    /// <summary>
    /// Set the weapon model using an existing or newly instantiated disk card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    /// <param name="weapon">The weapon model to display.</param>
    public static void SetWeaponMesh(this CardAnimationController anim, DiskCardWeapon weapon)
    {
        (anim as DiskCardAnimationController ?? anim.GetComponent<DiskCardAnimationController>() ?? anim.Card.Instantiate<DiskCardAnimationController>()).SetWeaponMesh(weapon);
    }
    /// <summary>
    /// Play the weapon show animation using an existing or newly instantiated disk card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    public static void ShowWeaponAnim(this CardAnimationController anim)
    {
        (anim as DiskCardAnimationController ?? anim.GetComponent<DiskCardAnimationController>() ?? anim.Card.Instantiate<DiskCardAnimationController>()).ShowWeaponAnim();
    }
    /// <summary>
    /// Play the weapon hide animation using an existing or newly instantiated disk card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    public static void HideWeaponAnim(this CardAnimationController anim)
    {
        (anim as DiskCardAnimationController ?? anim.GetComponent<DiskCardAnimationController>() ?? anim.Card.Instantiate<DiskCardAnimationController>()).HideWeaponAnim();
    }
    /// <summary>
    /// Aim the weapon using an existing or newly instantiated disk card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    /// <param name="target">The world position to aim the weapon at.</param>
    public static void AimWeaponAnim(this CardAnimationController anim, Vector3 target)
    {
        (anim as DiskCardAnimationController ?? anim.GetComponent<DiskCardAnimationController>() ?? anim.Card.Instantiate<DiskCardAnimationController>()).AimWeaponAnim(target);
    }
    /// <summary>
    /// Play the expansion animation using an existing or newly instantiated disk card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    /// <param name="immediate">Whether to show the expanded state immediately.</param>
    public static void Expand(this CardAnimationController anim, bool immediate = false)
    {
        (anim as DiskCardAnimationController ?? anim.GetComponent<DiskCardAnimationController>() ?? anim.Card.Instantiate<DiskCardAnimationController>()).Expand(immediate);
    }
    /// <summary>
    /// Play the contraction animation using an existing or newly instantiated disk card animation controller.
    /// </summary>
    /// <param name="anim">The card animation controller whose card should perform the effect.</param>
    public static void Contract(this CardAnimationController anim)
    {
        (anim as DiskCardAnimationController ?? anim.GetComponent<DiskCardAnimationController>() ?? anim.Card.Instantiate<DiskCardAnimationController>()).Contract();
    }
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(BountyHunter), nameof(BountyHunter.Awake));
        yield return AccessTools.Method(typeof(ChessboardEnemyBattleSequencer), nameof(ChessboardEnemyBattleSequencer.GlitchOutCard));
        yield return AccessTools.Method(typeof(DiskTalkingCard), nameof(DiskTalkingCard.SetWeaponMesh));
        yield return AccessTools.Method(typeof(FishHookGrab), nameof(FishHookGrab.SetHookTargetSlot));
        yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeStartSniperAbility));
        yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeAimSniperAbility));
        yield return AccessTools.Method(typeof(PlayerHand), nameof(PlayerHand.OnCardSelected));
        yield return AccessTools.Method(typeof(Sentry), nameof(Sentry.Awake));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(DiskDriveModSequencer), nameof(DiskDriveModSequencer.ModifyCardSequence)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(LeshyGoodbyeBattleSequencer), nameof(LeshyGoodbyeBattleSequencer.EndSceneSequence)));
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
        for (int i = 1; i < codes.Count; i++)
        {
            if (codes[i - 1].opcode != OpCodes.Isinst || codes[i - 1].operand is not Type castType || !typeof(CardAnimationController).IsAssignableFrom(castType) ||
                codes[i].operand is not MethodInfo original || !typeof(CardAnimationController).IsAssignableFrom(original.DeclaringType) || (codes[i].opcode != OpCodes.Call && codes[i].opcode != OpCodes.Callvirt))
            {
                continue;
            }
            MethodInfo replacement = AccessTools.Method(typeof(CardAnimationControllerExtensions), original.Name);
            if (replacement != null)
            {
                codes[i - 1].opcode = OpCodes.Nop;
                codes[i - 1].operand = null;
                codes[i].opcode = OpCodes.Call;
                codes[i].operand = replacement;
            }
        }
        return codes;
    }
}

/// <summary>
/// Patches for initializing 3d card animation controllers and synchronizing their intended renderer Y positions.
/// </summary>
[HarmonyPatch(typeof(CardAnimationController3D))]
public static class CardAnimationControllerPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController3D.Awake))]
    private static bool Awake(CardAnimationController3D __instance)
    {
        return __instance.cardRenderer != null;
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController3D.SetRendererYPos))]
    private static void SetRendererYPos(CardAnimationController3D __instance, float yPos)
    {
        foreach (CardAnimationController3D anim in __instance.GetComponents<CardAnimationController3D>())
        {
            anim.intendedRendererYPos = yPos;
        }
    }
}
