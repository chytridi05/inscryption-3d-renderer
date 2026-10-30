using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardAnimationController3D))]
internal static class CardAnimationControllerPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController3D.Awake))]
    private static bool Awake(CardAnimationController3D __instance)
    {
        return __instance.cardRenderer != null;
    }
}
