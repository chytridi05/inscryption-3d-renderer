using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattle3DPortrait))]
internal static class WizardBattlePortraitPatches
{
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
        if (__instance.anim != null && slot != null && (attackPlayer ? SaveManager.SaveFile.IsMagnificus : portrait != null))
        {
            return true;
        }
        __instance.projectileImpactCallback = impactCallback;
        __instance.projectileTargetSlot = slot;
        if (!attackPlayer && portrait != null)
        {
            __instance.projectileDestination = portrait.ProjectileImpactPoint;
        }
        else if (slot != null)
        {
            float scale = slot.transform.TransformVector(Vector3.up).magnitude;
            __instance.projectileDestination = slot.transform.position + Vector3.up * (5f * scale);
        }
        else if (target != null)
        {
            Transform quad = target.transform.Find("Quad");
            float scale = quad != null ? quad.TransformVector(Vector3.right).magnitude / 6.967659f : 1f;
            __instance.projectileDestination = target.transform.position + Vector3.up * (5f * scale);
        }
        else
        {
            __instance.projectileDestination = __instance.projectileSpawnPoint.position;
        }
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
            return instructions.MethodReplacer(original, AccessTools.Method(typeof(ProjectileImpactPatch), nameof(PlayProjectileImpact)));
        }
        private static void PlayProjectileImpact(WizardBattlePortraitSlot slot, Vector3 position, GemType gemType)
        {
            if (slot != null)
            {
                slot.PlayProjectileImpact(position, gemType);
            }
            else
            {
                AudioController.Instance.PlaySound3D("wizard_projectileimpact", MixerGroup.TableObjectsSFX, position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
            }
        }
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