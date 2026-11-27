using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for selecting temple-specific prefabs when selectable cards are created.
/// </summary>
[HarmonyPatch(typeof(SelectableCardArray))]
internal static class SelectableCardArrayPatches
{
    [HarmonyTranspiler, HarmonyPatch(nameof(SelectableCardArray.CreateAndPlaceCard))]
    private static IEnumerable<CodeInstruction> CreateAndPlaceCard(IEnumerable<CodeInstruction> instructions, System.Reflection.MethodBase __originalMethod)
    {
        var prefab = AccessTools.Field(typeof(SelectableCardArray), nameof(SelectableCardArray.selectableCardPrefab));
        return CardModelSelection.SelectAtInstantiation(instructions, item => item.LoadsField(prefab), false, 1, __originalMethod);
    }
}
