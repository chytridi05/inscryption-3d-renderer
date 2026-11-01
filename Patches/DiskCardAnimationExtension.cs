using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(DiskCardAnimationController))]
public static class DiskCardAnimationExtension
{
    /// <summary>
    /// The callback method when the disk card animation controller is added.
    /// </summary>
    /// <param name="anim">The added disk card animation controller component.</param>
    public static void OnAwake(this DiskCardAnimationController anim)
    {
        anim?.cardRenderer.GetComponent<DiskRenderStatsLayer>().conduitParent.GetComponent<DiskCardConduitIcon>().card = anim.Card as PlayableCard;
    }
    /// <summary>
    /// The callback method when the giant disk card animation controller is added.
    /// </summary>
    /// <param name="anim">The added giant disk card animation controller component.</param>
    public static void OnAwake(this GiantDiskCardAnimationController anim)
    {
        OnAwake(anim as DiskCardAnimationController);
    }
    public static DiskCardAnimationController OnEnable(this Card card, DiskCardAnimationController anim)
    {
        anim = card.OnAwake(anim);
        anim.enabled = true;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
        layer.enabled = true;
        for (int i = 0; i < layer.transform.childCount; i++)
        {
            Transform child = layer.transform.GetChild(i);
            if (i < 6 && i != 2)
            {
                foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(includeInactive: true))
                {
                    renderer.forceRenderingOff = false;
                }
            }
        }
        card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
        card.defaultCardback = null;
        if (card is SelectableCard selectableCard)
        {
            selectableCard.animationParent = anim.cardRenderer.transform;
            selectableCard.localRotationOffset = Vector3.down * 180f + Vector3.forward * 90f;
            selectableCard.dustParticles = null;
        }
        return anim;
    }
    public static DiskCardAnimationController OnDisable(this Card card, DiskCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return anim;
        }
        anim.enabled = false;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        for (int i = 0; i < layer.transform.childCount; i++)
        {
            Transform child = layer.transform.GetChild(i);
            if (i < 6 && i != 2)
            {
                foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(includeInactive: true))
                {
                    renderer.forceRenderingOff = true;
                }
            }
        }
        return anim;
    }
    private static void RecoverConduitReference(this Card card, DiskCardAnimationController anim)
    {
        anim.cardRenderer.GetComponent<DiskRenderStatsLayer>().conduitParent.GetComponent<DiskCardConduitIcon>().card = card as PlayableCard;
    }
}

public class GiantDiskCardAnimationController : DiskCardAnimationController
{
}