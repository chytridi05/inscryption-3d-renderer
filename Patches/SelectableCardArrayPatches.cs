using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for selecting temple-specific prefabs when selectable cards are created.
/// </summary>
[HarmonyPatch(typeof(SelectableCardArray))]
internal static class SelectableCardArrayPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(SelectableCardArray.CreateAndPlaceCard))]
    private static void CreateAndPlaceCard(SelectableCardArray __instance, CardInfo info)
    {
        switch (info.temple)
        {
            case CardTemple.Nature:
                __instance.selectableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/SelectableCard");
                return;
            case CardTemple.Undead:
                __instance.selectableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Grimora");
                return;
            case CardTemple.Tech:
                __instance.selectableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Part3");
                return;
            case CardTemple.Wizard:
                __instance.selectableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/SelectableCard");
                return;
        }
    }
}
