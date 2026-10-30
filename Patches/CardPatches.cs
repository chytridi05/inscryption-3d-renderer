using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardPatches
{
    public static void Enable(this Card card, CardTemple temple)
    {
        CardAnimationController3D anim = card.GetAnim(temple);
        switch (temple)
        {
            case CardTemple.Nature:
                card.OnEnable(anim as PaperCardAnimationController);
                break;
            case CardTemple.Undead:
                card.OnEnable(anim as GravestoneCardAnimationController);
                break;
            case CardTemple.Tech:
                card.OnEnable(anim as DiskCardAnimationController);
                break;
            case CardTemple.Wizard:
                card.OnEnable(anim as WizardCardAnimationController);
                break;
        }
    }
    public static void Disable(this Card card)
    {
        CardAnimationController3D anim = card.GetAnim();
        if (anim == null)
        {
            return;
        }
        anim.enabled = false;
        card.OnDisable(anim as PaperCardAnimationController);
        card.OnDisable(anim as GravestoneCardAnimationController);
        card.OnDisable(anim as DiskCardAnimationController);
        card.OnDisable(anim as WizardCardAnimationController);
    }
    public static void SyncTemple(this Card card) => card.SetCurrentTemple(card.Info.temple);
    public static void SetCurrentTemple(this Card card, CardTemple temple)
    {
        card.Disable();
        card.Enable(temple);
    }
    public static CardAnimationController3D GetAnim(this Card card) => card.GetComponents<CardAnimationController3D>().First(x => x.enabled);
    public static CardAnimationController3D GetAnim(this Card card, CardTemple temple)
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return card.OnAwake(card.GetComponent<PaperCardAnimationController>());
            case CardTemple.Undead:
                return card.OnAwake(card.GetComponent<GravestoneCardAnimationController>());
            case CardTemple.Tech:
                return card.OnAwake(card.GetComponent<DiskCardAnimationController>());
            case CardTemple.Wizard:
                return card.OnAwake(card.GetComponent<WizardCardAnimationController>());
        }
        return null;
    }
    public static RenderStatsLayer GetStatsLayer(this Card card) => card.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.enabled);
    public static RenderStatsLayer GetStatsLayer(this Card card, CardTemple temple)
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return card.GetAnim(temple).GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => (x as CanvasRenderStatsLayer) == null);
            case CardTemple.Undead:
                return card.GetAnim(temple).GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
            case CardTemple.Tech:
                return card.GetAnim(temple).GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
            case CardTemple.Wizard:
                return card.GetAnim(temple).GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        }
        return null;
    }
    public static CardTemple GetCurrentTemple(this Card card) => card.GetAnim().GetCurrentTemple();
    public static CardTemple GetCurrentTemple(this CardAnimationController3D anim)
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
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.GetAnim();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.GetStatsLayer();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __instance.SetCurrentTemple(info.temple);
    }
}
