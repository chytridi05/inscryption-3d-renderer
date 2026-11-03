using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension callbacks for managing the lifetime and display settings of disk card models.
/// </summary>
[HarmonyPatch(typeof(DiskCardAnimationController))]
public static class DiskCardAnimationExtension
{
    /// <summary>
    /// The callback method when the disk card animation controller is instantiated.
    /// </summary>
    /// <param name="anim">The instantiated disk card animation controller component.</param>
    public static void OnInstantiated(this DiskCardAnimationController anim)
    {
        anim.cardRenderer.GetComponent<DiskRenderStatsLayer>().conduitParent.GetComponent<DiskCardConduitIcon>().card = anim.Card as PlayableCard;
        if (anim is GiantDiskCardAnimationController && anim.GetComponent<TableAnimationKeyframeEvents>() == null)
        {
            anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
        }
    }
    /// <summary>
    /// The callback method when the disk card animation controller is scheduled for destruction.
    /// </summary>
    /// <param name="anim">The disk card animation controller component being destroyed.</param>
    public static void OnDestroyed(this DiskCardAnimationController anim)
    {
        Transform weaponAnim = anim.weaponAnim?.transform;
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
        anim.GetComponent<Animator>()?.enabled = false;
        anim.GetComponent<AudioKeyframeEvents>()?.enabled = false;
        anim.GetComponent<TableAnimationKeyframeEvents>()?.enabled = (anim as GiantDiskCardAnimationController) != null;
        SelectableCard selectableCard = anim.Card as SelectableCard;
        if (selectableCard != null)
        {
            selectableCard.animationParent = anim.cardRenderer.transform;
            selectableCard.localRotationOffset = Vector3.down * 180f + Vector3.forward * 90f;
            selectableCard.dustParticles = null;
        }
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
    /// The immediate child object names whose renderers are shown or hidden with the disk stats layer.
    /// </summary>
    private static readonly string[] NAMES = new[]
    {
        "Rails",
        "ScreenFront",
        "ScreenBack",
        "Bottom",
        "Top",
    };
}

/// <summary>
/// The disk card animation controller type used for giant cards.
/// </summary>
public class GiantDiskCardAnimationController : DiskCardAnimationController
{
}