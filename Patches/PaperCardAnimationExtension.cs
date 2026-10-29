using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(PaperCardAnimationController))]
public static class PaperCardAnimationExtension
{
    public static void OnEnable(this Card card, PaperCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        PaperRenderStatsLayer layer = (PaperRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Nature);
        layer.enabled = true;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = false;
        }
        card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
        card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
        card.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
        card.GetComponent<Animator>().enabled = true;
    }
    public static void OnDisable(this Card card, PaperCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        PaperRenderStatsLayer layer = (PaperRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Nature);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
    }
}
