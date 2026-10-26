using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(GravestoneCardAnimationController))]
internal static class GravestoneCardAnimationPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(GravestoneCardAnimationController.PlayDeathAnimation))]
    private static bool Prefix(GravestoneCardAnimationController __instance)
    {
        if (__instance.PlayableCard != null)
        {
            return true;
        }
        __instance.PlayGlitchOutAnimation();
        return false;
    }
}
