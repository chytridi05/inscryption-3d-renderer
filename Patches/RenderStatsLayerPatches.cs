using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(RenderStatsLayer))]
internal static class RenderStatsLayerPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(DiskRenderStatsLayer.RenderCard))]
    private static void RenderCard(ref CardRenderInfo info)
    {
        info = (CardRenderInfo)AccessTools.Method(typeof(object), "MemberwiseClone").Invoke(info, null);
    }
}
