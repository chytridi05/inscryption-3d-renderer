using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardPatches
{
    public static void SetPrefabTemple(this Card card, CardTemple temple)
    {
        foreach (CardAnimationController3D anim in card.GetComponents<CardAnimationController3D>())
        {
            anim.enabled = false;
        }
        switch (temple)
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
    public static CardTemple GetPrefabTemple(this Card card)
    {
        // TODO: possibly remove this and rely on card info temple
        CardAnimationController3D anim = card.GetComponents<CardAnimationController3D>().FirstOrDefault(static x => x.enabled = true);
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
        switch (__instance.Info.temple)
        {
            case CardTemple.Nature:
                __result = __instance.GetComponent<PaperCardAnimationController>();
                break;
            case CardTemple.Undead:
                __result = __instance.GetComponent<GravestoneCardAnimationController>();
                break;
            case CardTemple.Tech:
                __result = __instance.GetComponent<DiskCardAnimationController>();
                break;
            case CardTemple.Wizard:
                __result = __instance.GetComponent<WizardCardAnimationController>();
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
        switch (__instance.Info.temple)
        {
            case CardTemple.Nature:
                __result = __instance.GetComponentInChildren<PaperRenderStatsLayer>(includeInactive: true);
                break;
            case CardTemple.Undead:
                __result = __instance.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
                break;
            case CardTemple.Tech:
                __result = __instance.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
                break;
            case CardTemple.Wizard:
                __result = __instance.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
                break;
        }
    }
}
