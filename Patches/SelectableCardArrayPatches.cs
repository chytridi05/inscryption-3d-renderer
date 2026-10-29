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
    private static GameObject GetSelectableCardPrefab(this CardTemple temple)
    {
        if (temple == CardTemple.Undead)
        {
            return Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Grimora");
        }
        else if (temple == CardTemple.Tech)
        {
            return Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Part3");
        }
        return Resources.Load<GameObject>("Prefabs/Cards/SelectableCard");
    }
}
