using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(RenderStatsLayer))]
internal static class RenderStatsLayerPatches
{
    [HarmonyPrefix, HarmonyPatch(typeof(DiskRenderStatsLayer), nameof(DiskRenderStatsLayer.RenderCard)), HarmonyPatch(typeof(GravestoneRenderStatsLayer), nameof(GravestoneRenderStatsLayer.RenderCard)), HarmonyPatch(typeof(CanvasRenderStatsLayer), nameof(CanvasRenderStatsLayer.RenderCard))]
    private static void RenderCard(ref CardRenderInfo info)
    {
        info = (CardRenderInfo)AccessTools.Method(typeof(object), "MemberwiseClone").Invoke(info, null);
    }
}
