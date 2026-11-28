using HarmonyLib;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DiskCardGame.Patches;

internal static partial class CommunityDiskCostPatch
{
    private static Func<RenderStatsLayer, List<GameObject>> getCostContainers;
    private static Func<Card, int, GameObject> createCostContainer;
    private static Func<RenderStatsLayer, List<Tuple<GemType, int, Renderer>>> getGemCostContainers;
    private static Func<List<Tuple<GemType, int, Renderer>>, Card, bool> validateGemCosts;
    private static Func<PlayableCard, List<GemType>> getPlayableGemsCost;
    private static ConditionalWeakTable<RenderStatsLayer, Card> cardLookup;
    private static readonly ConditionalWeakTable<RenderStatsLayer, List<(GameObject Clone, Tuple<GemType, int, Renderer> Entry)>> ownedGemClones = new();

    private static T Bind<T>(MethodInfo method) where T : Delegate =>
        method?.ReturnType == typeof(T).GetMethod("Invoke").ReturnType ? (T)method.CreateDelegate(typeof(T)) : null;

    private static bool PrepareContainers()
    {
        getCostContainers = Bind<Func<RenderStatsLayer, List<GameObject>>>(LegacyMethod("GetCostContainers", typeof(RenderStatsLayer)));
        createCostContainer = Bind<Func<Card, int, GameObject>>(LegacyMethod("GenerateSingleAdditionalCostContainer", typeof(Card), typeof(int)));
        return getCostContainers != null && createCostContainer != null;
    }

    private static bool PrepareGems()
    {
        getGemCostContainers = Bind<Func<RenderStatsLayer, List<Tuple<GemType, int, Renderer>>>>(LegacyMethod("GetGemCostContainer", typeof(RenderStatsLayer)));
        validateGemCosts = Bind<Func<List<Tuple<GemType, int, Renderer>>, Card, bool>>(
            LegacyMethod("ValidateContainer", typeof(List<Tuple<GemType, int, Renderer>>), typeof(Card)));
        Type cardExtensions = CommunityPatchCompatibility.FindPluginType(CommunityPatchCompatibility.ApiGuid, "InscryptionAPI.Card.CardExtensions");
        getPlayableGemsCost = Bind<Func<PlayableCard, List<GemType>>>(FindMethod(cardExtensions, "GemsCost", typeof(PlayableCard)));
        Type owner = CommunityPatchCompatibility.FindType(Part3CardCostRender);
        cardLookup = owner?.GetField("CardRenderReverseLookup", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null)
            as ConditionalWeakTable<RenderStatsLayer, Card>;
        return getGemCostContainers != null && validateGemCosts != null && getPlayableGemsCost != null && cardLookup != null;
    }

    [HarmonyPatch]
    private static class DiskNodeLookups
    {
        private static bool Prepare() => TargetMethods().Any();

