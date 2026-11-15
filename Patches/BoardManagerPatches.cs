using HarmonyLib;
using Pixelplacement;
using System.Collections;
using UnityEngine;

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
    private static IEnumerator AssignCardToSlot(IEnumerator original, PlayableCard card, CardSlot slot, float transitionDuration, bool resolveTriggers)
    {
        CardAnimationControllerManager manager = card.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            yield return original;
            yield break;
        }
        CardSlot slot2 = card.Slot;
        WizardCardAnimationController anim = manager.GetAnim<WizardCardAnimationController>();
        if (anim != null && anim.WizardPortrait != null)
        {
            if (slot2 != null)
            {
                Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(slot2).WizardPortrait = null;
            }
            WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(slot);
            if (portraitSlot.WizardPortrait != null)
            {
                portraitSlot.WizardPortrait = null;
            }
            portraitSlot.WizardPortrait = anim.WizardPortrait;
            Quaternion localRotation = portraitSlot.WizardPortrait.transform.localRotation;
            anim.WizardPortrait.transform.parent = portraitSlot.transform;
            Tween.LocalPosition(anim.WizardPortrait.transform, Vector3.zero, transitionDuration, 0.05f, Tween.EaseOut, Tween.LoopType.None, null, delegate
            {
                card.Anim.PlayRiffleSound();
            });
            Tween.Rotation(anim.WizardPortrait.transform, portraitSlot.transform.rotation * localRotation, transitionDuration, 0f, Tween.EaseOut);
        }
        yield return original;
        if (Singleton<WizardPortraitSlotManager>.Instance != null && !resolveTriggers && slot2 != card.Slot)
        {
            foreach (WizardBattlePortraitSlot item in Singleton<WizardPortraitSlotManager>.Instance.playerSlots)
            {
                if (item.RespondsToOtherCardResolve(card))
                {
                    yield return item.OnOtherCardResolve(card);
                }
            }
            foreach (WizardBattlePortraitSlot item in Singleton<WizardPortraitSlotManager>.Instance.opponentSlots)
            {
                if (item.RespondsToOtherCardResolve(card))
                {
                    yield return item.OnOtherCardResolve(card);
                }
            }
        }
    }
}
