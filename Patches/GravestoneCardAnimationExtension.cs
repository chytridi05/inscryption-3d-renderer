using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(GravestoneCardAnimationController))]
public static class GravestoneCardAnimationExtension
{
    public static void OnEnable(this Card card, GravestoneCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        GravestoneRenderStatsLayer layer = (GravestoneRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Undead);
        layer.enabled = true;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = false;
        }
        card.abilityIcons = cardRenderer.transform.parent.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        card.statIcons = null;
        card.defaultCardback = null;
        card.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/GravestoneCard/GravestoneCardAnim");
        card.GetComponent<Animator>().enabled = true;
    }
    public static void OnDisable(this Card card, GravestoneCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        GravestoneRenderStatsLayer layer = (GravestoneRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Undead);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(GravestoneCardAnimationController.PlayDeathAnimation))]
    private static bool Prefix(GravestoneCardAnimationController __instance)
    {
        if (__instance.PlayableCard != null)
        {
            return true;
        }
        __instance.PlayGlitchOutAnimation();
        return false;
    }
}
