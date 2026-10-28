using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardPatches
{
    public static void SnycTemple(this Card card)
    {
        foreach (CardAnimationController3D anim in card.GetComponents<CardAnimationController3D>())
        {
            anim.enabled = false;
        }
        switch (card.Info.temple)
        {
            case CardTemple.Nature:
                PaperCardAnimationController paperCardAnim = card.GetComponent<PaperCardAnimationController>();
                paperCardAnim.enabled = true;
                card.OnEnable(paperCardAnim);
                break;
            case CardTemple.Undead:
                GravestoneCardAnimationController gravestoneCardAnim = card.GetComponent<GravestoneCardAnimationController>();
                gravestoneCardAnim.enabled = true;
                card.OnEnable(gravestoneCardAnim);
                break;
            case CardTemple.Tech:
                DiskCardAnimationController diskCardAnim = card.GetComponent<DiskCardAnimationController>();
                diskCardAnim.enabled = true;
                card.OnEnable(diskCardAnim);
                break;
            case CardTemple.Wizard:
                WizardCardAnimationController wizardCardAnim = card.GetComponent<WizardCardAnimationController>();
                wizardCardAnim.enabled = true;
                card.OnEnable(wizardCardAnim);
                break;
        }
    }
    public static CardTemple GetCurrentTemple(this Card card)
    {
        if (card.Info != null)
        {
            return card.Info.temple;
        }
        CardAnimationController3D anim = card.GetComponents<CardAnimationController3D>().FirstOrDefault(static x => x.enabled == true);
        if (anim is PaperCardAnimationController)
        {
            return CardTemple.Nature;
        }
        else if (anim is GravestoneCardAnimationController)
        {
            return CardTemple.Undead;
        }
        else if (anim is DiskCardAnimationController)
        {
            return CardTemple.Tech;
        }
        else if (anim is WizardCardAnimationController)
        {
            return CardTemple.Wizard;
        }
        return CardTemple.NUM_TEMPLES;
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
    [HarmonyPostfix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance)
    {
        __instance.SnycTemple();
    }
}
