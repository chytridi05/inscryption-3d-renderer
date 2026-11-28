using BepInEx.Bootstrap;
using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

internal static class CommunityPatchCompatibility
{
    internal const string Guid = "community.inscryption.patch";
    internal const string ApiGuid = "cyantist.inscryption.api";

    internal static Type FindPluginType(string guid, string fullTypeName)
    {
        return Chainloader.PluginInfos.TryGetValue(guid, out var plugin) && plugin.Instance != null
            ? plugin.Instance.GetType().Assembly.GetType(fullTypeName)
            : null;
    }

    internal static Type FindType(string type) => FindPluginType(Guid, "InscryptionCommunityPatch.Card." + type);

    internal static MethodInfo FindMethod(string type, string method, params Type[] parameters) =>
        FindDeclaredMethod(FindType(type), method, parameters);

    internal static MethodInfo FindDeclaredMethod(Type type, string method, params Type[] parameters)
    {
        const BindingFlags flags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        MethodInfo[] matches = type?.GetMethods(flags)
            .Where(candidate => candidate.Name == method && !candidate.ContainsGenericParameters
                && (parameters == null || candidate.GetParameters().Select(parameter => parameter.ParameterType).SequenceEqual(parameters)))
            .Take(2).ToArray();
        return matches?.Length == 1 ? matches[0] : null;
    }
}

[HarmonyPatch]
internal static class CommunityStatIconPatch
{
    private const string live = "UpdateLiveRenderedCard";
    private const string displayer = "UpdateCardDisplayer";
    private const string camera = "UpdateCamera";

    private static bool Prepare() => TargetMethods().Any();

    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach ((string name, Type instance) in new[] { (live, typeof(Card)), (displayer, typeof(CardDisplayer3D)), (camera, typeof(CardRenderCamera)) })
        {
            MethodInfo method = CommunityPatchCompatibility.FindMethod("Part3StatIcons", name, instance.MakeByRefType());
            if (method?.IsStatic == true && method.ReturnType == typeof(void)
                && FindLegacyLookup(method, PatchProcessor.GetOriginalInstructions(method)) >= 0)
            {
                yield return method;
            }
        }
    }

    private static int FindLegacyLookup(MethodBase method, List<CodeInstruction> code)
    {
        MethodInfo gameObject = AccessTools.PropertyGetter(typeof(Component), nameof(Component.gameObject));
        MethodInfo lookup = AccessTools.DeclaredMethod(typeof(GameObject), nameof(GameObject.GetComponentInChildren), Type.EmptyTypes, new[] { typeof(CardStatIcons) });
        int[] sites = Enumerable.Range(2, Math.Max(0, code.Count - 3))
            .Where(i => code[i - 2].opcode == OpCodes.Ldarg_0 && code[i - 1].opcode == OpCodes.Ldind_Ref
                && code[i].Calls(gameObject) && code[i + 1].Calls(lookup))
            .ToArray();
        if (sites.Length != 1)
        {
            return -1;
        }

        MethodInfo save = AccessTools.PropertyGetter(typeof(SaveManager), nameof(SaveManager.SaveFile));
        MethodInfo part3 = AccessTools.PropertyGetter(typeof(SaveFile), nameof(SaveFile.IsPart3));
        int site = sites[0];
        bool legacyGuard = method.Name switch
        {
            live => site == 8 && code[0].Calls(save) && (code[1].opcode == OpCodes.Brfalse || code[1].opcode == OpCodes.Brfalse_S)
                && code[2].Calls(save) && code[3].Calls(part3) && IsBranchTrue(code[4]) && code[5].opcode == OpCodes.Ret,
            displayer => site == 7 && code[2].opcode == OpCodes.Isinst && Equals(code[2].operand, typeof(DiskScreenCardDisplayer)),
            camera => site == 6 && code[0].Calls(save) && code[1].Calls(part3) && IsBranchTrue(code[2]) && code[3].opcode == OpCodes.Ret,
            _ => false
        };
        return legacyGuard ? site : -1;
    }

    private static bool IsBranchTrue(CodeInstruction instruction) => instruction.opcode == OpCodes.Brtrue || instruction.opcode == OpCodes.Brtrue_S;

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
    {
        List<CodeInstruction> code = instructions.ToList();
        int site = FindLegacyLookup(__originalMethod, code);
        if (site < 0)
        {
            Debug.LogWarning("3DRenderer: could not locate the Community Patch stat icon lookup.");
            return code;
        }

        if (__originalMethod.Name == camera)
        {
            // Both render paths call DisplayInfo on the selected displayer.
            return new[] { new CodeInstruction(OpCodes.Ret) };
        }

        MethodInfo binding;
        if (__originalMethod.Name == live)
        {
            // The active Disk layer controls this path even outside Part 3.
            for (int index = 0; index < site - 2; index++)
            {
                code[index].opcode = OpCodes.Nop;
                code[index].operand = null;
            }
            binding = AccessTools.Method(typeof(CommunityStatIconPatch), nameof(GetBoundStatIcons));
        }
        else
        {
            binding = AccessTools.PropertyGetter(typeof(CardDisplayer3D), nameof(CardDisplayer3D.StatIcons));
        }

        code[site].opcode = __originalMethod.Name == live ? OpCodes.Call : OpCodes.Callvirt;
        code[site].operand = binding;
        code[site + 1].opcode = OpCodes.Nop;
        code[site + 1].operand = null;
        return code;
    }

    private static CardStatIcons GetBoundStatIcons(Card card) => card != null && card.StatsLayer is DiskRenderStatsLayer ? card.statIcons : null;
}

