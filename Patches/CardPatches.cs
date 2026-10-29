using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardPatches
{
    public static void OnEnable(this Card card, CardAnimationController anim)
    {
        if (anim == null)
        {
            return;
        }
        card.OnEnable(anim as WizardCardAnimationController);
        card.OnEnable(anim as PaperCardAnimationController);
        card.OnEnable(anim as DiskCardAnimationController);
        card.OnEnable(anim as GravestoneCardAnimationController);
    }
    public static void OnDisable(this Card card, CardAnimationController anim)
    {
        if (anim == null)
        {
            return;
        }
        card.OnDisable(anim as WizardCardAnimationController);
        card.OnDisable(anim as PaperCardAnimationController);
        card.OnDisable(anim as DiskCardAnimationController);
        card.OnDisable(anim as GravestoneCardAnimationController);
    }
    public static void SyncTemple(this Card card) => card.SetCurrentTemple(card.Info.temple);
    public static void SetCurrentTemple(this Card card, CardTemple temple)
    {
        if (card.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        CardAnimationController anim = card.GetCurrentAnim();
        anim.enabled = false;
        card.OnDisable(anim);
        anim = card.GetComponents<CardAnimationController3D>().First(x => x.GetCurrentTemple() == temple);
        anim.enabled = true;
        card.OnEnable(anim);
    }
    public static CardAnimationController GetCurrentAnim(this Card card) => card.GetComponents<CardAnimationController3D>().First(x => x.enabled == true);
    public static RenderStatsLayer GetCurrentStatsLayer(this Card card) => card.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == card.GetCurrentTemple());
    public static CardTemple GetCurrentTemple(this Card card) => card.GetCurrentAnim().GetCurrentTemple();
    public static CardTemple GetCurrentTemple(this CardAnimationController anim)
    {
        if (anim is WizardCardAnimationController)
        {
            return CardTemple.Wizard;
        }
        else if (anim is PaperCardAnimationController)
        {
            return CardTemple.Nature;
        }
        else if (anim is DiskCardAnimationController)
        {
            return CardTemple.Tech;
        }
        return CardTemple.Undead;
    }
    public static CardTemple GetCurrentTemple(this RenderStatsLayer layer)
    {
        if (layer is CanvasRenderStatsLayer)
        {
            return CardTemple.Wizard;
        }
        else if (layer is PaperRenderStatsLayer)
        {
            return CardTemple.Nature;
        }
        else if (layer is DiskRenderStatsLayer)
        {
            return CardTemple.Tech;
        }
        return CardTemple.Undead;
    }
    public static void SetParentRel(this Transform transform, Transform parent, Transform originalRoot, Transform newRoot)
    {
        transform.SetParent(originalRoot, true);
        transform.SetParent(newRoot, false);
        transform.SetParent(parent, true);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.GetCurrentAnim();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.GetCurrentStatsLayer();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        __instance.SetCurrentTemple(info.temple);
    }
}
