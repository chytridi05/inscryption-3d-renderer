using HarmonyLib;
using Pixelplacement;
using System.Collections;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(BoardManager))]
internal static class BoardManagerPatches
{
    private static readonly Dictionary<PlayableCard, int> temporaryMoveCounts = new();
    [HarmonyPostfix, HarmonyPatch(typeof(BoardManager3D), nameof(BoardManager3D.CleanUp))]
    private static IEnumerator CleanUp(IEnumerator original, BoardManager3D __instance)
    {
        yield return original;
        WizardPortraitSlotManager manager = Singleton<WizardPortraitSlotManager>.Instance;
        if (manager == null)
        {
            yield break;
        }
        foreach (WizardBattlePortraitSlot slot in manager.playerSlots.Concat(manager.opponentSlots))
        {
            WizardBattlePortraitSlotPatches.ReleasePortrait(slot);
            slot.statsPanelParent.gameObject.SetActive(false);
            slot.queueCardParent.gameObject.SetActive(false);
            slot.glowSlotParent.gameObject.SetActive(false);
        }
        manager.SetSlotsShown(shown: false);
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(BoardManager.AssignCardToSlot), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> AssignCardRotation(IEnumerable<CodeInstruction> instructions)
    {
        return instructions.MethodReplacer(AccessTools.PropertyGetter(typeof(Transform), nameof(Transform.rotation)),
            AccessTools.Method(typeof(BoardManagerPatches), nameof(GetCardSlotRotation)));
    }
    private static Quaternion GetCardSlotRotation(Transform target)
    {
        Quaternion rotation = target.rotation;
        CardSlot slot = target.GetComponentInParent<CardSlot>();
        if (slot != null && !slot.IsPlayerSlot && slot.Card != null && slot.Card.Anim is GravestoneCardAnimationController && slot.opposingSlot != null &&
            Vector3.Dot(target.up, slot.opposingSlot.transform.GetChild(0).up) < 0f)
        {
            rotation *= Quaternion.Euler(0f, 0f, 180f);
        }
        return rotation;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(FishHookGrab), nameof(FishHookGrab.PullHook), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> PullHookRotation(IEnumerable<CodeInstruction> instructions)
    {
        return instructions.MethodReplacer(AccessTools.PropertySetter(typeof(Transform), nameof(Transform.eulerAngles)),
            AccessTools.Method(typeof(BoardManagerPatches), nameof(SetHookedCardRotation)));
    }
    private static void SetHookedCardRotation(Transform target, Vector3 angles)
    {
        if (target.GetComponent<PlayableCard>()?.Anim is not GravestoneCardAnimationController)
        {
            target.eulerAngles = angles;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(BoardManager.AssignCardToSlot))]
    private static IEnumerator AssignCardToSlot(IEnumerator original, PlayableCard card, CardSlot slot, float transitionDuration, bool resolveTriggers)
    {
        WizardPortraitSlotManager manager = Singleton<WizardPortraitSlotManager>.Instance;
        if (manager == null || slot == null || card == null)
        {
            yield return original;
            yield break;
        }

        CardSlot previousSlot = card.Slot;
        PlayableCard displacedCard = slot.Card;
        bool wasOnBoard = card.OnBoard && previousSlot.Card == card;
        using (original as IDisposable)
        {
            bool hasYield = original.MoveNext();
            if (card != null && slot != null && !card.Dead && card.OnBoard && card.Slot == slot && slot.Card == card)
            {
                WizardBattlePortraitSlot destination = manager.GetPortraitSlotForCardSlot(slot);
                bool spawnImmediately = previousSlot != slot && (wasOnBoard || !resolveTriggers || temporaryMoveCounts.ContainsKey(card));
                SynchronizeAssignedPortrait(destination, card, displacedCard, transitionDuration, spawnImmediately);
            }
            while (hasYield)
            {
                yield return original.Current;
                hasYield = original.MoveNext();
            }
        }
    }
    private static void SynchronizeAssignedPortrait(WizardBattlePortraitSlot destination, PlayableCard card, PlayableCard displacedCard, float transitionDuration, bool spawnImmediately)
    {
        WizardCardAnimationController anim = card.Anim as WizardCardAnimationController;
        WizardBattle3DPortrait portrait = anim != null ? anim.WizardPortrait : null;
        WizardBattlePortraitSlot previous = portrait != null ? portrait.GetComponentInParent<WizardBattlePortraitSlot>() : null;
        if (destination == null)
        {
            if (previous != null && previous.WizardPortrait == portrait)
            {
                WizardBattlePortraitSlotPatches.ReleasePortrait(previous);
            }
            else if (portrait != null)
            {
                WizardBattlePortraitSlotPatches.DestroyPortrait(portrait);
            }
            return;
        }

        if (destination.WizardPortrait != portrait)
        {
            if (displacedCard != null && temporaryMoveCounts.ContainsKey(displacedCard)
                && displacedCard.Anim is WizardCardAnimationController displacedAnim
                && displacedAnim.WizardPortrait != null && destination.WizardPortrait == displacedAnim.WizardPortrait)
            {
                SuspendPortrait(destination);
            }
            else
            {
                WizardBattlePortraitSlotPatches.ReleasePortrait(destination);
            }
        }
        if (portrait == null)
        {
            if (!spawnImmediately || anim == null)
            {
                return;
            }
            WizardBattlePortraitSlotPatches.SpawnPortraitImmediately(destination, card, card.Info);
        }
        else
        {
            if (destination.WizardPortrait == portrait && portrait.transform.parent == destination.transform)
            {
                return;
            }
            if (previous != null && previous != destination && previous.WizardPortrait == portrait)
            {
                WizardBattlePortraitSlotPatches.UnbindPortrait(previous);
            }
            destination.WizardPortrait = portrait;
            Transform model = portrait.transform;
            Quaternion localRotation = model.localRotation;
            Vector3 localScale = model.localScale;
            model.SetParent(destination.transform);
            model.localScale = localScale;
            portrait.gameObject.SetActive(true);
            Tween.LocalPosition(model, Vector3.zero, transitionDuration, 0.05f, Tween.EaseOut);
            Tween.Rotation(model, destination.transform.rotation * localRotation, transitionDuration, 0f, Tween.EaseOut);
            if (portrait.anim != null && !portrait.anim.gameObject.activeSelf)
            {
                portrait.PlaySpawnAnimation(immediate: true);
            }
        }

        if (destination.WizardPortrait != null && !destination.CardSlot.IsPlayerSlot)
        {
            destination.ShowStatsPanel();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(BoardManager.MoveAllCardsClockwise))]
    private static IEnumerator MoveAllCardsClockwise(IEnumerator original, BoardManager __instance)
    {
        if (Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            yield return original;
            yield break;
        }

        PlayableCard[] movingCards = __instance.AllSlots.Select(slot => slot.Card).ToArray();
        using (original as IDisposable)
        {
            // The first yield follows the clearing of all slots and precedes the first reassignment.
            if (original.MoveNext())
            {
                yield return FollowTemporaryMoves(original, movingCards, slotsCleared: true);
            }
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(StrafeSwap), nameof(StrafeSwap.DoStrafe))]
    private static IEnumerator PreserveSwapPortrait(IEnumerator original, StrafeSwap __instance, CardSlot toLeft, CardSlot toRight)
    {
        if (Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            yield return original;
            yield break;
        }

        using (original as IDisposable)
        {
            // Vanilla has selected the other card and is about to move the first one.
            if (original.MoveNext())
            {
                CardSlot swappedSlot = __instance.movingLeft ? toLeft : toRight;
                PlayableCard swappedCard = swappedSlot != null ? swappedSlot.Card : null;
                yield return FollowTemporaryMoves(original, new[] { swappedCard });
            }
        }
    }
    private static IEnumerator FollowTemporaryMoves(IEnumerator original, IEnumerable<PlayableCard> cards, bool slotsCleared = false)
    {
        List<(PlayableCard Card, WizardBattle3DPortrait Portrait)> moves = new();
        try
        {
            foreach (PlayableCard card in cards.Distinct())
            {
                if (card != null && card.Anim is WizardCardAnimationController anim)
                {
                    temporaryMoveCounts.TryGetValue(card, out int count);
                    temporaryMoveCounts[card] = count + 1;
                    moves.Add((card, anim.WizardPortrait));
                }
            }
            if (slotsCleared)
            {
                foreach ((PlayableCard _, WizardBattle3DPortrait portrait) in moves)
                {
                    WizardBattlePortraitSlot slot = portrait != null ? portrait.GetComponentInParent<WizardBattlePortraitSlot>() : null;
                    if (slot != null && slot.WizardPortrait == portrait && slot.CardSlot != null && slot.CardSlot.Card == null)
                    {
                        SuspendPortrait(slot);
                    }
                }
            }
            do
            {
                yield return original.Current;
            }
            while (original.MoveNext());
        }
        finally
        {
            foreach ((PlayableCard card, WizardBattle3DPortrait portrait) in moves)
            {
                if (temporaryMoveCounts[card] == 1)
                {
                    temporaryMoveCounts.Remove(card);
                    WizardBattlePortraitSlotPatches.ReleaseDetachedPortrait(portrait);
                }
                else
                {
                    temporaryMoveCounts[card]--;
                }
            }
        }
    }
    private static void SuspendPortrait(WizardBattlePortraitSlot slot)
    {
        WizardBattle3DPortrait portrait = WizardBattlePortraitSlotPatches.UnbindPortrait(slot);
        portrait.gameObject.SetActive(false);
    }
}