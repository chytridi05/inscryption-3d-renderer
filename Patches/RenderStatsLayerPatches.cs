using HarmonyLib;
using System.Reflection;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(RenderStatsLayer))]
internal static class RenderStatsLayerPatches
{
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(DiskRenderStatsLayer), nameof(DiskRenderStatsLayer.RenderCard));
        yield return AccessTools.Method(typeof(GravestoneRenderStatsLayer), nameof(GravestoneRenderStatsLayer.RenderCard));
        yield return AccessTools.Method(typeof(CanvasRenderStatsLayer), nameof(CanvasRenderStatsLayer.RenderCard));
    }
    [HarmonyPrefix]
    private static void RenderCard(ref CardRenderInfo info)
    {
        info = (CardRenderInfo)AccessTools.Method(typeof(object), "MemberwiseClone").Invoke(info, null);
    }
}
