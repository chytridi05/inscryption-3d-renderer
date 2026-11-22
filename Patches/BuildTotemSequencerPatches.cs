using HarmonyLib;
using System.Reflection;

namespace DiskCardGame.Patches;

[HarmonyPatch]
internal static class BuildTotemSequencerPatches
{
    [HarmonyTargetMethod]
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(AccessTools.Inner(typeof(BuildTotemSequencer), "<>c"), "<GenerateTotemChoices>b__26_0");
    }
    [HarmonyPrefix]
    private static bool SkipUnregisteredAbility(Ability x, ref bool __result)
    {
        if (AbilitiesUtil.GetInfo(x) != null)
        {
            return true;
        }
        __result = true;
        return false;
    }
}
