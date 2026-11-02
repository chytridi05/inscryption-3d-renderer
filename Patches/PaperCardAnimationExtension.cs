using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(PaperCardAnimationController))]
public static class PaperCardAnimationExtension
{
    /// <summary>
    /// The callback method when the paper card animation controller is added.
    /// </summary>
    /// <param name="anim">The added paper card animation controller component.</param>
    public static void OnAwake(this PaperCardAnimationController anim)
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
    /// The callback method when the giant paper card animation controller is added.
    /// </summary>
    /// <param name="anim">The added giant paper card animation controller component.</param>
    public static void OnAwake(this GiantCardAnimationController anim)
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
    public static void OnDestroy(this PaperCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the giant paper card animation controller is destroyed.
    /// </summary>
    /// <param name="anim">The destroyed giant paper card animation controller component.</param>
    public static void OnDestroy(this GiantCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the paper card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled paper card animation controller component.</param>
    public static void OnEnabled(this PaperCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<PaperRenderStatsLayer>(includeInactive: true);
        layer.enabled = true;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = false;
        }
        anim.Card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        anim.Card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
        anim.Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
        anim.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
        anim.GetComponent<Animator>().enabled = true;
        anim.GetComponent<AudioKeyframeEvents>().enabled = true;
        SelectableCard selectableCard = anim.Card as SelectableCard;
        if (selectableCard != null)
        {
            selectableCard.animationParent = anim.cardRenderer.transform;
            selectableCard.localRotationOffset = Vector3.zero;
            for (int i = 0; i < selectableCard.transform.childCount; i++)
            {
                if (selectableCard.dustParticles != null)
                {
                    break;
                }
                Transform child = selectableCard.transform.GetChild(i);
                selectableCard.dustParticles = child.GetComponent<ParticleSystem>();
            }
        }
    }
    /// <summary>
    /// The callback method when the giant paper card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled giant paper card animation controller component.</param>
    public static void OnEnabled(this GiantCardAnimationController anim)
    {
        anim.cardRenderer.transform.localPosition += new Vector3(-1.67f, -0.52f, 0f);
        anim.cardRenderer.transform.localScale.Scale(new Vector3(4.4f, 2.1f, 1f));
    }
    /// <summary>
    /// The callback method when the paper card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled paper card animation controller component.</param>
    public static void OnDisabled(this PaperCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<PaperRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
        anim.Card.GetComponent<Animator>().enabled = false;
        anim.Card.GetComponent<AudioKeyframeEvents>().enabled = false;
    }
    /// <summary>
    /// The callback method when the giant paper card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled giant paper card animation controller component.</param>
    public static void OnDisabled(this GiantCardAnimationController anim)
    {
        anim.cardRenderer.transform.localPosition -= new Vector3(-1.67f, -0.52f, 0f);
        anim.cardRenderer.transform.localScale.Scale(new Vector3(1f / 4.4f, 1f / 2.1f, 1f));
    }
}
