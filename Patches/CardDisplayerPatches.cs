using HarmonyLib;
using UnityEngine;
using System.Runtime.CompilerServices;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for handling emissive portrait lookup failures.
/// </summary>
[HarmonyPatch(typeof(CardDisplayer3D))]
internal static class CardDisplayerPatches
{
    private static readonly ConditionalWeakTable<CardDisplayer3D, List<(Renderer Renderer, bool Original, bool Applied)>> visibilityOverrides = new();
    [HarmonyPrefix, HarmonyPatch(nameof(CardDisplayer3D.DisplayInfo)),
        HarmonyPatch(typeof(DiskScreenCardDisplayer), nameof(CardDisplayer3D.DisplayInfo)),
        HarmonyPatch(typeof(GravestoneCardDisplayer), nameof(CardDisplayer3D.DisplayInfo))]
    private static bool DisplayInfo(CardDisplayer3D __instance, CardRenderInfo renderInfo, PlayableCard playableCard)
    {
        RenderStatsLayer layer = CardRenderCameraPatches.GetAuxiliaryRenderLayer(renderInfo);
        if (visibilityOverrides.TryGetValue(__instance, out var previous))
        {
            foreach ((Renderer renderer, bool original, bool applied) in previous)
            {
                if (renderer != null && renderer.forceRenderingOff == applied)
                {
                    renderer.forceRenderingOff = original;
                }
            }
            visibilityOverrides.Remove(__instance);
        }
        if (layer == null)
        {
            return true;
        }

        IEnumerable<AbilityIconInteractable> visibleIcons = Array.Empty<AbilityIconInteractable>();
        {
            CardAbilityIcons icons = __instance.GetComponentInChildren<CardAbilityIcons>(true);
            bool drawPaper = layer is PaperRenderStatsLayer paper && CardRenderCameraPatches.DrawsBorrowedPaperIcons(renderInfo, paper);
            bool drawLatch = layer is DiskRenderStatsLayer;
            if (icons != null && (drawPaper || drawLatch))
            {
                __instance.info = renderInfo.baseInfo;
                icons.OffsetDefaultIconsPosition(renderInfo.defaultAbilitiesOffset);
                __instance.DisplayAbilityIcons(renderInfo, playableCard);
                if (drawPaper)
                {
                    if (__instance.nameText != null)
                    {
                        __instance.nameText.text = string.Empty;
                    }
                    visibleIcons = icons.mergeIcons.Concat(icons.totemIcons).Concat(icons.emissiveTotemIcons);
                }
                else if (icons.latchIcon != null)
                {
                    visibleIcons = new[] { icons.latchIcon };
                }
            }
        }
        List<(Renderer Renderer, bool Original, bool Applied)> changes = new();
        Renderer nameRenderer = __instance.nameText != null ? __instance.nameText.GetComponent<Renderer>() : null;
        foreach (Renderer renderer in __instance.GetComponentsInChildren<Renderer>(true)
            .Append(__instance.BaseRenderer).Append(nameRenderer).Append(__instance.nameGraphicRenderer).Distinct())
        {
            if (renderer == null)
            {
                continue;
            }
            bool hidden = !visibleIcons.Any(icon => icon != null && renderer.transform.IsChildOf(icon.transform));
            if (renderer.forceRenderingOff != hidden)
            {
                changes.Add((renderer, renderer.forceRenderingOff, hidden));
                renderer.forceRenderingOff = hidden;
            }
        }
        visibilityOverrides.Add(__instance, changes);
        return false;
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardDisplayer3D.GetEmissivePortrait))]
    private static bool GetEmissivePortrait(Sprite mainPortrait)
    {
        return mainPortrait != null;
    }
}
