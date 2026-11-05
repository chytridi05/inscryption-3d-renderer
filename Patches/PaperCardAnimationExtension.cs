using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension callbacks for managing the lifetime and display settings of paper card models.
/// </summary>
[HarmonyPatch(typeof(PaperCardAnimationController))]
public static class PaperCardAnimationExtension
{
    /// <summary>
    /// The callback method when the paper card animation controller is instantiated.
    /// </summary>
    /// <param name="anim">The instantiated paper card animation controller component.</param>
    public static void OnInstantiated(this PaperCardAnimationController anim)
    {
        if (anim.GetComponent<Animator>() == null)
        {
            anim.gameObject.AddComponent<Animator>();
        }
        if (anim.GetComponent<AudioKeyframeEvents>() == null)
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<AudioKeyframeEvents>()), anim.gameObject.AddComponent<AudioKeyframeEvents>());
        }
        if (anim is GiantCardAnimationController)
        {
            if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
            {
                anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
            }
        }
    }
    /// <summary>
    /// The callback method when the paper card animation controller is scheduled for destruction.
    /// </summary>
    /// <param name="anim">The paper card animation controller component being destroyed.</param>
    public static void OnDestroyed(this PaperCardAnimationController anim)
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
        anim.Anim.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
        anim.Anim.enabled = true;
        anim.GetComponent<AudioKeyframeEvents>().enabled = true;
        if (anim is GiantCardAnimationController)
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
    }
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3[] GIANT_RENDERER_SCALE = new Vector3[]
    {
        new(4.4f, 2.1f, 1f),
        new(1f / 4.4f, 1f / 2.1f, 1f),
    };
}
