using HarmonyLib;
using System.Collections;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(BoardManager))]
internal static class BoardManagerPatches
{
    [HarmonyPostfix, HarmonyPatch(typeof(BoardManager3D), nameof(BoardManager3D.Initialize))]
    private static IEnumerator Initialize(IEnumerator original, BoardManager3D __instance)
    {
        yield return original;
        if (Singleton<WizardPortraitSlotManager>.Instance == null || __instance is MagnificusBoardManager)
        {
            yield break;
        }
        Singleton<WizardPortraitSlotManager>.Instance.SetSlotsShown(shown: true);
    }
    [HarmonyPostfix, HarmonyPatch(typeof(BoardManager3D), nameof(BoardManager3D.CleanUp))]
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
    [HarmonyPostfix, HarmonyPatch(nameof(BoardManager.AssignCardToSlot))]
    private static IEnumerator AssignCardToSlot(IEnumerator original, PlayableCard card, CardSlot slot, float transitionDuration = 0.1f, Action tweenCompleteCallback = null, bool resolveTriggers = true)
    {
        yield return original;
        WizardCardAnimationController anim = card.Anim() as WizardCardAnimationController;
        if (anim == null || anim.WizardPortrait == null)
        {
            yield break;
        }
        WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(card.Slot);
        if (portraitSlot.WizardPortrait != null)
        {
            portraitSlot.WizardPortrait = null;
        }
        portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(slot);
        if (portraitSlot.WizardPortrait != null)
        {
            portraitSlot.WizardPortrait = null;
        }
        portraitSlot.WizardPortrait = anim.WizardPortrait;
        anim.WizardPortrait.transform.SetParent(portraitSlot.transform, worldPositionStays: true);
    }
}
