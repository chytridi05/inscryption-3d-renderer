using HarmonyLib;
using System.Collections;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(BoardManager3D))]
internal static class BoardManagerPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(BoardManager3D.Initialize))]
    private static IEnumerator Initialize(IEnumerator original, BoardManager3D __instance)
    {
        yield return original;
        if (Singleton<WizardPortraitSlotManager>.Instance == null || __instance is MagnificusBoardManager)
        {
            yield break;
        }
        Singleton<WizardPortraitSlotManager>.Instance.SetSlotsShown(shown: true);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(BoardManager3D.CleanUp))]
    private static IEnumerator CleanUp(IEnumerator original, BoardManager3D __instance)
    {
        yield return original;
        if (Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            yield break;
        }
        foreach (WizardBattlePortraitSlot slot in Singleton<WizardPortraitSlotManager>.Instance.playerSlots)
        {
            if (slot.WizardPortrait != null)
            {
                slot.WizardPortrait.CleanUpAndDestroy();
            }
        }
        foreach (WizardBattlePortraitSlot slot in Singleton<WizardPortraitSlotManager>.Instance.opponentSlots)
        {
            if (slot.WizardPortrait != null)
            {
                slot.WizardPortrait.CleanUpAndDestroy();
            }
        }
        Singleton<WizardPortraitSlotManager>.Instance.SetSlotsShown(shown: false);
    }
}
