using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardPatches
{
    public static void OnEnable(this CardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == anim.GetCurrentTemple()).enabled = true;
        foreach (Renderer renderer in cardRenderer.GetComponentsInChildren<Renderer>())
        {
            renderer.forceRenderingOff = false;
        }
    }
    public static void OnDisable(this CardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == anim.GetCurrentTemple()).enabled = false;
        foreach (Renderer renderer in cardRenderer.GetComponentsInChildren<Renderer>())
        {
            renderer.forceRenderingOff = true;
        }
    }
    public static void SyncTemple(this Card card) => card.SetCurrentTemple(card.Info.temple);
    public static void SetCurrentTemple(this Card card, CardTemple temple)
    {
        if (card.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        CardAnimationController3D anim = card.GetComponents<CardAnimationController3D>().First(x => x.enabled == true);
        anim.enabled = false;
        anim.OnDisable();
        switch (temple)
        {
            case CardTemple.Wizard:
                WizardCardAnimationController wizardCardAnim = card.GetComponent<WizardCardAnimationController>();
                wizardCardAnim.enabled = true;
                wizardCardAnim.OnEnable();
                break;
            case CardTemple.Nature:
                PaperCardAnimationController paperCardAnim = card.GetComponent<PaperCardAnimationController>();
                paperCardAnim.enabled = true;
                paperCardAnim.OnEnable();
                break;
            case CardTemple.Undead:
                GravestoneCardAnimationController gravestoneCardAnim = card.GetComponent<GravestoneCardAnimationController>();
                gravestoneCardAnim.enabled = true;
                gravestoneCardAnim.OnEnable();
                break;
            case CardTemple.Tech:
                DiskCardAnimationController diskCardAnim = card.GetComponent<DiskCardAnimationController>();
                diskCardAnim.enabled = true;
                diskCardAnim.OnEnable();
                break;
        }
    }
    public static CardTemple GetCurrentTemple(this Card card) => card.GetComponents<CardAnimationController3D>().First(x => x.enabled == true).GetCurrentTemple();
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
        switch (__instance.GetCurrentTemple())
        {
            case CardTemple.Nature:
                __result = __instance.GetComponent<PaperCardAnimationController>() ?? __result;
                break;
            case CardTemple.Undead:
                __result = __instance.GetComponent<GravestoneCardAnimationController>() ?? __result;
                break;
            case CardTemple.Tech:
                __result = __instance.GetComponent<DiskCardAnimationController>() ?? __result;
                break;
            case CardTemple.Wizard:
                __result = __instance.GetComponent<WizardCardAnimationController>() ?? __result;
                break;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        switch (__instance.GetCurrentTemple())
        {
            case CardTemple.Nature:
                __result = __instance.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(static x => x is not CanvasRenderStatsLayer) ?? __result;
                break;
            case CardTemple.Undead:
                __result = __instance.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true) ?? __result;
                break;
            case CardTemple.Tech:
                __result = __instance.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true) ?? __result;
                break;
            case CardTemple.Wizard:
                __result = __instance.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true) ?? __result;
                break;
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        __instance.SetCurrentTemple(info.temple);
    }
}
