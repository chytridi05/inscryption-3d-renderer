using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(GravestoneCardAnimationController))]
public static class GravestoneCardAnimationExtension
{
    /// <summary>
    /// The callback method when the gravestone card animation controller is added.
    /// </summary>
    /// <param name="anim">The added gravestone card animation controller component.</param>
    public static void OnAwake(this GravestoneCardAnimationController anim)
    {
        if (anim.GetComponent<Animator>() == null)
        {
            anim.gameObject.AddComponent<Animator>();
        }
        if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
        {
            anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
        }
    }
    /// <summary>
    /// The callback method when the giant gravestone card animation controller is added.
    /// </summary>
    /// <param name="anim">The added giant gravestone card animation controller component.</param>
    public static void OnAwake(this GiantGravestoneCardAnimationController anim)
    {
        OnAwake(anim as GravestoneCardAnimationController);
    }
    public static GravestoneCardAnimationController OnEnable(this Card card, GravestoneCardAnimationController anim)
    {
        anim = card.OnAwake(anim);
        anim.enabled = true;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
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
        if (card is SelectableCard selectableCard)
        {
            selectableCard.animationParent = anim.cardRenderer.transform.parent.parent;
            selectableCard.localRotationOffset = Vector3.zero;
            selectableCard.dustParticles = null;
        }
        return anim;
    }
    public static GravestoneCardAnimationController OnDisable(this Card card, GravestoneCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return anim;
        }
        anim.enabled = false;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
        card.GetComponent<Animator>().enabled = false;
        return anim;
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

public class GiantGravestoneCardAnimationController : GravestoneCardAnimationController
{
}