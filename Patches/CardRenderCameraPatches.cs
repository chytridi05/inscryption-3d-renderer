using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardRenderCamera))]
public static class CardRenderCameraPatches
{
    public static CardRenderCamera GetRenderCamera(this RenderStatsLayer layer)
    {
        switch (layer.GetType().GetTemple())
        {
            case CardTemple.Nature:
                return Plugin.CardRenderCamera;
            case CardTemple.Undead:
                return Plugin.CardRenderCamera_Grimora;
            case CardTemple.Wizard:
                return Plugin.CardRenderCamera_Magnificus;
            case CardTemple.Tech:
                return Plugin.CardRenderCamera_Part3;
        }
        return null;
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.LiveRenderCard))]
    private static void LiveRenderCard(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetRenderCamera();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.GetLiveRenderCamera))]
    private static void GetLiveRenderCamera(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetRenderCamera();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.StopLiveRenderCard))]
    private static void StopLiveRenderCard(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetRenderCamera();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.QueueStatsLayerForRender))]
    private static void QueueStatsLayerForRender(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetRenderCamera();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardRenderCamera.TryCreateCameraForLiveRender))]
    private static void TryCreateCameraForLiveRender(CardRenderCamera __instance)
    {
        int totalLiveCamerasCreated = __instance.totalLiveCamerasCreated;
        Plugin.CardRenderCamera.GetComponent<CardRenderCamera>().totalLiveCamerasCreated = totalLiveCamerasCreated;
        Plugin.CardRenderCamera_Grimora.GetComponent<CardRenderCamera>().totalLiveCamerasCreated = totalLiveCamerasCreated;
        Plugin.CardRenderCamera_Magnificus.GetComponent<CardRenderCamera>().totalLiveCamerasCreated = totalLiveCamerasCreated;
        Plugin.CardRenderCamera_Part3.GetComponent<CardRenderCamera>().totalLiveCamerasCreated = totalLiveCamerasCreated;
    }
}
