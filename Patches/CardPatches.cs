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
        Type type = null;
        switch (info.temple)
        {
            case CardTemple.Nature:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantCardAnimationController) : typeof(PaperCardAnimationController);
                break;
            case CardTemple.Undead:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantGravestoneCardAnimationController) : typeof(GravestoneCardAnimationController);
                break;
            case CardTemple.Tech:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantDiskCardAnimationController) : typeof(DiskCardAnimationController);
                break;
            case CardTemple.Wizard:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantWizardCardAnimationController) : typeof(WizardCardAnimationController);
                break;
        }
        manager.SetAnim(type);

        //CardAnimationController3D anim = __instance.Anim();
        //if (anim == null)
        //{
        //    return;
        //}
        //if (__instance.RenderInfo.baseInfo == null)
        //{
        //    __instance.RenderInfo.baseInfo = info;
        //    __instance.RenderInfo.baseInfo.temple = anim.Temple();
        //    if (anim.Giant())
        //    {
        //        if (!__instance.RenderInfo.baseInfo.HasTrait(Trait.Giant))
        //        {
        //            __instance.RenderInfo.baseInfo.traits.Add(Trait.Giant);
        //        }
        //    }
        //    else
        //    {
        //        if (__instance.RenderInfo.baseInfo.HasTrait(Trait.Giant))
        //        {
        //            __instance.RenderInfo.baseInfo.traits.Remove(Trait.Giant);
        //        }
        //    }
        //}
        //if (__instance.RenderInfo.baseInfo.temple == CardTemple.Wizard && info.temple == CardTemple.Wizard)
        //{
        //    (anim as WizardCardAnimationController).OnSetInfo(info);
        //}
        //__instance.SetAnim(info.temple, info.HasTrait(Trait.Giant));
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.RenderCard))]
    private static void RenderCard(Card __instance)
    {
        RenderStatsLayer layer = __instance.StatsLayer;
        foreach (RenderStatsLayer item in __instance.GetComponentsInChildren<RenderStatsLayer>().Where(x => x.enabled && x != layer))
        {
            layer.RenderCard(__instance.RenderInfo);
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.UnassignFromSlot))]
    private static void UnassignFromSlot(PlayableCard __instance)
    {
        if (Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            return;
        }
        if (__instance.OnBoard)
        {
            WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(__instance.Slot);
            if (portraitSlot.WizardPortrait != null)
            {
                portraitSlot.WizardPortrait.CleanUpAndDestroy();
            }
        }
    }
}
