using HarmonyLib;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extensions and patches for selecting card render cameras by card temple.
/// </summary>
[HarmonyPatch(typeof(CardRenderCamera))]
public static class CardRenderCameraPatches
{
    private static readonly ConditionalWeakTable<CardRenderInfo, RenderStatsLayer> auxiliaryRenders = new();
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.QueueStatsLayerForRender)), HarmonyPatch(nameof(CardRenderCamera.LiveRenderCard))]
    private static void MarkAuxiliaryRender(ref CardRenderInfo info, RenderStatsLayer layer)
    {
        if (info?.baseInfo == null || layer == null)
        {
            return;
        }
        Card card = layer.GetComponentInParent<Card>();
        RenderStatsLayer mainLayer = card != null ? card.StatsLayer : null;
        if (mainLayer != null && layer != mainLayer)
        {
            info = (CardRenderInfo)AccessTools.Method(typeof(object), "MemberwiseClone").Invoke(info, null);
            auxiliaryRenders.Add(info, layer);
        }
    }
    internal static RenderStatsLayer GetAuxiliaryRenderLayer(CardRenderInfo info)
    {
        return info != null && auxiliaryRenders.TryGetValue(info, out RenderStatsLayer layer) ? layer : null;
    }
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
    [HarmonyPostfix, HarmonyPatch("SetRenderLayerMainTexture")]
    private static void SetRenderLayerMainTexture(RenderStatsLayer layer, Texture tex)
    {
        if (tex != null && layer is PaperRenderStatsLayer paperLayer)
        {
            paperLayer.GetComponentInParent<CardAnimationControllerManager>()?.ShowPaperAbilityLayer(paperLayer);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardRenderCamera.ValidTextureAssignment))]
    private static void ValidTextureAssignment(RenderStatsLayer layer, Texture tex, ref bool __result)
    {
        if (__result && layer is PaperRenderStatsLayer and not RenderLiveStatsLayer && !layer.enabled && layer.GetComponents<PaperRenderStatsLayer>().Any(x => x.enabled))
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
