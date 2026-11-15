using HarmonyLib;

namespace DiskCardGame.Patches;

/// <summary>
/// Extensions and patches for selecting card render cameras by card temple.
/// </summary>
[HarmonyPatch(typeof(CardRenderCamera))]
public static class CardRenderCameraPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(nameof(CardRenderCamera.LiveRenderCard))]
    [HarmonyPatch(nameof(CardRenderCamera.GetLiveRenderCamera))]
    [HarmonyPatch(nameof(CardRenderCamera.StopLiveRenderCard))]
    [HarmonyPatch(nameof(CardRenderCamera.QueueStatsLayerForRender))]
    private static void GetLiveRenderCamera(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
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
    [HarmonyPostfix, HarmonyPatch(nameof(CardRenderCamera.TryCreateCameraForLiveRender))]
    private static void TryCreateCameraForLiveRender(CardRenderCamera __instance)
    {
        for (int i = 0; i < 4; i++)
        {
            CardRenderCameras[i].totalLiveCamerasCreated = __instance.totalLiveCamerasCreated;
        }
    }
}
