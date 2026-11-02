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
        anim.cardRenderer.GetComponent<DiskRenderStatsLayer>().conduitParent.GetComponent<DiskCardConduitIcon>().card = anim.Card as PlayableCard;
    }
    /// <summary>
    /// The callback method when the giant disk card animation controller is added.
    /// </summary>
    /// <param name="anim">The added giant disk card animation controller component.</param>
    public static void OnAwake(this GiantDiskCardAnimationController anim)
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
    public static void OnDestroy(this DiskCardAnimationController anim)
    {
        Transform weaponAnim = anim.weaponAnim.transform;
        if (weaponAnim == null)
        {
            return;
        }
        while (weaponAnim.parent != anim.transform)
        {
            weaponAnim = weaponAnim.parent;
        }
        weaponAnim.SetParent(null);
        UnityEngine.Object.Destroy(weaponAnim.gameObject);
    }
    /// <summary>
    /// The callback method when the giant paper card animation controller is destroyed.
    /// </summary>
    /// <param name="anim">The destroyed giant paper card animation controller component.</param>
    public static void OnDestroy(this GiantDiskCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the disk card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled disk card animation controller component.</param>
    public static void OnEnabled(this DiskCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
        layer.enabled = true;
        for (int i = 0; i < layer.transform.childCount; i++)
        {
            Transform child = layer.transform.GetChild(i);
            if (NAMES.Contains(child.name))
            {
                foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(includeInactive: true))
                {
                    renderer.forceRenderingOff = false;
                }
            }
        }
        anim.Card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        anim.Card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
        anim.Card.defaultCardback = null;
        SelectableCard selectableCard = anim.Card as SelectableCard;
        if (selectableCard != null)
        {
            selectableCard.animationParent = anim.cardRenderer.transform;
            selectableCard.localRotationOffset = Vector3.down * 180f + Vector3.forward * 90f;
            selectableCard.dustParticles = null;
        }
    }
    /// <summary>
    /// The callback method when the giant disk card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled giant disk card animation controller component.</param>
    public static void OnEnabled(this GiantDiskCardAnimationController anim)
    {
        anim.GetComponent<AudioKeyframeEvents>().enabled = true;
    }
    /// <summary>
    /// The callback method when the disk card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled disk card animation controller component.</param>
    public static void OnDisabled(this DiskCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        for (int i = 0; i < layer.transform.childCount; i++)
        {
            Transform child = layer.transform.GetChild(i);
            if (NAMES.Contains(child.name))
            {
                foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(includeInactive: true))
                {
                    renderer.forceRenderingOff = true;
                }
            }
        }
    }
    /// <summary>
    /// The callback method when the giant disk card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled giant disk card animation controller component.</param>
    public static void OnDisabled(this GiantDiskCardAnimationController anim)
    {
        anim.GetComponent<AudioKeyframeEvents>().enabled = false;
    }
    private static readonly string[] NAMES = new[]
    {
        "Rails",
        "ScreenFront",
        "ScreenBack",
        "Bottom",
        "Top",
    };
}

public class GiantDiskCardAnimationController : DiskCardAnimationController
{
}