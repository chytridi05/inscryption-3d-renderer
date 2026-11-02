using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattlePortraitSlot))]
internal static class WizardBattlePortraitSlotPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardResolve))]
    private static void RespondsToOtherCardResolve(PlayableCard otherCard, ref bool __result)
    {
        __result = __result && otherCard.Info.temple == CardTemple.Wizard;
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
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardResolve))]
    private static void RespondsToOtherCardDie(PlayableCard card, ref bool __result)
    {
        __result = __result && card.Info.temple == CardTemple.Wizard;
    }
    private static void OnCardPlayed(PlayableCard otherCard)
    {
        if (Singleton<MagnificusDuelDisk>.Instance != null)
        {
            Singleton<MagnificusDuelDisk>.Instance.OnCardPlayed();
            return;
        }
        AudioController.Instance.PlaySound3D("dueldisk_card_played", MixerGroup.TableObjectsSFX, otherCard.Slot.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.8f;
    }
}
