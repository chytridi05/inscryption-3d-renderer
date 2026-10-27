using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardRenderCamera))]
public static class CardRenderCameraPatches
{
    public static CardRenderCamera GetCardRendererCamera(this RenderStatsLayer layer)
    {
        if (layer is PaperRenderStatsLayer)
        {
            if (layer is CanvasRenderStatsLayer)
            {
                return Plugin.CardRenderCamera_Magnificus;
            }
            return Plugin.CardRenderCamera;
        }
        else if (layer is DiskRenderStatsLayer)
        {
            return Plugin.CardRenderCamera_Part3;
        }
        return Plugin.CardRenderCamera_Grimora;
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.LiveRenderCard))]
    private static void LiveRenderCard(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetCardRendererCamera();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.GetLiveRenderCamera))]
    private static void GetLiveRenderCamera(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetCardRendererCamera();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.StopLiveRenderCard))]
    private static void StopLiveRenderCard(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetCardRendererCamera();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.QueueStatsLayerForRender))]
    private static void QueueStatsLayerForRender(ref CardRenderCamera __instance, RenderStatsLayer layer)
    {
        __instance = layer.GetCardRendererCamera();
    }
}