[HarmonyPatch]
internal static class CommunityStatGemificationPatch
{
    private static Func<GemType, bool> opponentHasGem;

    private static bool Prepare()
    {
        MethodInfo target = TargetMethod();
        MethodInfo opponent = CommunityPatchCompatibility.FindMethod("Part3StatIcons", "OpponentHasGem", typeof(GemType));
        if (target == null || opponent?.IsStatic != true || opponent.ReturnType != typeof(bool))
        {
            return false;
        }

        opponentHasGem = (Func<GemType, bool>)opponent.CreateDelegate(typeof(Func<GemType, bool>));
        return true;
    }

    private static MethodInfo TargetMethod()
    {
        MethodInfo method = CommunityPatchCompatibility.FindMethod("Part3StatIcons", "RenderOpposingGemification", typeof(DiskRenderStatsLayer));
        if (method?.IsStatic != true || method.ReturnType != typeof(bool))
        {
            return null;
        }

        FieldInfo squares = AccessTools.Field(typeof(DiskRenderStatsLayer), nameof(DiskRenderStatsLayer.gemSquares));
        MethodInfo item = AccessTools.PropertyGetter(typeof(List<GameObject>), "Item");
        MethodInfo count = AccessTools.PropertyGetter(typeof(List<GameObject>), nameof(List<GameObject>.Count));
        MethodInfo active = AccessTools.PropertyGetter(typeof(GameObject), nameof(GameObject.activeInHierarchy));
        List<CodeInstruction> code = PatchProcessor.GetOriginalInstructions(method);
        return Enumerable.Range(0, Math.Max(0, code.Count - 3)).Count(i => code[i].LoadsField(squares)
            && code[i + 1].opcode == OpCodes.Ldc_I4_0 && code[i + 2].Calls(item) && code[i + 3].Calls(active)) == 1
            && !code.Any(instruction => instruction.Calls(count)) ? method : null;
    }

    private static bool Prefix(DiskRenderStatsLayer __0, ref bool __result)
    {
        __result = false;
        if (__0.gemSquares is not { Count: > 0 } || __0.gemSquares[0] == null || __0.gemRenderers == null)
        {
            return false;
        }

        PlayableCard card = __0.PlayableCard;
        if (card == null)
        {
            __result = true;
            return false;
        }

        if (__0.gemSquares[0].activeInHierarchy && GameFlowManager.IsCardBattle)
        {
            for (int index = 0; index < __0.gemRenderers.Count; index++)
            {
                Renderer renderer = __0.gemRenderers[index];
                if (renderer == null)
                {
                    continue;
                }

                GemType gem = (GemType)index;
                bool show = card.OpponentCard ? opponentHasGem(gem) : ResourcesManager.Instance != null && ResourcesManager.Instance.HasGem(gem);
                renderer.GetPropertyBlock(__0.gemsPropertyBlock);
                __0.gemsPropertyBlock.SetColor("_EmissionColor", show ? Color.white : Color.black);
                renderer.SetPropertyBlock(__0.gemsPropertyBlock);
            }
        }

        return false;
    }
}
