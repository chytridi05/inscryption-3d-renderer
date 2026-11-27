using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extensions and patches for selecting card render cameras by card temple.
/// </summary>
[HarmonyPatch(typeof(CardRenderCamera))]
public static class CardRenderCameraPatches
{
    private sealed class RenderRequest
    {
        internal CardAnimationControllerManager Manager;
        internal RenderStatsLayer Layer;
        internal uint Revision;
        internal uint SurfaceRevision;
        internal bool Auxiliary;
    }
    private static readonly ConditionalWeakTable<CardRenderInfo, RenderRequest> renderRequests = new();
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.QueueStatsLayerForRender)), HarmonyPatch(nameof(CardRenderCamera.LiveRenderCard))]
    private static void MarkRenderRequest(ref CardRenderInfo info, RenderStatsLayer layer, MethodBase __originalMethod)
    {
        if (info?.baseInfo == null || layer == null)
        {
            return;
        }
        Card card = layer.GetComponentInParent<Card>();
        CardAnimationControllerManager manager = card != null ? card.GetComponent<CardAnimationControllerManager>() : null;
        if (manager == null || !manager.TryGetMainRenderBinding(out _, out RenderStatsLayer mainLayer) || !manager.OwnsRenderLayer(layer))
        {
            return;
        }
        bool auxiliary = layer != mainLayer;
        bool queued = __originalMethod.Name == nameof(CardRenderCamera.QueueStatsLayerForRender);
        bool tracksLiveCost = layer is CanvasRenderStatsLayer or GravestoneRenderStatsLayer
            ? CommunityCostReader.Current != null
            : layer is PaperRenderStatsLayer && CommunityPaperCostPatch.AppliesInCurrentAct;
        if (auxiliary || queued || tracksLiveCost)
        {
            info = (CardRenderInfo)AccessTools.Method(typeof(object), "MemberwiseClone").Invoke(info, null);
            renderRequests.Add(info, new RenderRequest
            {
                Manager = manager,
                Layer = layer,
                Revision = manager.RenderBindingRevision,
                SurfaceRevision = manager.GetSurfaceRevision(layer),
                Auxiliary = auxiliary
            });
        }
    }
    internal static RenderStatsLayer GetAuxiliaryRenderLayer(CardRenderInfo info)
    {
        return info != null && renderRequests.TryGetValue(info, out RenderRequest request) && request.Auxiliary ? request.Layer : null;
    }
    internal static RenderStatsLayer GetMainRenderLayer(CardRenderInfo info, bool requireCurrent = true)
    {
        return info != null && renderRequests.TryGetValue(info, out RenderRequest request) && !request.Auxiliary
            && (!requireCurrent || IsCurrentRequest(request, request.Layer)) ? request.Layer : null;
    }
    internal static bool IsMainPaperRequest(CardRenderInfo info)
    {
        return info != null && renderRequests.TryGetValue(info, out RenderRequest request) && !request.Auxiliary
            && request.Layer is PaperRenderStatsLayer and not CanvasRenderStatsLayer;
    }
    internal static bool DrawsBorrowedPaperIcons(CardRenderInfo info, PaperRenderStatsLayer layer)
    {
        return info != null && renderRequests.TryGetValue(info, out RenderRequest request) && request.Manager != null
            && request.Manager.TryGetBorrowedAbilityIcons(out PaperRenderStatsLayer borrowedLayer, out _) && layer == borrowedLayer;
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(CardRenderCamera.UpdateTextureWhenReady), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> AssignCurrentSnapshots(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
    {
        List<CodeInstruction> code = instructions.ToList();
        FieldInfo info = AccessTools.Field(__originalMethod.DeclaringType, "info");
        MethodInfo main = AccessTools.Method(typeof(CardRenderCamera), nameof(CardRenderCamera.SetRenderLayerMainTexture));
        MethodInfo emission = AccessTools.Method(typeof(CardRenderCamera), nameof(CardRenderCamera.SetRenderLayerEmissionTexture));
        if (info?.FieldType != typeof(CardRenderInfo) || code.Count(item => item.Calls(main)) != 1 || code.Count(item => item.Calls(emission)) != 1)
        {
            Debug.LogWarning("3DRenderer: could not locate both snapshot texture assignments.");
            return code;
        }
        for (int index = code.Count - 1; index >= 0; index--)
        {
            CodeInstruction item = code[index];
            bool assignMain = item.Calls(main);
            if (assignMain || item.Calls(emission))
            {
                code.InsertRange(index, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(item),
                    new CodeInstruction(OpCodes.Ldfld, info),
                    new CodeInstruction(assignMain ? OpCodes.Ldc_I4_0 : OpCodes.Ldc_I4_1)
                });
                item.opcode = OpCodes.Call;
                item.operand = AccessTools.Method(typeof(CardRenderCameraPatches), nameof(AssignSnapshot));
            }
        }
        return code;
    }
    private static void AssignSnapshot(CardRenderCamera camera, RenderStatsLayer layer, Texture texture, CardRenderInfo info, bool emission)
    {
        if (info != null && renderRequests.TryGetValue(info, out RenderRequest request) && !IsCurrentRequest(request, layer))
        {
            UnityEngine.Object.Destroy(texture);
            return;
        }
        if (emission)
        {
            camera.SetRenderLayerEmissionTexture(layer, texture);
        }
        else
        {
            camera.SetRenderLayerMainTexture(layer, texture);
        }
    }
    private static bool IsCurrentRequest(RenderRequest request, RenderStatsLayer layer)
    {
        return request.Manager != null && layer != null && request.Layer == layer && layer.enabled
            && request.Manager.TryGetMainRenderBinding(out _, out _) && request.Revision == request.Manager.RenderBindingRevision
            && request.SurfaceRevision == request.Manager.GetSurfaceRevision(layer);
    }
    // Community Patch configures live stat icons on the camera passed to its prefix.
    [HarmonyBefore("community.inscryption.patch")]
    [HarmonyPrefix, HarmonyPatch(nameof(CardRenderCamera.LiveRenderCard)), HarmonyPatch(nameof(CardRenderCamera.GetLiveRenderCamera)), HarmonyPatch(nameof(CardRenderCamera.StopLiveRenderCard)), HarmonyPatch(nameof(CardRenderCamera.QueueStatsLayerForRender))]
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
    [HarmonyPostfix, HarmonyPatch(typeof(RenderStatsLayer), nameof(RenderStatsLayer.AssignCopiedRenderTexture))]
    private static void AssignCopiedRenderTexture(RenderStatsLayer __instance, bool emission)
    {
        if (!emission && __instance is PaperRenderStatsLayer layer)
        {
            layer.GetComponentInParent<CardAnimationControllerManager>()?.ShowPaperAbilityLayer(layer);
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
    [HarmonyPostfix, HarmonyPatch(nameof(CardRenderCamera.TryCreateCameraForLiveRender))]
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
