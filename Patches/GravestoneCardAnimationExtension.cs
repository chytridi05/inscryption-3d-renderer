using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(GravestoneCardAnimationController))]
public static class GravestoneCardAnimationExtension
{
    public static GravestoneCardAnimationController OnAwake(this Card card, GravestoneCardAnimationController anim, GameObject prefab = null)
    {
        if (card is SelectableCard)
        {
            prefab ??= Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Grimora");
        }
        if (anim == null || anim.cardRenderer == null)
        {
            CardAnimationController original = UnityEngine.Object.Instantiate((prefab ?? Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora")).GetComponent<GravestoneCardAnimationController>());
            original.gameObject.SetActive(value: false);
            while (original.transform.childCount > 0)
            {
                Transform child = original.transform.GetChild(0);
                child.SetParent(card.transform, false);
            }
            anim = card.gameObject.AddComponent<GravestoneCardAnimationController>();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(original), anim);
            UnityEngine.Object.Destroy(original.gameObject);
            return card.OnDisable(anim);
        }
        card.AddAnimator(card.GetComponent<Animator>());
        return anim;
    }
    public static GravestoneCardAnimationController OnEnable(this Card card, GravestoneCardAnimationController anim)
    {
        anim = card.OnAwake(anim);
        anim.enabled = true;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
        layer.enabled = true;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = false;
        }
        card.abilityIcons = cardRenderer.transform.parent.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        card.statIcons = null;
        card.defaultCardback = null;
        card.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/GravestoneCard/GravestoneCardAnim");
        card.GetComponent<Animator>().enabled = true;
        if (card is SelectableCard selectableCard)
        {
            selectableCard.animationParent = anim.cardRenderer.transform.parent.parent;
            selectableCard.localRotationOffset = Vector3.zero;
            selectableCard.dustParticles = null;
        }
        return anim;
    }
    public static GravestoneCardAnimationController OnDisable(this Card card, GravestoneCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return anim;
        }
        anim.enabled = false;
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
        card.GetComponent<Animator>().enabled = false;
        return anim;
    }
    [HarmonyPrefix, HarmonyPatch(nameof(GravestoneCardAnimationController.PlayDeathAnimation))]
    private static bool Prefix(GravestoneCardAnimationController __instance)
    {
        if (__instance.PlayableCard != null)
        {
            return true;
        }
        __instance.PlayGlitchOutAnimation();
        return false;
    }
}
