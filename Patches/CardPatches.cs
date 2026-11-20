using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
internal static class CardPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        __result = manager.Anim;
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        __result = manager.StatsLayer;
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        manager.SetInfo(info);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.RenderCard))]
    private static void RenderCard(Card __instance)
    {
        RenderStatsLayer layer = __instance.StatsLayer;
        foreach (RenderStatsLayer item in __instance.GetComponentsInChildren<RenderStatsLayer>(true))
        {
            if (item.enabled && item != layer && item.Renderer != layer.Renderer)
            {
                item.RenderCard(__instance.RenderInfo);
            }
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
        if (manager == null || !__instance.OnBoard || __instance.Slot.IsPlayerSlot)
        {
            return;
        }
        WizardBattlePortraitSlot slot = manager.GetPortraitSlotForCardSlot(__instance.Slot);
        if (WizardBattlePortraitSlotPatches.HasPortraitFor(slot, __instance))
        {
            slot.ShowStatsPanel();
        }
    }
}
