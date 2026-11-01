using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(SelectableCardArray))]
internal static class SelectableCardArrayPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(SelectableCardArray.CreateAndPlaceCard))]
    private static void CreateAndPlaceCard(SelectableCardArray __instance, CardInfo info)
    {
        __instance.selectableCardPrefab = info.temple.GetSelectableCardPrefab();
    }
}
