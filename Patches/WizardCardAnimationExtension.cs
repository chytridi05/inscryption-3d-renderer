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
    }
    /// <summary>
    /// The callback method when the giant wizard card animation controller is added.
    /// </summary>
    /// <param name="anim">The added giant wizard card animation controller component.</param>
    public static void OnAwake(this GiantWizardCardAnimationController anim)
    {
        OnAwake(anim as WizardCardAnimationController);
    }
    public static WizardCardAnimationController OnEnable(this Card card, WizardCardAnimationController anim)
    {
        anim = card.OnAwake(anim);
        anim.enabled = true;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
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
    public static WizardCardAnimationController OnDisable(this Card card, WizardCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return anim;
        }
        anim.enabled = false;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
        card.GetComponent<Animator>().enabled = false;
        card.GetComponent<AudioKeyframeEvents>().enabled = false;
        return anim;
    }
    public static CardAnimationController ClearBranch(this Card card, CardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return anim;
        }
        Renderer cardRenderer = anim.cardRenderer;
        Transform quad = cardRenderer.transform.parent;
        quad.SetParent(null);
        UnityEngine.Object.Destroy(quad.gameObject);
        for (int i = 0; i < card.transform.childCount; i++)
        {
            Transform child = card.transform.GetChild(i);
            if (child.childCount == 0 && child.GetComponents<Component>().Count() == 1)
            {
                child.SetParent(null);
                UnityEngine.Object.Destroy(child.gameObject);
            }
        }
        return anim;
    }
    public static RenderStatsLayer AddCanvasStatsLayer(this Card card, WizardCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer1 = cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => (x as CanvasRenderStatsLayer) == null);
        RenderStatsLayer layer2 = cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        if (layer2 == null && layer1 != null)
        {
            layer2 = layer1.gameObject.AddComponent<CanvasRenderStatsLayer>();
        }
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(layer1), layer2);
        return layer2;
    }
}

public class GiantWizardCardAnimationController : WizardCardAnimationController
{
}