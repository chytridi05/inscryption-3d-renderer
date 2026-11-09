using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension callbacks for managing the lifetime and display settings of wizard card models.
/// </summary>
public static class WizardCardAnimationControllerExtension
{
    /// <summary>
    /// The callback method when the wizard card animation controller is instantiated.
    /// </summary>
    /// <param name="anim">The instantiated wizard card animation controller component.</param>
    public static void OnInstantiated(this WizardCardAnimationController anim)
    {
        if (anim.GetComponent<Animator>() == null)
        {
            anim.gameObject.AddComponent<Animator>();
        }
        if (anim.GetComponent<AudioKeyframeEvents>() == null)
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<AudioKeyframeEvents>()), anim.gameObject.AddComponent<AudioKeyframeEvents>());
        }
        if (anim.cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>() == null)
        {
            RenderStatsLayer comp = anim.cardRenderer.GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
            if (comp != null)
            {
                CanvasRenderStatsLayer layer = comp.gameObject.AddComponent<CanvasRenderStatsLayer>();
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(comp), layer);
                layer.bendable = layer.bendableCardRenderer != null;
            }
        }
        if (anim is GiantWizardCardAnimationController)
        {
            if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
            {
                anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
            }
        }
    }
    /// <summary>
    /// The callback method when the wizard card animation controller is scheduled for destruction.
    /// </summary>
    /// <param name="anim">The wizard card animation controller component being destroyed.</param>
    public static void OnDestroyed(this WizardCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the wizard card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled wizard card animation controller component.</param>
    public static void OnEnabled(this WizardCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        cardRenderer.transform.localPosition = Vector3.zero;
        cardRenderer.transform.localScale = Vector3.one;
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
        if (anim is GiantWizardCardAnimationController)
        {
            cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
            cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            anim.GetComponent<TableAnimationKeyframeEvents>().enabled = true;
        }
        else
        {
            anim.GetComponent<TableAnimationKeyframeEvents>()?.enabled = false;
        }
        if (anim.PlayableCard != null)
        {
            PlayableCard card = anim.PlayableCard;
            if (card != null && card.OnBoard && anim.WizardPortrait == null)
            {
                WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(card.Slot);
                GameObject prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_" + card.RenderInfo.baseInfo.name);
                if (prefab == null || portraitSlot.glitched)
                {
                    prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
                }
                portraitSlot.InstantiateWizardPortrait(card, prefab);
                anim.WizardPortrait.PlaySpawnAnimation(immediate: true);
            }
        }
        else
        {
            SelectableCard card = anim.Card as SelectableCard;
            if (card != null)
            {
                card.animationParent = anim.cardRenderer.transform;
                card.localRotationOffset = Vector3.zero;
                for (int i = 0; i < card.transform.childCount; i++)
                {
                    if (card.dustParticles != null)
                    {
                        break;
                    }
                    Transform child = card.transform.GetChild(i);
                    card.dustParticles = child.GetComponent<ParticleSystem>();
                }
            }
        }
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
        if (anim.WizardPortrait != null)
        {
            UnityEngine.Object.Destroy(anim.WizardPortrait.gameObject);
        }
    }
    public static void OnSetInfo(this WizardCardAnimationController anim, CardInfo info)
    {
        PlayableCard card = anim.PlayableCard;
        if (card != null && card.OnBoard)
        {
            if (anim.WizardPortrait != null && card.RenderInfo.baseInfo.name != info.name)
            {
                UnityEngine.Object.Destroy(anim.WizardPortrait.gameObject);
            }
            if (anim.WizardPortrait == null)
            {
                WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(card.Slot);
                GameObject prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_" + info.name);
                if (prefab == null || portraitSlot.glitched)
                {
                    prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
                }
                portraitSlot.InstantiateWizardPortrait(card, prefab);
                anim.WizardPortrait.PlaySpawnAnimation(immediate: true);
            }
        }
    }
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3 GIANT_RENDERER_SCALE = new(4.4f, 2.1f, 1f);
}

/// <summary>
/// The wizard card animation controller type used for giant cards.
/// </summary>
public class GiantWizardCardAnimationController : WizardCardAnimationController
{
}