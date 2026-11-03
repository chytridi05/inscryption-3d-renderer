using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattlePortraitSlot))]
internal static class WizardBattlePortraitSlotPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardResolve))]
    private static void RespondsToOtherCardResolve(PlayableCard otherCard, ref bool __result)
    {
        __result &= otherCard.Info.temple == CardTemple.Wizard;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.OnOtherCardResolve), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> OnOtherCardResolve(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo original = AccessTools.Method(typeof(MagnificusDuelDisk), nameof(MagnificusDuelDisk.OnCardPlayed));
        MethodInfo replacement = AccessTools.Method(typeof(WizardBattlePortraitSlotPatches), nameof(OnCardPlayed));
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(original))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = replacement;
            }
            yield return instruction;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardDie))]
    private static void RespondsToOtherCardDie(PlayableCard card, ref bool __result)
    {
        __result &= card.Info.temple == CardTemple.Wizard;
    }
    private static void OnCardPlayed(MagnificusDuelDisk instance)
    {
        if (instance != null)
        {
            instance.OnCardPlayed();
            return;
        }
        AudioController.Instance.PlaySound3D("dueldisk_card_played", MixerGroup.TableObjectsSFX, Singleton<BoardManager>.Instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.8f;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.PlayAttackAnimation))]
    private static IEnumerable<CodeInstruction> PlayAttackAnimation(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo original1 = AccessTools.PropertyGetter(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.WizardPortrait));
        MethodInfo original2 = AccessTools.PropertyGetter(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.ProjectileImpactPoint));
        MethodInfo replacement = AccessTools.Method(typeof(WizardBattlePortraitSlotPatches), nameof(ProjectileImpactPoint));
        for (int i = 0; i + 1 < codes.Count; i++)
        {
            if (!codes[i].Calls(original1) || !codes[i + 1].Calls(original2))
            {
                continue;
            }
            codes[i].opcode = OpCodes.Nop;
            codes[i].operand = null;
            codes[i + 1].opcode = OpCodes.Call;
            codes[i + 1].operand = replacement;
        }
        return codes;
    }
    private static Vector3 ProjectileImpactPoint(WizardBattlePortraitSlot slot)
    {
        if (slot.WizardPortrait != null)
        {
            return slot.WizardPortrait.ProjectileImpactPoint;
        }
        return slot.CardSlot.Card != null ? slot.CardSlot.Card.transform.position : slot.CardSlot.transform.position;
    }
}
