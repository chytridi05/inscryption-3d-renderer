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
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardDisplayer3D.GetEmissivePortrait))]
    private static bool GetEmissivePortrait(Sprite mainPortrait)
    {
        return mainPortrait != null;
    }
}
