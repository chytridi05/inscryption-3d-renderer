using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardDisplayer), nameof(CardDisplayer.DisplayInfo))]
internal static class CommunityPaperCostPatch
{
    private static MethodInfo formatCost;
    private static object oversizedDecal;
    internal static bool AppliesInCurrentAct => oversizedDecal != null && SaveManager.SaveFile is { IsPart1: false };

    private static bool Prepare()
    {
        oversizedDecal = null;
        formatCost = CommunityPatchCompatibility.FindMethod("CardCostRender", "FinalCostSprite", parameters: null);
        ParameterInfo[] parameters = formatCost?.GetParameters();
        if (formatCost?.ReturnType != typeof(Sprite) || parameters.Length != 4
            || parameters[0].ParameterType != typeof(CardInfo) || parameters[1].ParameterType != typeof(PlayableCard)
            || !parameters[2].ParameterType.IsEnum || parameters[3].ParameterType != typeof(int)
            || !Enum.IsDefined(parameters[2].ParameterType, "OversizedCostDecal"))
        {
            return false;
        }

        oversizedDecal = Enum.Parse(parameters[2].ParameterType, "OversizedCostDecal");
        return true;
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> code = instructions.ToList();
        MethodInfo setCost = AccessTools.Method(typeof(CardDisplayer), nameof(CardDisplayer.SetCostSprite));
        int site = code.FindIndex(item => item.Calls(setCost));
        if (site < 0 || code.FindLastIndex(item => item.Calls(setCost)) != site)
        {
            Debug.LogWarning("3DRenderer: could not locate the Paper displayer's cost assignment.");
            return code;
        }

        CodeInstruction call = code[site];
        code.InsertRange(site, new[]
        {
            new CodeInstruction(OpCodes.Ldarg_1).MoveLabelsFrom(call),
            new CodeInstruction(OpCodes.Ldarg_2)
        });
        call.opcode = OpCodes.Call;
        call.operand = AccessTools.Method(typeof(CommunityPaperCostPatch), nameof(DisplayPaperCost));
        return code;
    }

    private static void DisplayPaperCost(CardDisplayer displayer, CardRenderInfo info, PlayableCard playableCard)
    {
        if (CommunityCanvasCostPatch.Applies(displayer, info))
        {
            Sprite sprite = null;
            if (!info.hiddenCost && CardRenderCameraPatches.GetMainRenderLayer(info) != null)
            {
                sprite = CommunityCostSprite.Create(CommunityCostReader.Current, info.baseInfo, playableCard, true, out _);
            }
            CostSpriteOwner.Assign(displayer.costRenderer, sprite);
            return;
        }

        // Community Patch already draws the combined Paper sprite in Act 1.
        if (displayer is CardDisplayer3D && displayer.costRenderer != null && AppliesInCurrentAct
            && CardRenderCameraPatches.IsMainPaperRequest(info))
        {
            Sprite sprite = (Sprite)formatCost.Invoke(null, new[] { info.baseInfo, playableCard, oversizedDecal, 28 });
            CostSpriteOwner.Assign(displayer.costRenderer, sprite);
            return;
        }

        displayer.SetCostSprite();
    }
}

[HarmonyPatch]
internal static class CommunityCanvasCostPatch
{
    private static bool Prepare() => TargetMethod() != null && CommunityCostReader.Current != null;

    private static MethodInfo TargetMethod() => CommunityPatchCompatibility.FindMethod("CardCostRender", "CreateFullCostSprite",
        typeof(CardDisplayer), typeof(CardRenderInfo), typeof(PlayableCard));

    internal static bool Applies(CardDisplayer displayer, CardRenderInfo info)
    {
        return displayer is CardDisplayer3D && displayer.costRenderer != null
            && CardRenderCameraPatches.GetMainRenderLayer(info, requireCurrent: false) is CanvasRenderStatsLayer
            && CommunityCostReader.Current != null;
    }

    // The Community Patch postfix also runs for Canvas in Act 1.
    private static bool Prefix(CardDisplayer __0, CardRenderInfo __1) => !Applies(__0, __1);
}

