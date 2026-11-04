using HarmonyLib;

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
        __instance.selectableCardPrefab = CardExtensions.GetPrefab<SelectableCard>(info.temple, info.HasTrait(Trait.Giant)).gameObject;
    }
}
