using BepInEx.Bootstrap;
using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

internal static class CommunityPatchCompatibility
{
    internal const string Guid = "community.inscryption.patch";
    private static readonly Version nativeDiskFixVersion = new(2, 24, 2);

    internal static bool NeedsLegacyDiskPatches => Chainloader.PluginInfos.TryGetValue(Guid, out var plugin)
        && plugin.Metadata.Version < nativeDiskFixVersion;

    internal static MethodInfo FindMethod(string type, string method, params Type[] parameters)
    {
        if (!Chainloader.PluginInfos.TryGetValue(Guid, out var plugin) || plugin.Instance == null)
        {
            return null;
        }

        Type owner = plugin.Instance.GetType().Assembly.GetType("InscryptionCommunityPatch.Card." + type);
        return owner == null ? null : AccessTools.DeclaredMethod(owner, method, parameters);
    }
}

[HarmonyPatch]
internal static class CommunityStatIconPatch
{
    private static bool Prepare() => TargetMethod() != null;

    private static MethodInfo TargetMethod() => CommunityPatchCompatibility.NeedsLegacyDiskPatches
        ? CommunityPatchCompatibility.FindMethod("Part3StatIcons", "UpdateLiveRenderedCard", typeof(Card).MakeByRefType())
        : null;

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> code = instructions.ToList();
        MethodInfo gameObject = AccessTools.PropertyGetter(typeof(Component), nameof(Component.gameObject));
        MethodInfo lookup = AccessTools.DeclaredMethod(typeof(GameObject), nameof(GameObject.GetComponentInChildren), Type.EmptyTypes, new[] { typeof(CardStatIcons) });
        int[] sites = Enumerable.Range(1, Math.Max(0, code.Count - 1))
            .Where(i => code[i - 1].Calls(gameObject) && code[i].Calls(lookup))
            .ToArray();
        if (sites.Length != 1)
        {
            Debug.LogWarning("3DRenderer: could not locate the Community Patch stat icon lookup.");
            return code;
        }

        int site = sites[0];
        code[site - 1].opcode = OpCodes.Call;
        code[site - 1].operand = AccessTools.Method(typeof(CommunityStatIconPatch), nameof(GetBoundStatIcons));
        code[site].opcode = OpCodes.Nop;
        code[site].operand = null;
        return code;
    }

    private static CardStatIcons GetBoundStatIcons(Card card)
    {
        if (card.TryGetComponent(out CardAnimationControllerManager manager) && manager.TryGetMainRenderBinding(out _, out RenderStatsLayer layer))
        {
            return layer is DiskRenderStatsLayer ? card.statIcons : null;
        }

        return card.gameObject.GetComponentInChildren<CardStatIcons>();
    }
}
