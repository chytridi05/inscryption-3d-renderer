using HarmonyLib;

namespace DiskCardGame.Patches;

/// <summary>
/// Extensions and patches for selecting card render cameras by card temple.
/// </summary>
[HarmonyPatch(typeof(CardRenderCamera))]
public static class CardRenderCameraPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.LiveRenderCard))]
    private static void LiveRenderCard(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = CardRenderCameras[(int)layer.GetTemple()];
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.GetLiveRenderCamera))]
    private static void GetLiveRenderCamera(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = CardRenderCameras[(int)layer.GetTemple()];
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.StopLiveRenderCard))]
    private static void StopLiveRenderCard(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = CardRenderCameras[(int)layer.GetTemple()];
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.QueueStatsLayerForRender))]
    private static void QueueStatsLayerForRender(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = CardRenderCameras[(int)layer.GetTemple()];
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardRenderCamera.TryCreateCameraForLiveRender))]
    private static void TryCreateCameraForLiveRender(CardRenderCamera __instance)
    {
        for (int i = 0; i < 4; i++)
        {
            CardRenderCameras[i].totalLiveCamerasCreated = __instance.totalLiveCamerasCreated;
        }
    }
}
