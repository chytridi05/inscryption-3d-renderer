using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extensions and patches for selecting card render cameras by card temple.
/// </summary>
[HarmonyPatch(typeof(CardRenderCamera))]
public static class CardRenderCameraPatches
{
    [HarmonyPrefix, HarmonyPatch("LiveRenderCard"), HarmonyPatch("GetLiveRenderCamera"), HarmonyPatch("StopLiveRenderCard"), HarmonyPatch("QueueStatsLayerForRender")]
    private static void GetLiveRenderCamera(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        if (CardRenderCameras == null)
        {
            return;
        }
        if (layer is CanvasRenderStatsLayer)
        {
            __instance = CardRenderCameras[3];
        }
        else if (layer is PaperRenderStatsLayer)
        {
            __instance = CardRenderCameras[0];
        }
        else if (layer is GravestoneRenderStatsLayer)
        {
            __instance = CardRenderCameras[1];
        }
        else if (layer is DiskRenderStatsLayer)
        {
            __instance = CardRenderCameras[2];
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardRenderCamera.ValidTextureAssignment))]
    private static void ValidTextureAssignment(RenderStatsLayer layer, Texture tex, ref bool __result)
    {
        if (__result && layer is PaperRenderStatsLayer and not RenderLiveStatsLayer && !layer.enabled && layer.GetComponents<PaperRenderStatsLayer>().Any(candidate => candidate.enabled))
        {
            __result = false;
            UnityEngine.Object.Destroy(tex);
        }
    }
    [HarmonyPostfix, HarmonyPatch("TryCreateCameraForLiveRender")]
    private static void TryCreateCameraForLiveRender(CardRenderCamera __instance)
    {
        if (CardRenderCameras == null)
        {
            return;
        }
        foreach (CardRenderCamera camera in CardRenderCameras)
        {
            if (camera != null)
            {
                camera.totalLiveCamerasCreated = __instance.totalLiveCamerasCreated;
            }
        }
    }
}
