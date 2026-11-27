using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for selecting temple-specific prefabs when playable cards are spawned.
/// </summary>
[HarmonyPatch(typeof(CardSpawner))]
internal static class CardSpawnerPatches
{
    [HarmonyTranspiler, HarmonyPatch(nameof(CardSpawner.SpawnPlayableCard))]
    private static IEnumerable<CodeInstruction> SpawnPlayableCard(IEnumerable<CodeInstruction> instructions, System.Reflection.MethodBase __originalMethod)
    {
        var playable = AccessTools.PropertyGetter(typeof(CardSpawner), nameof(CardSpawner.PlayableCardPrefab));
        var giant = AccessTools.PropertyGetter(typeof(CardSpawner), nameof(CardSpawner.GiantPlayableCardPrefab));
        return CardModelSelection.SelectAtInstantiation(instructions, item => item.Calls(playable) || item.Calls(giant), true, 2, __originalMethod);
    }
}