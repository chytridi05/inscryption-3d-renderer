using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch]
internal static class ConduitPatches
{
    [HarmonyPostfix, HarmonyPatch(typeof(Card), nameof(Card.RenderCard))]
    private static void RefreshConduit(Card __instance)
    {
        var manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null || !manager.TryGetMainRenderBinding(out var main, out _) ||
            main is DiskCardAnimationController || __instance.RenderInfo.baseInfo == null)
            return;

        var info = __instance.RenderInfo;
        bool visible = info.baseInfo.HasConduitAbility() || info.temporaryMods.Exists(mod => mod.HasConduitAbility());
        var disk = visible ? manager.AddAnim<DiskCardAnimationController>(true) : manager.GetAnim<DiskCardAnimationController>(true);
        if (disk == null || disk.cardRenderer == null)
            return;

        var layer = disk.GetComponentInChildren<DiskRenderStatsLayer>(true);
        if (layer != null && layer.conduitParent != null)
        {
            if (layer.conduitParent.TryGetComponent(out DiskCardConduitIcon icon))
                icon.card = __instance as PlayableCard;
            // Hiding the disk shell also suppresses its Bottom/ConduitAttachment meshes.
            if (visible)
            {
                foreach (var renderer in layer.conduitParent.GetComponentsInChildren<UnityEngine.Renderer>(true))
                    renderer.forceRenderingOff = false;
            }
            layer.conduitParent.SetActive(visible);
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(TurnManager), nameof(TurnManager.SetupPhase))]
    private static void EnsureCircuitManager()
    {
        if (BoardManager.Instance is BoardManager3D board && ConduitCircuitManager.Instance == null)
            board.gameObject.AddComponent<ConduitCircuitManager>();
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.GetPassiveAttackBuffs))]
    private static void ApplyCircuitBuffs(PlayableCard __instance, bool __runOriginal, ref int __result)
    {
        // Community Patch supplies these buffs itself when it replaces the vanilla calculation.
        if (!__runOriginal || !__instance.OnBoard || SaveManager.SaveFile.IsPart2 || SaveManager.SaveFile.IsPart3 ||
            ConduitCircuitManager.Instance == null)
            return;

        var conduits = ConduitCircuitManager.Instance.GetConduitsForSlot(__instance.Slot);
        __result += conduits.Count(card => card.HasAbility(Ability.ConduitBuffAttack));
        if (conduits.Count > 0 && __instance.HasAbility(Ability.CellBuffSelf))
            __result += 2;
    }
}
