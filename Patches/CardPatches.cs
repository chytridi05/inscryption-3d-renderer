using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
internal static class CardPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager != null && manager.TryGetMainRenderBinding(out CardAnimationController anim, out _))
        {
            __result = anim;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager != null && manager.TryGetMainRenderBinding(out _, out RenderStatsLayer layer))
        {
            __result = layer;
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        if (info != null)
        {
            CardAnimationControllerManager.GetOrCreate(__instance, info)?.SetInfo(info);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.RenderCard))]
    private static void RenderCard(Card __instance)
    {
        __instance.GetComponent<CardAnimationControllerManager>()?.RenderAuxiliaryLayers(__instance.RenderInfo);
        if (__instance is PlayableCard card)
        {
            WizardBattlePortraitSlotPatches.RefreshVisibleAbilities(card);
        }
    }
    [HarmonyPrefix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.UnassignFromSlot))]
    private static void CapturePortraitSlot(PlayableCard __instance, out WizardBattlePortraitSlot __state)
    {
        __state = null;
        WizardPortraitSlotManager manager = Singleton<WizardPortraitSlotManager>.Instance;
        if (manager != null && __instance.OnBoard && __instance.Slot.Card == __instance)
        {
            __state = manager.GetPortraitSlotForCardSlot(__instance.Slot);
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.UnassignFromSlot))]
    private static void UnassignFromSlot(WizardBattlePortraitSlot __state)
    {
        if (__state != null && __state.CardSlot != null && __state.CardSlot.Card == null)
        {
            WizardBattlePortraitSlotPatches.ReleasePortrait(__state);
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.SetInfo))]
    private static void RefreshWizardPortraitPanel(PlayableCard __instance)
    {
        WizardPortraitSlotManager manager = Singleton<WizardPortraitSlotManager>.Instance;
        if (manager == null || !__instance.OnBoard)
        {
            return;
        }
        WizardBattlePortraitSlot slot = manager.GetPortraitSlotForCardSlot(__instance.Slot);
        WizardBattlePortraitSlotPatches.ShowStatsPanelForCurrentCard(slot);
    }
}
