using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardCardAnimationController))]
public static class WizardCardAnimationExtension
{
    /// <summary>
    /// The callback method when the wizard card animation controller is added.
    /// </summary>
    /// <param name="anim">The added wizard card animation controller component.</param>
    public static void OnAwake(this WizardCardAnimationController anim)
    {
        if (anim.GetComponent<Animator>() == null)
        {
            anim.gameObject.AddComponent<Animator>();
        }
        if (anim.GetComponent<AudioKeyframeEvents>() == null)
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<AudioKeyframeEvents>()), anim.gameObject.AddComponent<AudioKeyframeEvents>());
        }
    }
    /// <summary>
    /// The callback method when the giant wizard card animation controller is added.
    /// </summary>
    /// <param name="anim">The added giant wizard card animation controller component.</param>
    public static void OnAwake(this GiantWizardCardAnimationController anim)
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
    public static void OnDestroy(this WizardCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the giant paper card animation controller is destroyed.
    /// </summary>
    /// <param name="anim">The destroyed giant paper card animation controller component.</param>
    public static void OnDestroy(this GiantWizardCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the wizard card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled wizard card animation controller component.</param>
    public static void OnEnabled(this WizardCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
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
    /// The callback method when the giant wizard card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled giant wizard card animation controller component.</param>
    public static void OnEnabled(this GiantWizardCardAnimationController anim)
    {
        anim.GetComponent<AudioKeyframeEvents>().enabled = true;
    }
    /// <summary>
    /// The callback method when the wizard card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled wizard card animation controller component.</param>
    public static void OnDisabled(this WizardCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
        anim.Card.GetComponent<Animator>().enabled = false;
        anim.Card.GetComponent<AudioKeyframeEvents>().enabled = false;
    }
    /// <summary>
    /// The callback method when the giant wizard card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled giant wizard card animation controller component.</param>
    public static void OnDisabled(this GiantWizardCardAnimationController anim)
    {
        anim.GetComponent<AudioKeyframeEvents>().enabled = false;
    }
}

public class GiantWizardCardAnimationController : WizardCardAnimationController
{
}