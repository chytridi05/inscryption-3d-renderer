using HarmonyLib;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for resolving wizard battle portraits and projectile targets across card temples.
/// </summary>
[HarmonyPatch(typeof(WizardBattlePortraitSlot))]
internal static class WizardBattlePortraitSlotPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardResolve)), HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardDie))]
    private static void RespondsToOtherCard(PlayableCard __0, ref bool __result)
    {
        __result &= __0.Anim() is WizardCardAnimationController;
    }
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.OnOtherCardResolve))]
    private static IEnumerator OnOtherCardResolve(IEnumerator original, WizardBattlePortraitSlot __instance, PlayableCard otherCard)
    {
        if (SaveManager.SaveFile.IsMagnificus)
        {
            yield return original;
            yield break;
        }
        if (otherCard.Dead)
        {
            __instance.queueCardAnim.Play("hidden", 0, 0f);
            AudioController.Instance.PlaySound2D("glitch", MixerGroup.None, 0.6f);
            Singleton<UIManager>.Instance.Effects.GetEffect<ScreenGlitchEffect>().SetIntensity(1f, 0.1f);
            yield break;
        }
        if (__instance.cardSlot.IsPlayerSlot)
        {
            AudioController.Instance.PlaySound3D("dueldisk_card_played", MixerGroup.TableObjectsSFX, Singleton<BoardManager>.Instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.8f;
            yield return new WaitForSeconds(0.25f);
        }
        __instance.SummonPortraitForCard(otherCard);
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(WizardBattlePortraitSlot.SummonAnimation), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> SummonAnimation(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method = AccessTools.Method(typeof(ResourceBank), nameof(ResourceBank.Get), new[] { typeof(string) }, new[] { typeof(GameObject) });
        MethodInfo operand = new Func<string, GameObject>(static x => ResourceBank.Get<GameObject>(x) ?? ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched")).Method;
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method))
            {
                codes[i].opcode = OpCodes.Call;
                codes[i].operand = operand;
            }
        }
        return codes;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.PlayAttackAnimation))]
    private static IEnumerable<CodeInstruction> PlayAttackAnimation(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo getter1 = AccessTools.PropertyGetter(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.WizardPortrait));
        MethodInfo getter2 = AccessTools.PropertyGetter(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.ProjectileImpactPoint));
        MethodInfo operand = new Func<WizardBattlePortraitSlot, Vector3>(static x =>
        {
            if (x.WizardPortrait != null)
            {
                return x.WizardPortrait.ProjectileImpactPoint;
            }
            return x.CardSlot.transform.position + Vector3.up * 1f;
        }).Method;
        for (int i = 0; i + 1 < codes.Count; i++)
        {
            if (codes[i].Calls(getter1) && codes[i + 1].Calls(getter2))
            {
                codes[i].opcode = OpCodes.Nop;
                codes[i].operand = null;
                codes[i + 1].opcode = OpCodes.Call;
                codes[i + 1].operand = operand;
            }
        }
        return codes;
    }
}
