using HarmonyLib;
using Pixelplacement;
using System.Collections;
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
        MethodInfo insert = SymbolExtensions.GetMethodInfo(() => CardExtensions.Validate<CardAnimationController3D>((CardAnimationController3D)null)).GetGenericMethodDefinition();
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
        __instance.Card.Validate<PaperCardAnimationController>().PlaySacrificeSound();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetShielded))]
    private static void SetShielded(CardAnimationController __instance, bool shielded)
    {
        __instance.Card.Validate<DiskCardAnimationController>().SetShielded(shielded);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetOverclocked))]
    private static void SetOverclocked(CardAnimationController __instance, bool overclocked)
    {
        __instance.Card.Validate<DiskCardAnimationController>().SetOverclocked(overclocked);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetExplosive))]
    private static void SetExplosive(CardAnimationController __instance, bool explosive)
    {
        __instance.Card.Validate<DiskCardAnimationController>().SetExplosive(explosive);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ClearLatchAbility))]
    private static IEnumerator ClearLatchAbility(IEnumerator original, CardAnimationController __instance)
    {
        yield return original;
        yield return __instance.Card.Validate<DiskCardAnimationController>().ClearLatchAbility();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ShowLatchAbility))]
    private static void ShowLatchAbility(CardAnimationController __instance)
    {
        __instance.Card.Validate<DiskCardAnimationController>().ShowLatchAbility();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayLandOnBoardEffects))]
    private static void PlayLandOnBoardEffects(CardAnimationController __instance)
    {
        __instance.Card.Validate<PaperCardAnimationController>().PlayLandOnBoardEffects();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlaySacrificeParticles))]
    private static void PlaySacrificeParticles(CardAnimationController __instance)
    {
        __instance.Card.Validate<PaperCardAnimationController>().PlaySacrificeParticles();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayTransformAnimation))]
    private static void PlayTransformAnimation(CardAnimationController __instance)
    {
    }
    [HarmonyPostfix, HarmonyPatch(typeof(CardAnimationController), nameof(CardAnimationController.PlayAttackAnimation))]
    private static void PlayAttackAnimation(CardAnimationController __instance, bool attackPlayer, CardSlot targetSlot)
    {
        WizardCardAnimationController anim = __instance as WizardCardAnimationController;
        if (anim != null && anim.WizardPortrait == null)
        {
            AudioController.Instance.PlaySound3D("wizard_cast", MixerGroup.TableObjectsSFX, __instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.5f;
            GameObject projectile = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/Wizard3DProjectile"));
            projectile.transform.position = __instance.transform.position;
            Color color;
            GemType gemType = __instance.Card.Info.gemsCost != null ? __instance.Card.Info.gemsCost.FirstOrDefault() : default;
            switch (gemType)
            {
                default:
                    color = GameColors.Instance.limeGreen;
                    break;
                case GemType.Orange:
                    color = GameColors.Instance.gold;
                    break;
                case GemType.Blue:
                    color = GameColors.Instance.brightBlue;
                    break;
            }
            projectile.GetComponent<Renderer>().material.color = color;
            if (Singleton<WizardPortraitSlotManager>.Instance != null)
            {
                WizardBattlePortraitSlot projectileTargetSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(targetSlot);
                Vector3 projectileDestination;
                if (attackPlayer)
                {
                    projectileDestination = projectileTargetSlot.transform.position + Vector3.up * 5f;
                }
                else if (projectileTargetSlot.WizardPortrait != null)
                {
                    projectileDestination = projectileTargetSlot.WizardPortrait.ProjectileImpactPoint;
                }
                else
                {
                    projectileDestination = projectileTargetSlot.transform.position + Vector3.up * 5.5f + Vector3.forward * 2.43f;
                }
                Tween.Position(projectile.transform, projectileDestination, 0.075f, 0f, Tween.EaseLinear, Tween.LoopType.None, null, delegate
                {
                    __instance.OnAttackImpact();
                    projectileTargetSlot.PlayProjectileImpact(projectileDestination, gemType);
                    Tween.LocalScale(projectile.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn);
                    UnityEngine.Object.Destroy(projectile.gameObject, 0.2f);
                });
            }
            else
            {
                Vector3 projectileDestination;
                if (attackPlayer)
                {
                    projectileDestination = targetSlot.transform.position + Vector3.up * 5f;
                }
                else
                {
                    projectileDestination = targetSlot.transform.position;
                }
                Tween.Position(projectile.transform, projectileDestination, 0.075f, 0f, Tween.EaseLinear, Tween.LoopType.None, null, delegate
                {
                    __instance.OnAttackImpact();
                    AudioController.Instance.PlaySound3D("wizard_projectileimpact", MixerGroup.TableObjectsSFX, projectileDestination, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
                    Singleton<CameraEffects>.Instance.Shake(0.08f, 0.25f);
                    Tween.LocalScale(projectile.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn);
                    UnityEngine.Object.Destroy(projectile.gameObject, 0.2f);
                });
            }
        }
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
