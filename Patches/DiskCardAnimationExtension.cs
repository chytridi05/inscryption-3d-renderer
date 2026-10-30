using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(DiskCardAnimationController))]
public static class DiskCardAnimationExtension
{
    public static DiskCardAnimationController OnAwake(this Card card, DiskCardAnimationController anim, GameObject prefab = null)
    {
        if (card is SelectableCard)
        {
            prefab ??= Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Grimora");
        }
        if (anim == null || anim.cardRenderer == null)
        {
            CardAnimationController original = UnityEngine.Object.Instantiate((prefab ?? Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3")).GetComponent<DiskCardAnimationController>());
            original.gameObject.SetActive(value: false);
            while (original.transform.childCount > 0)
            {
                Transform child = original.transform.GetChild(0);
                child.SetParent(card.transform, false);
            }
            anim = card.gameObject.AddComponent<DiskCardAnimationController>();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(original), anim);
            UnityEngine.Object.Destroy(original.gameObject);
            return card.OnDisable(anim);
        }
        card.RecoverConduitReference(anim);
        return anim;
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
