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
        if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
        {
            anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
        }
    }
    /// <summary>
    /// The callback method when the paper card animation controller is destroyed.
    /// </summary>
    /// <param name="anim">The destroyed paper card animation controller component.</param>
    public static void OnDestroy(this GravestoneCardAnimationController anim)
    {
        Transform armAnim = anim.armAnim.transform;
        if (armAnim == null)
        {
            return;
        }
        while (armAnim.parent != anim.transform)
        {
            armAnim = armAnim.parent;
        }
        armAnim.SetParent(null);
        UnityEngine.Object.Destroy(armAnim.gameObject);
    }
    /// <summary>
    /// The callback method when the giant paper card animation controller is destroyed.
    /// </summary>
    /// <param name="anim">The destroyed giant paper card animation controller component.</param>
    public static void OnDestroy(this GiantGravestoneCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the gravestone card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled gravestone card animation controller component.</param>
    public static void OnEnabled(this GravestoneCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
        layer.enabled = true;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = false;
        }
        anim.Card.abilityIcons = cardRenderer.transform.parent.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        anim.Card.statIcons = null;
        anim.Card.defaultCardback = null;
        anim.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/GravestoneCard/GravestoneCardAnim");
        anim.GetComponent<Animator>().enabled = true;
        SelectableCard selectableCard = anim.Card as SelectableCard;
        if (selectableCard != null)
        {
            selectableCard.animationParent = anim.cardRenderer.transform.parent.parent;
            selectableCard.localRotationOffset = Vector3.zero;
            selectableCard.dustParticles = null;
        }
    }
    /// <summary>
    /// The callback method when the giant gravestone card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled giant gravestone card animation controller component.</param>
    public static void OnEnabled(this GiantGravestoneCardAnimationController anim)
    {
        anim.GetComponent<AudioKeyframeEvents>().enabled = true;
    }
    /// <summary>
    /// The callback method when the gravestone card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled gravestone card animation controller component.</param>
    public static void OnDisabled(this GravestoneCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
        anim.GetComponent<Animator>().enabled = false;
    }
    /// <summary>
    /// The callback method when the giant gravestone card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The enabled disabled gravestone card animation controller component.</param>
    public static void OnDisable(this GiantGravestoneCardAnimationController anim)
    {
        anim.GetComponent<AudioKeyframeEvents>().enabled = false;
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