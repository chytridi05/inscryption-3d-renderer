using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardPatches
{
    public static void Enable(this Card card, CardTemple temple, bool giant = false)
    {
        CardAnimationController3D anim = card.GetAnim(temple);
        if (giant)
        {
            anim.cardRenderer.transform.localPosition = new(-1.67f, -0.52f, 0f);
            switch (temple)
            {
                case CardTemple.Nature:
                    anim.cardRenderer.transform.localScale = new(4.4f, 2.1f, 1f);
                    card.OnEnable(anim as GiantCardAnimationController);
                    break;
                case CardTemple.Undead:
                    anim.cardRenderer.transform.localScale = new(4.4f * 0.635f, 2.1f * 0.6350002f, 0.2000001f);
                    card.OnEnable(anim as GravestoneCardAnimationController);
                    break;
                case CardTemple.Tech:
                    anim.cardRenderer.transform.localScale = new(4.4f * 0.5263159f, 2.1f * 0.8000001f, 1f);
                    card.OnEnable(anim as DiskCardAnimationController);
                    break;
                case CardTemple.Wizard:
                    anim.cardRenderer.transform.localScale = new(4.4f, 2.1f, 1f);
                    card.OnEnable(anim as WizardCardAnimationController);
                    break;
            }
            card.AddTableAnimationKeyframeEvents().enabled = true;
            return;
        }
        anim.cardRenderer.transform.localPosition = Vector3.zero;
        switch (temple)
        {
            case CardTemple.Nature:
                anim.cardRenderer.transform.localScale = Vector3.one;
                card.OnEnable(anim as PaperCardAnimationController);
                return;
            case CardTemple.Undead:
                anim.cardRenderer.transform.localScale = new(0.635f, 0.6350002f, 0.2000001f);
                card.OnEnable(anim as GravestoneCardAnimationController);
                return;
            case CardTemple.Tech:
                anim.cardRenderer.transform.localScale = new(0.5263159f, 0.8000001f, 1f);
                card.OnEnable(anim as DiskCardAnimationController);
                return;
            case CardTemple.Wizard:
                anim.cardRenderer.transform.localScale = Vector3.one;
                card.OnEnable(anim as WizardCardAnimationController);
                return;
        }
    }
    public static void Disable(this Card card)
    {
        CardAnimationController3D anim = card.GetAnim();
        card.OnDisable(anim as PaperCardAnimationController);
        card.OnDisable(anim as GravestoneCardAnimationController);
        card.OnDisable(anim as DiskCardAnimationController);
        card.OnDisable(anim as WizardCardAnimationController);
        card.OnDisable(anim as GiantCardAnimationController);
        card.GetComponent<TableAnimationKeyframeEvents>()?.enabled = false;
    }
    public static void SyncRender(this Card card) => card.SetRenderTemple(card.Info.temple, card.Info.HasTrait(Trait.Giant));
    public static void SetRenderTemple(this Card card, CardTemple temple, bool giant = false)
    {
        card.Disable();
        card.Enable(temple, giant);
    }
    public static CardAnimationController3D GetAnim(this Card card) => card.GetComponents<CardAnimationController3D>().FirstOrDefault(x => x.enabled);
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
    public static RenderStatsLayer GetStatsLayer(this Card card) => card.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x.enabled);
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
    public static CardTemple GetTemple(this Card card) => card.GetAnim().GetTemple();
    public static CardTemple GetTemple(this CardAnimationController3D anim)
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
    public static CardTemple GetTemple(this RenderStatsLayer layer)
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
        __instance.SetRenderTemple(info.temple, info.HasTrait(Trait.Giant));
    }
}
