using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for handling emissive portrait lookup failures.
/// </summary>
[HarmonyPatch(typeof(CardDisplayer3D))]
internal static class CardDisplayerPatches
{
     [HarmonyPostfix, HarmonyPatch(nameof(CardDisplayer3D.DisplayInfo))]
    private static void DisplayInfo(CardDisplayer3D __instance, CardRenderInfo renderInfo)
    {
        CardRenderCamera camera = __instance.GetComponentInParent<CardRenderCamera>();
        if (camera != null)
        {
            bool enabled = camera == CardRenderCameras[(int)renderInfo.baseInfo.temple];
            __instance.BaseRenderer.enabled = enabled;
            if (!enabled)
            {
                __instance.nameGraphicRenderer?.enabled = false;
                __instance.portraitRenderer?.gameObject.SetActive(false);
                __instance.emissivePortraitRenderer?.gameObject.SetActive(false);
                __instance.DisplayNull();
            }
            if (camera == CardRenderCameras[(int)CardTemple.Nature] || camera == CardRenderCameras[(int)CardTemple.Wizard])
            {
                bool showOnlyAbilityIcons = !enabled && renderInfo.baseInfo.temple is (CardTemple.Undead or CardTemple.Tech);
                CardAbilityIcons icons = __instance.GetComponentInChildren<CardAbilityIcons>(true);
                foreach (Renderer renderer in __instance.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.forceRenderingOff = showOnlyAbilityIcons &&
                        (!renderer.transform.IsChildOf(icons.transform) ||
                         (icons.boonIcon != null && renderer.transform.IsChildOf(icons.boonIcon.transform)));
                }
            }
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardDisplayer3D.DisplayInfo)),
        HarmonyPatch(typeof(DiskScreenCardDisplayer), nameof(CardDisplayer3D.DisplayInfo)),
        HarmonyPatch(typeof(GravestoneCardDisplayer), nameof(CardDisplayer3D.DisplayInfo))]
    private static bool DisplayInfo(CardDisplayer3D __instance, CardRenderInfo renderInfo, PlayableCard playableCard)
    {
        RenderStatsLayer layer = CardRenderCameraPatches.GetAuxiliaryRenderLayer(renderInfo);
        bool auxiliary = layer != null;
        Renderer background = __instance.BaseRenderer;
        if (!auxiliary && (background == null || !background.forceRenderingOff))
        {
            return true;
        }

        background.forceRenderingOff = auxiliary;
        IEnumerable<AbilityIconInteractable> visibleIcons = Array.Empty<AbilityIconInteractable>();
        if (auxiliary)
        {
            CardAbilityIcons icons = __instance.GetComponentInChildren<CardAbilityIcons>(true);
            __instance.info = renderInfo.baseInfo;
            icons.OffsetDefaultIconsPosition(renderInfo.defaultAbilitiesOffset);
            __instance.DisplayAbilityIcons(renderInfo, playableCard);
            if (layer is PaperRenderStatsLayer)
            {
                visibleIcons = icons.mergeIcons.Concat(icons.totemIcons).Concat(icons.emissiveTotemIcons);
            }
            else if (layer is DiskRenderStatsLayer && icons.latchIcon != null)
            {
                visibleIcons = new[] { icons.latchIcon };
            }
        }
        foreach (Renderer renderer in __instance.GetComponentsInChildren<Renderer>(true))
        {
            renderer.forceRenderingOff = auxiliary && !visibleIcons.Any(icon => renderer.transform.IsChildOf(icon.transform));
        }
        return !auxiliary;
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardDisplayer3D.GetEmissivePortrait))]
    private static bool GetEmissivePortrait(Sprite mainPortrait)
    {
        return mainPortrait != null;
    }
}
