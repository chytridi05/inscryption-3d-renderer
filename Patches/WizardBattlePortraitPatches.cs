using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattle3DPortrait))]
internal static class WizardBattlePortraitPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattle3DPortrait.Awake))]
    private static void Awake(WizardBattle3DPortrait __instance) => MagePortraitMotion.Attach(__instance);

    [HarmonyPrefix, HarmonyPatch(nameof(WizardBattle3DPortrait.PlayHitAnimation))]
    private static bool PlayHitAnimation(WizardBattle3DPortrait __instance)
    {
        if (!__instance.TryGetComponent(out MagePortraitMotion motion))
            return true;
        motion.Hit();
        return false;
    }

    [HarmonyPrefix, HarmonyPatch(nameof(WizardBattle3DPortrait.PlayDeathAnimation))]
    private static void PlayDeathAnimation(WizardBattle3DPortrait __instance) => __instance.GetComponent<MagePortraitMotion>()?.ResetPose();

    [HarmonyPatch(typeof(CardAnimationController), nameof(CardAnimationController.PlayAttackAnimation), typeof(bool), typeof(CardSlot), typeof(Action))]
    private static class MageCardAttack
    {
        [HarmonyPrefix]
        private static bool Prefix(CardAnimationController __instance, bool attackPlayer, CardSlot targetSlot, Action impactCallback)
        {
            if (__instance is not WizardCardAnimationController wizard || !CanAnimate(wizard.WizardPortrait)
                || !wizard.WizardPortrait.TryGetComponent(out MagePortraitMotion motion))
                return true;

            // Vanilla stores one callback per card. Keep the caller's callback with its own shot.
            // Flying uses the direct-attack pose even when a Reach card intercepts it.
            if (attackPlayer && targetSlot != null && wizard.PlayableCard != null)
                attackPlayer = wizard.PlayableCard.CanAttackDirectly(targetSlot);
            wizard.WizardPortrait.PlayAttackAnimation(motion.TrackImpact(wizard, impactCallback), attackPlayer, targetSlot);
            return false;
        }
    }

    internal static bool CanAnimate(WizardBattle3DPortrait portrait)
    {
        return portrait != null && portrait.anim != null && portrait.anim.isActiveAndEnabled;
    }
    [HarmonyPrefix, HarmonyPatch(nameof(WizardBattle3DPortrait.PlayAttackAnimation))]
    private static bool PlayAttackAnimation(WizardBattle3DPortrait __instance, Action impactCallback, bool attackPlayer, CardSlot target)
    {
        if (__instance.anim != null && !CanAnimate(__instance))
        {
            return false;
        }
        WizardPortraitSlotManager manager = Singleton<WizardPortraitSlotManager>.Instance;
        WizardBattlePortraitSlot slot = manager != null && target != null ? manager.GetPortraitSlotForCardSlot(target) : null;
        WizardBattle3DPortrait portrait = slot != null && WizardBattlePortraitSlotPatches.HasPortraitFor(slot, target.Card) ? slot.WizardPortrait : null;
        bool scripted = __instance.TryGetComponent(out MagePortraitMotion motion);
        if (!scripted && __instance.anim != null && slot != null && (attackPlayer ? SaveManager.SaveFile.IsMagnificus : portrait != null))
        {
            return true;
        }
        Vector3 destination;
        if (!attackPlayer && portrait != null)
        {
            destination = portrait.ProjectileImpactPoint;
        }
        else if (slot != null)
        {
            float scale = slot.transform.TransformVector(Vector3.up).magnitude;
            destination = slot.transform.position + Vector3.up * (5f * scale);
        }
        else if (target != null)
        {
            Transform quad = target.transform.Find("Quad");
            float scale = quad != null ? quad.TransformVector(Vector3.right).magnitude / 6.967659f : 1f;
            destination = target.transform.position + Vector3.up * (5f * scale);
        }
        else
        {
            destination = __instance.projectileSpawnPoint.position;
        }
        if (scripted)
        {
            motion.Attack(__instance, impactCallback, slot, destination);
            return false;
        }
        __instance.projectileImpactCallback = impactCallback;
        __instance.projectileTargetSlot = slot;
        __instance.projectileDestination = destination;
        if (__instance.anim != null)
        {
            __instance.anim.SetTrigger("attack");
        }
        return false;
    }
    [HarmonyPatch]
    private static class ProjectileImpactPatch
    {
        [HarmonyTargetMethod]
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(AccessTools.Inner(typeof(WizardBattle3DPortrait), "<>c__DisplayClass22_0"), "<OnFireProjectileKeyframe>b__0");
        }
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo original = AccessTools.Method(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.PlayProjectileImpact));
            return instructions.MethodReplacer(original, AccessTools.Method(typeof(WizardBattlePortraitPatches), nameof(PlayProjectileImpact)));
        }
    }
    internal static void PlayProjectileImpact(WizardBattlePortraitSlot slot, Vector3 position, GemType gemType)
    {
        if (slot != null)
            slot.PlayProjectileImpact(position, gemType);
        else
            AudioController.Instance.PlaySound3D("wizard_projectileimpact", MixerGroup.TableObjectsSFX, position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(WizardBattle3DPortrait.OnFireProjectileKeyframe))]
    private static IEnumerable<CodeInstruction> OnFireProjectileKeyframe(IEnumerable<CodeInstruction> instructions)
    {
        FieldInfo field = AccessTools.Field(typeof(GameColors), nameof(GameColors.limeGreen));
        foreach (CodeInstruction item in instructions)
        {
            yield return item;
            if (item.LoadsField(field))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.gemType)));
                yield return CodeInstruction.CallClosure<Func<Color, GemType, Color>>((color, gemType) =>
                {
                    return gemType == GemType.Green ? color : GameColors.Instance.lightGray;
                });
            }
        }
    }
}
