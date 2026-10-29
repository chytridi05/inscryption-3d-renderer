using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(DiskCardAnimationController))]
public static class DiskCardAnimationExtension
{
    public static void OnEnable(this Card card, DiskCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        DiskRenderStatsLayer layer = (DiskRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Tech);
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
        card.GetComponent<Animator>().enabled = false;
    }
    public static void OnDisable(this Card card, DiskCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return;
        }
        Renderer cardRenderer = anim.cardRenderer;
        DiskRenderStatsLayer layer = (DiskRenderStatsLayer)cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).First(x => x.GetCurrentTemple() == CardTemple.Tech);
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
    }
}
