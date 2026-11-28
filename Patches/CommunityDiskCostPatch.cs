using HarmonyLib;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch]
internal static partial class CommunityDiskCostPatch
{
    private const string Part3CardCostRender = "Part3CardCostRender";
    private const string DiskPath = "Anim/CardBase/";
    private const string EnergyLights = DiskPath + "Top/EnergyCostLights";
    private const string UpperGemContainer = DiskPath + "Top/Gems";
    private static readonly Type[] GemContainerParameters =
        { typeof(Card), typeof(bool), typeof(GameObject), typeof(bool), typeof(GemType?), typeof(float) };

    private static MethodInfo FindMethod(Type owner, string name, params Type[] parameters) =>
        CommunityPatchCompatibility.FindDeclaredMethod(owner, name, parameters);

    private static bool IsLegacy(Type owner) =>
        FindMethod(owner, "GetDiskCostPiece", typeof(Card), typeof(string)) == null
        && FindMethod(owner, "GenerateSingleAdditionalCostContainer", typeof(Card), typeof(int))?.ReturnType == typeof(GameObject);

    private static MethodInfo LegacyMethod(string name, params Type[] parameters)
    {
        Type owner = CommunityPatchCompatibility.FindType(Part3CardCostRender);
        MethodInfo method = IsLegacy(owner) ? FindMethod(owner, name, parameters) : null;
        return method?.IsStatic == true ? method : null;
    }

    private static bool Prepare() => TargetMethod() != null && PrepareContainers() && PrepareGems();

    private static MethodInfo TargetMethod() => LegacyMethod("DisplayAlternateCostSingle", typeof(Card));