        private static IEnumerable<MethodBase> TargetMethods()
        {
            MethodInfo create = LegacyMethod("GenerateSingleAdditionalCostContainer", typeof(Card), typeof(int));
            MethodInfo reset = LegacyMethod("ResetBlueGemifyGem", typeof(Card), typeof(bool), typeof(bool));
            return new[] { create, reset }.Where(method => method != null);
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
        {
            MethodInfo getPiece = FindMethod(__originalMethod.DeclaringType, "GetPiece", typeof(Card), typeof(string));
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.Calls(getPiece))
                {
                    instruction.operand = AccessTools.Method(typeof(CommunityDiskCostPatch), nameof(GetDiskCostPiece));
                }
                yield return instruction;
            }
        }
    }

    [HarmonyPatch]
    private static class DiskPanels
    {
        private static bool Prepare() => TargetMethod() != null && PrepareContainers() && PrepareGems();

        private static MethodInfo TargetMethod() => LegacyMethod("GetCostContainers", typeof(Card), typeof(int));

        private static bool Prefix(Card __0, int __1, ref List<GameObject> __result)
        {
            RenderStatsLayer layer = __0 == null ? null : __0.StatsLayer;
            if (layer == null)
            {
                __result = new();
                return false;
            }
            if (layer is not DiskRenderStatsLayer)
            {
                return true;
            }

            List<GameObject> containers = getCostContainers(layer);
            containers.RemoveAll(container => container == null);
            if (GetDiskCostPiece(__0, UpperGemContainer) != null)
            {
                while (containers.Count < __1)
                {
                    containers.Add(createCostContainer(__0, containers.Count));
                }

                List<Tuple<GemType, int, Renderer>> gems = getGemCostContainers(layer);
                ownedGemClones.TryGetValue(layer, out var clones);
                foreach (GameObject container in containers)
                {
                    foreach (Transform child in container.transform)
                    {
                        if (child.name != "TextureDisplayer" && !ContainsForeignGem(child, gems, clones)
                            && clones?.Any(gem => gem.Clone == child.gameObject) != true)
                        {
                            UnityEngine.Object.Destroy(child.gameObject);
                        }
                    }
                }
            }
            RemoveGemCosts(layer);
            __result = containers;
            return false;
        }
    }

    private static bool ContainsForeignGem(Transform child, List<Tuple<GemType, int, Renderer>> gems,
        List<(GameObject Clone, Tuple<GemType, int, Renderer> Entry)> clones)
    {
        return gems.Any(gem => gem?.Item3 != null && (gem.Item3.transform == child || gem.Item3.transform.IsChildOf(child))
            && clones?.Any(clone => ReferenceEquals(clone.Entry.Item3, gem.Item3)) != true);
    }

    [HarmonyPatch]
    private static class DiskGems
    {
        private static bool Prepare() => TargetMethod() != null && PrepareGems();

        private static MethodInfo TargetMethod() => LegacyMethod("GetGemCostContainer", GemContainerParameters);

        private static bool Prefix(Card __0, bool __1, GameObject __2, bool __3, GemType? __4, float __5,
            ref List<Tuple<GemType, int, Renderer>> __result)
        {
            RenderStatsLayer layer = __0 == null ? null : __0.StatsLayer;
            if (layer == null)
            {
                __result = new();
                return false;
            }
            if (layer is not DiskRenderStatsLayer disk)
            {
                return true;
            }
            __result = BuildGemCosts(__0, disk, __1, __2, __3, __4, __5);
            return false;
        }
    }

    private static List<Tuple<GemType, int, Renderer>> GetOwnedGemCostContainers(
        Card card, bool force, GameObject container, bool verify, GemType? gemType, float stretchFactor)
    {
        if (card.StatsLayer is not DiskRenderStatsLayer layer || container == null)
        {
            return new();
        }
        BuildGemCosts(card, layer, force, container, verify, gemType, stretchFactor);
        return ownedGemClones.TryGetValue(layer, out var clones)
            ? clones.Where(gem => gem.Clone != null && gem.Clone.transform.parent == container.transform
                && (!gemType.HasValue || gem.Entry.Item1 == gemType.Value)).Select(gem => gem.Entry).ToList()
            : new();
    }

    private static List<Tuple<GemType, int, Renderer>> BuildGemCosts(
        Card card, DiskRenderStatsLayer layer, bool force, GameObject container, bool verify, GemType? gemType, float stretchFactor)
    {
        List<Tuple<GemType, int, Renderer>> retval = getGemCostContainers(layer);
        if (card.Info == null)
        {
            return retval;
        }

        retval.RemoveAll(item => item?.Item3 == null);
        if (force)
        {
            RemoveGemCosts(layer, gemType);
        }
        else if ((verify && validateGemCosts(retval, card)) || retval.Any(item => !gemType.HasValue || item.Item1 == gemType.Value))
        {
            return retval;
        }

        GameObject gemContainer = container != null ? container : GetDiskCostPiece(card, UpperGemContainer);
        if (gemContainer == null)
        {
            return retval;
        }
        cardLookup.GetValue(layer, _ => card);

        // Keep the stock color order, per-color indices and panel spacing.
        List<GemType> gemsCost = card is PlayableCard playableCard ? getPlayableGemsCost(playableCard) ?? card.Info.GemsCost : card.Info.GemsCost;
        gemsCost = gemsCost.Where(gem => !gemType.HasValue || gemType.Value == gem).OrderBy(gem => -(int)gem).ToList();
        Dictionary<GemType, int> counts = new();
        var clones = ownedGemClones.GetOrCreateValue(layer);
        int index = 0;
        float anchor = gemsCost.Count <= 3 ? 0.3f : 0.1f * stretchFactor + 0.2f;
        float gap = gemsCost.Count <= 3 ? 0.3f : (2f * anchor) / (gemsCost.Count - 1);
        foreach (GemType gem in gemsCost)
        {
            (string key, float height) = gem switch
            {
                GemType.Blue => (UpperGemContainer + "/Gem_Blue", 0.36f),
                GemType.Green => (DiskPath + "Bottom/Gems/Gem_Green", 0.39f),
                GemType.Orange => (DiskPath + "Bottom/Gems/Gem_Orange", 0.41f),
                _ => (null, 0f)
            };
            GameObject template = key == null ? null : GetDiskCostPiece(card, key);
            if (template == null || template.GetComponent<Renderer>() == null)
            {
                continue;
            }

            GameObject costGem = UnityEngine.Object.Instantiate(template, gemContainer.transform);
            costGem.name = $"Gem_Cost_{index + 1}";
            costGem.transform.localScale = new(650f, 200f / stretchFactor, 450f);
            costGem.transform.localEulerAngles = new(270f, 90f, 0f);
            costGem.transform.localPosition = new(-anchor + gap * index++, height, 0f);
            counts.TryGetValue(gem, out int count);
            counts[gem] = count + 1;
            Tuple<GemType, int, Renderer> entry = new(gem, count + 1, costGem.GetComponent<Renderer>());
            clones.Add((costGem, entry));
            retval.Add(entry);
        }
        return retval;
    }

    private static void RemoveGemCosts(RenderStatsLayer layer, GemType? gemType = null)
    {
        if (!ownedGemClones.TryGetValue(layer, out var clones))
        {
            return;
        }

        List<Tuple<GemType, int, Renderer>> gems = getGemCostContainers(layer);
        List<GameObject> toDestroy = null;
        for (int i = clones.Count - 1; i >= 0; i--)
        {
            var (clone, entry) = clones[i];
            if (clone != null && gemType.HasValue && gemType.Value != entry.Item1)
            {
                continue;
            }
            gems.RemoveAll(gem => ReferenceEquals(gem?.Item3, entry.Item3));
            clones.RemoveAt(i);
            if (clone != null)
            {
                (toDestroy ??= new()).Add(clone);
            }
        }
        if (toDestroy == null)
        {
            return;
        }
        foreach (GameObject clone in toDestroy)
        {
            foreach (Renderer renderer in clone.GetComponentsInChildren<Renderer>(true))
            {
                renderer.enabled = false;
            }
            UnityEngine.Object.Destroy(clone);
        }
    }

    [HarmonyPatch]
    private static class DiskGemUpdates
    {
        private static bool Prepare() => TargetMethod() != null && PrepareGems();

        private static MethodInfo TargetMethod() => LegacyMethod("UpdateGemsCost", typeof(DiskRenderStatsLayer));

        private static void Prefix(DiskRenderStatsLayer __0) => getGemCostContainers(__0).RemoveAll(item => item?.Item3 == null);

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
        {
            MethodInfo getCard = FindMethod(__originalMethod.DeclaringType, "GetCard", typeof(RenderStatsLayer));
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.Calls(getCard))
                {
                    instruction.operand = AccessTools.Method(typeof(DiskGemUpdates), nameof(GetCardIfAvailable));
                }
                yield return instruction;
            }
        }

        private static Card GetCardIfAvailable(RenderStatsLayer layer)
        {
            if (cardLookup.TryGetValue(layer, out Card card))
            {
                return card;
            }
            card = layer.GetComponentInParent<Card>();
            return card != null ? cardLookup.GetValue(layer, _ => card) : null;
        }
    }
}
