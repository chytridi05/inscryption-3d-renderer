using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardCardAnimationController))]
public static class WizardCardAnimationExtension
{
    public static void OnEnable(this Card card, WizardCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        CanvasRenderStatsLayer layer = (CanvasRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Wizard);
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
    public static void OnDisable(this Card card, WizardCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        CanvasRenderStatsLayer layer = (CanvasRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Wizard);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
    }
}
