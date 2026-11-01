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
        OnAwake(anim as PaperCardAnimationController);
        if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
        {
            anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
        }
    }
    public static PaperCardAnimationController OnEnable(this Card card, PaperCardAnimationController anim)
    {
        anim = card.OnAwake((anim as GiantCardAnimationController) ?? anim);
        anim.enabled = true;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => (x as CanvasRenderStatsLayer) == null);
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
        card.GetComponent<AudioKeyframeEvents>().enabled = true;
        if (card is SelectableCard selectableCard)
        {
            selectableCard.animationParent = anim.cardRenderer.transform;
            selectableCard.localRotationOffset = Vector3.zero;
            for (int i = 0; i < card.transform.childCount; i++)
            {
                Transform child = card.transform.GetChild(i);
                selectableCard.dustParticles = child.GetComponent<ParticleSystem>();
                if (selectableCard.dustParticles != null)
                {
                    break;
                }
            }
        }
        return anim;
    }
    public static GiantCardAnimationController OnEnable(this Card card, GiantCardAnimationController anim)
    {
        anim = (GiantCardAnimationController)card.OnEnable((PaperCardAnimationController)anim);
        card.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card_Giant");
        card.GetComponent<TableAnimationKeyframeEvents>().enabled = true;
        return anim;
    }
    public static PaperCardAnimationController OnDisable(this Card card, PaperCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return anim;
        }
        anim.enabled = false;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => (x as CanvasRenderStatsLayer) == null);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
        card.GetComponent<Animator>().enabled = false;
        card.GetComponent<AudioKeyframeEvents>().enabled = false;
        return anim;
    }
    public static GiantCardAnimationController OnDisable(this Card card, GiantCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return anim;
        }
        anim = (GiantCardAnimationController)card.OnDisable((PaperCardAnimationController)anim);
        card.GetComponent<TableAnimationKeyframeEvents>().enabled = false;
        return anim;
    }
}
