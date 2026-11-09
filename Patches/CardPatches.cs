using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
internal static class CardPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.Anim();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.StatsLayer();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        CardAnimationController3D anim = __instance.Anim();
        if (anim == null)
        {
            return;
        }
        if (__instance.RenderInfo.baseInfo.temple == CardTemple.Wizard && info.temple == CardTemple.Wizard)
        {
            (anim as WizardCardAnimationController).OnSetInfo(info);
        }
        __instance.SetAnim(info.temple, info.HasTrait(Trait.Giant));
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.RenderCard))]
    private static void RenderCard(Card __instance)
    {
        if (__instance.Info.temple != CardTemple.Nature)
        {
            RenderStatsLayer layer = __instance.StatsLayer(CardTemple.Nature);
            if (layer != null)
            {
                layer.RenderCard(__instance.RenderInfo);
            }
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