    private static bool Prefix(Card __0) => __0 != null && __0.Info != null;

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod, ILGenerator generator)
    {
        List<CodeInstruction> code = instructions.ToList();
        Type owner = __originalMethod.DeclaringType;
        if (!IsLegacy(owner))
        {
            return code;
        }

        MethodInfo getPiece = FindMethod(owner, "GetPiece", typeof(Card), typeof(string));
        MethodInfo getCostContainers = FindMethod(owner, "GetCostContainers", typeof(Card), typeof(int));
        MethodInfo getGemCostContainers = FindMethod(owner, "GetGemCostContainer", GemContainerParameters);
        MethodInfo setActive = AccessTools.Method(typeof(GameObject), nameof(GameObject.SetActive));
        Type costType = owner.GetNestedType("CustomCostRenderInfo");
        ConstructorInfo costConstructor = costType?.GetConstructor(new[] { typeof(string) });
        if (getPiece == null || getCostContainers == null || getGemCostContainers == null || costConstructor == null || code.Count < 5)
        {
            return WarnInvalidRender(code);
        }
        Type listType = typeof(List<>).MakeGenericType(costType);
        MethodInfo costCount = AccessTools.PropertyGetter(listType, nameof(List<object>.Count));
        MethodInfo clearGems = AccessTools.Method(typeof(List<Tuple<GemType, int, Renderer>>), nameof(List<object>.Clear));

        int[] lightCalls = Enumerable.Range(2, code.Count - 4).Where(i => code[i].Calls(getPiece)
            && LoadsString(code[i - 1], EnergyLights) && code[i - 2].IsLdarg(0) && code[i + 2].Calls(setActive)).ToArray();
        int energy = code.FindIndex(item => LoadsString(item, "Energy"));
        int draw = code.FindIndex(item => item.Calls(getCostContainers));
        if (lightCalls.Length != 2 || energy < 0 || energy >= code.Count - 1 || !Equals(code[energy + 1].operand, costConstructor) || draw < 3
            || !code[draw - 3].IsLdarg(0) || !code[draw - 2].IsLdloc() || !code[draw - 1].Calls(costCount))
        {
            return WarnInvalidRender(code);
        }

        int nativeBranch = lightCalls[0] - 2;
        Type costCallback = typeof(Action<,>).MakeGenericType(typeof(CardInfo), listType);
        int condition = code.FindLastIndex(nativeBranch - 1,
            item => item.operand is MethodInfo method && method.Name == "Invoke" && method.DeclaringType == costCallback) + 1;
        if (condition == 0 || condition >= nativeBranch || code.GetRange(condition, nativeBranch - condition).Count(item => item.Calls(costCount)) != 2
            || code.Skip(condition).Take(nativeBranch - condition).Any(item => item.blocks.Count != 0))
        {
            return WarnInvalidRender(code);
        }

        int[] gemLookups = Enumerable.Range(draw, code.Count - draw).Where(i => code[i].operand is MethodInfo method
            && method.DeclaringType == typeof(Enumerable) && method.Name == nameof(Enumerable.First)
            && method.IsGenericMethod && method.GetGenericArguments()[0] == costType).ToArray();
        int[] gemCalls = Enumerable.Range(draw, code.Count - draw).Where(i => code[i].Calls(getGemCostContainers)).ToArray();
        int clear = code.FindIndex(item => item.Calls(clearGems));
        if (gemLookups.Length != 4 || gemCalls.Length != gemLookups.Length || clear <= gemCalls.Last())
        {
            return WarnInvalidRender(code);
        }

        Label[] skipGems = new Label[gemLookups.Length];
        for (int i = 0; i < gemLookups.Length; i++)
        {
            int end = code.FindIndex(gemCalls[i], item => item.opcode == OpCodes.Endfinally);
            if (end < 0 || gemLookups[i] >= gemCalls[i] || !code[gemLookups[i] + 1].IsStloc())
            {
                return WarnInvalidRender(code);
            }
            int leave = code.FindLastIndex(end, end - gemCalls[i], item => item.opcode == OpCodes.Leave || item.opcode == OpCodes.Leave_S);
            if (leave < 0 || code[leave].operand is not Label skip)
            {
                return WarnInvalidRender(code);
            }
            skipGems[i] = skip;
        }

        foreach (int light in lightCalls)
        {
            code[light].operand = AccessTools.Method(typeof(CommunityDiskCostPatch), nameof(GetDiskCostPiece));
            code[light + 2].opcode = OpCodes.Call;
            code[light + 2].operand = AccessTools.Method(typeof(CommunityDiskCostPatch), nameof(SetActiveIfPresent));
        }

        // The panel setup and native-cost path already clear the owned clones.
        code[clear].opcode = OpCodes.Pop;
        code[clear].operand = null;
        for (int i = gemLookups.Length - 1; i >= 0; i--)
        {
            code[gemCalls[i]].operand = AccessTools.Method(typeof(CommunityDiskCostPatch), nameof(GetOwnedGemCostContainers));
            int lookup = gemLookups[i];
            code[lookup].operand = AccessTools.Method(typeof(CommunityDiskCostPatch), nameof(FindGemCost)).MakeGenericMethod(costType);
            code.InsertRange(lookup + 2, new[] { LoadStoredLocal(code[lookup + 1]), new CodeInstruction(OpCodes.Brfalse, skipGems[i]) });
        }

        // Preserve the original cost reads and callbacks, including their order.
        LocalBuilder nativeEnergy = generator.DeclareLocal(typeof(object));
        Label alternateCosts = generator.DefineLabel();
        code[draw - 3].labels.Add(alternateCosts);
        CodeInstruction loadCosts = new(code[draw - 2].opcode, code[draw - 2].operand);
        List<CodeInstruction> originalCondition = code.GetRange(condition, nativeBranch - condition);
        CodeInstruction start = new(OpCodes.Ldarg_0);
        start.labels.AddRange(originalCondition.SelectMany(item => item.labels));
        code.RemoveRange(condition, originalCondition.Count);
        code.InsertRange(condition, new[]
        {
            start,
            loadCosts,
            new CodeInstruction(OpCodes.Ldloc, nativeEnergy),
            CodeInstruction.Call(typeof(CommunityDiskCostPatch), nameof(ShouldUseNativeCosts)),
            new CodeInstruction(OpCodes.Brfalse, alternateCosts),
            new CodeInstruction(OpCodes.Ldarg_0),
            CodeInstruction.Call(typeof(CommunityDiskCostPatch), nameof(HidePreviousCosts))
        });
        code.InsertRange(energy + 2, new[] { new CodeInstruction(OpCodes.Dup), new CodeInstruction(OpCodes.Stloc, nativeEnergy) });
        return code;
    }

    private static List<CodeInstruction> WarnInvalidRender(List<CodeInstruction> code)
    {
        Debug.LogWarning("3DRenderer: unrecognized Community Patch Disk cost renderer.");
        return code;
    }

    private static bool LoadsString(CodeInstruction instruction, string value) =>
        instruction.opcode == OpCodes.Ldstr && Equals(instruction.operand, value);

    private static CodeInstruction LoadStoredLocal(CodeInstruction store)
    {
        if (store.opcode == OpCodes.Stloc_0) return new CodeInstruction(OpCodes.Ldloc_0);
        if (store.opcode == OpCodes.Stloc_1) return new CodeInstruction(OpCodes.Ldloc_1);
        if (store.opcode == OpCodes.Stloc_2) return new CodeInstruction(OpCodes.Ldloc_2);
        if (store.opcode == OpCodes.Stloc_3) return new CodeInstruction(OpCodes.Ldloc_3);
        return new CodeInstruction(OpCodes.Ldloc, store.operand);
    }

    private static GameObject GetDiskCostPiece(Card card, string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }
        if (!key.StartsWith(DiskPath, StringComparison.Ordinal))
        {
            return card.transform.Find(key)?.gameObject;
        }
        if (card.StatsLayer is not DiskRenderStatsLayer layer || layer == null)
        {
            return null;
        }
        return key == EnergyLights && layer.energyCells != null
            ? layer.energyCells.gameObject
            : layer.transform.Find(key.Substring(DiskPath.Length))?.gameObject;
    }

    private static bool IsNativeCostOnly(IList costs, object nativeEnergy) =>
        costs.Count == 0 || (nativeEnergy != null && costs.Count == 1 && ReferenceEquals(costs[0], nativeEnergy));

    private static bool ShouldUseNativeCosts(Card card, IList costs, object nativeEnergy) =>
        IsNativeCostOnly(costs, nativeEnergy) || GetDiskCostPiece(card, UpperGemContainer) == null;

    private static void HidePreviousCosts(Card card)
    {
        if (card.StatsLayer is not DiskRenderStatsLayer layer)
        {
            return;
        }
        RemoveGemCosts(layer);
        foreach (GameObject container in getCostContainers(layer).ToArray())
        {
            SetActiveIfPresent(container, false);
        }
    }

    private static void SetActiveIfPresent(GameObject piece, bool active)
    {
        if (piece != null)
        {
            piece.SetActive(active);
        }
    }

    private static T FindGemCost<T>(IEnumerable<T> costs, Func<T, bool> matches) where T : class =>
        costs.FirstOrDefault(cost => cost != null && GemCost<T>.GetId(cost) != null && matches(cost) && GemCost<T>.GetContainer(cost) != null);

    private static class GemCost<T> where T : class
    {
        internal static readonly Func<T, string> GetId = (Func<T, string>)AccessTools.PropertyGetter(typeof(T), "CostId").CreateDelegate(typeof(Func<T, string>));
        internal static readonly Func<T, GameObject> GetContainer = (Func<T, GameObject>)AccessTools.PropertyGetter(typeof(T), "CostContainer").CreateDelegate(typeof(Func<T, GameObject>));
    }
}
