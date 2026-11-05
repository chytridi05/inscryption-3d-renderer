using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension callbacks for managing the lifetime and display settings of gravestone card models.
/// </summary>
[HarmonyPatch(typeof(GravestoneCardAnimationController))]
public static class GravestoneCardAnimationExtension
{
    /// <summary>
    /// The callback method when the gravestone card animation controller is instantiated.
    /// </summary>
    /// <param name="anim">The instantiated gravestone card animation controller component.</param>
    public static void OnInstantiated(this GravestoneCardAnimationController anim)
    {
        if (anim.GetComponent<Animator>() == null)
        {
            anim.gameObject.AddComponent<Animator>();
        }
        if (anim is GiantGravestoneCardAnimationController)
        {
            if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
            {
                anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
            }
        }
    }
    /// <summary>
    /// The callback method when the gravestone card animation controller is scheduled for destruction.
    /// </summary>
    /// <param name="anim">The gravestone card animation controller component being destroyed.</param>
    public static void OnDestroyed(this GravestoneCardAnimationController anim)
    {
        Transform armAnim = anim.armAnim?.transform;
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
        anim.GetComponent<AudioKeyframeEvents>()?.enabled = false;
        if (anim is GiantGravestoneCardAnimationController)
        {
            cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
            cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[0]);
            anim.GetComponent<TableAnimationKeyframeEvents>().enabled = true;
        }
        else
        {
            cardRenderer.transform.localPosition -= GIANT_RENDERER_POSITION;
            cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[1]);
            anim.GetComponent<TableAnimationKeyframeEvents>()?.enabled = false;
        }
        SelectableCard selectableCard = anim.Card as SelectableCard;
        if (selectableCard != null)
        {
            selectableCard.animationParent = anim.cardRenderer.transform.parent.parent;
            selectableCard.localRotationOffset = Vector3.zero;
            selectableCard.dustParticles = null;
        }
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
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3[] GIANT_RENDERER_SCALE = new Vector3[]
    {
        new(4.4f, 2.1f, 1f),
        new(1f / 4.4f, 1f / 2.1f, 1f),
    };
}

/// <summary>
/// The gravestone card animation controller type used for giant cards.
/// </summary>
public class GiantGravestoneCardAnimationController : GravestoneCardAnimationController
{
}