[HarmonyPatch]
internal static class CommunityCostEmissionMaskPatch
{
    private static bool Prepare() => TargetMethods().Any();

    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (string name in new[] { "AddCostEmissionMaskOnAwake", "UpdateCostEmissionMask" })
        {
            MethodInfo method = CommunityPatchCompatibility.FindMethod("Part1CostEmissionMaskRender", name, typeof(CardDisplayer3D));
            if (method != null)
            {
                yield return method;
            }
        }
    }

    // Gravestone has cost text instead of a cost sprite, and Disk has neither mask input.
    private static bool Prefix(CardDisplayer3D __0) => SaveManager.SaveFile != null && __0.costRenderer != null && __0.emissivePortraitRenderer != null;
}

internal sealed class CostSpriteOwner : MonoBehaviour
{
    private Sprite sprite;

    internal static void Assign(SpriteRenderer renderer, Sprite replacement)
    {
        CostSpriteOwner owner = renderer.GetComponent<CostSpriteOwner>();
        if (replacement != null && owner == null)
        {
            owner = renderer.gameObject.AddComponent<CostSpriteOwner>();
        }
        renderer.sprite = replacement;
        if (owner != null)
        {
            owner.Replace(replacement);
        }
    }

    private void Replace(Sprite replacement)
    {
        if (sprite != null && sprite != replacement)
        {
            Destroy(sprite.texture);
            Destroy(sprite);
        }
        sprite = replacement;
    }

    private void OnDestroy() => Replace(null);
}

[HarmonyPatch]
internal static class CommunityDiskCostPatch
{
    private static Func<RenderStatsLayer, List<GameObject>> getCostContainers;

    private static bool Prepare()
    {
        if (TargetMethod() == null)
        {
            return false;
        }
        MethodInfo method = CommunityPatchCompatibility.FindMethod("Part3CardCostRender", "GetCostContainers", typeof(RenderStatsLayer));
        if (method?.ReturnType != typeof(List<GameObject>))
        {
            return false;
        }

        getCostContainers = (Func<RenderStatsLayer, List<GameObject>>)Delegate.CreateDelegate(typeof(Func<RenderStatsLayer, List<GameObject>>), method);
        return true;
    }

    private static MethodInfo TargetMethod() => CommunityPatchCompatibility.NeedsLegacyDiskPatches
        ? CommunityPatchCompatibility.FindMethod("Part3CardCostRender", "DisplayAlternateCostSingle", typeof(Card))
        : null;

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
    {
        List<CodeInstruction> code = instructions.ToList();
        MethodInfo resetGem = AccessTools.DeclaredMethod(__originalMethod.DeclaringType, "ResetBlueGemifyGem", new[] { typeof(Card), typeof(bool), typeof(bool) });
        MethodInfo drawCosts = AccessTools.DeclaredMethod(__originalMethod.DeclaringType, "GetCostContainers", new[] { typeof(Card), typeof(int) });
        int draw = code.FindIndex(item => item.Calls(drawCosts));
        int[] earlyReturns = Enumerable.Range(1, Math.Max(0, draw - 1))
            .Where(i => code[i - 1].Calls(resetGem) && code[i].opcode == OpCodes.Ret)
            .ToArray();
        if (earlyReturns.Length != 1)
        {
            Debug.LogWarning("3DRenderer: could not locate the Community Patch Disk cost early return.");
            return code;
        }

        // The regular cost path manages its own containers. The free and energy-only path leaves them visible.
        int site = earlyReturns[0];
        code.InsertRange(site, new[]
        {
            new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(code[site]),
            CodeInstruction.Call(typeof(CommunityDiskCostPatch), nameof(HidePreviousCosts))
        });
        return code;
    }

    private static void HidePreviousCosts(Card card)
    {
        if (!card.TryGetComponent(out CardAnimationControllerManager manager)
            || !manager.TryGetMainRenderBinding(out _, out RenderStatsLayer layer) || layer is not DiskRenderStatsLayer)
        {
            return;
        }

        foreach (GameObject container in getCostContainers(layer))
        {
            if (container != null && container.activeSelf)
            {
                container.SetActive(false);
            }
        }
    }
}
