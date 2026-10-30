using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(PaperCardAnimationController))]
public static class PaperCardAnimationExtension
{
    public static PaperCardAnimationController OnAwake(this Card card, PaperCardAnimationController anim, GameObject prefab = null)
    {
        prefab ??= card is SelectableCard ? Resources.Load<GameObject>("Prefabs/Cards/SelectableCard") : Resources.Load<GameObject>("Prefabs/Cards/PlayableCard");
        if (anim == null || anim.cardRenderer == null)
        {
            card.ClearBranch(card.GetComponent<WizardCardAnimationController>());
            CardAnimationController original = UnityEngine.Object.Instantiate(prefab.GetComponent<PaperCardAnimationController>());
            original.gameObject.SetActive(value: false);
            while (original.transform.childCount > 0)
            {
                Transform child = original.transform.GetChild(0);
                child.SetParent(card.transform, false);
            }
            anim = card.gameObject.AddComponent<PaperCardAnimationController>();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(original), anim);
            UnityEngine.Object.Destroy(original.gameObject);
        }
        card.AddAnimator();
        card.AddAudioKeyframeEvents();
        return anim;
    }
    public static GiantCardAnimationController OnAwake(this Card card, GiantCardAnimationController anim, GameObject prefab = null)
    {
        CardAnimationController original = card.OnAwake(card.GetComponents<PaperCardAnimationController>().FirstOrDefault(), prefab);
        if (anim == null || anim.cardRenderer == null)
        {
            anim = card.gameObject.AddComponent<GiantCardAnimationController>();
        }
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(original), anim);
        card.AddTableAnimationKeyframeEvents();
        return anim;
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
    public static Animator AddAnimator(this Card card)
    {
        Animator animator = card.GetComponent<Animator>();
        if (animator == null)
        {
            animator = card.gameObject.AddComponent<Animator>();
        }
        return animator;
    }
    private static AudioKeyframeEvents AddAudioKeyframeEvents(this Card card)
    {
        AudioKeyframeEvents events = card.GetComponent<AudioKeyframeEvents>();
        if (events == null)
        {
            events = card.gameObject.AddComponent<AudioKeyframeEvents>();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<AudioKeyframeEvents>()), events);
        }
        return events;
    }
    public static TableAnimationKeyframeEvents AddTableAnimationKeyframeEvents(this Card card)
    {
        TableAnimationKeyframeEvents events = card.GetComponent<TableAnimationKeyframeEvents>();
        if (events == null)
        {
            events = card.gameObject.AddComponent<TableAnimationKeyframeEvents>();
        }
        return events;
    }
}
