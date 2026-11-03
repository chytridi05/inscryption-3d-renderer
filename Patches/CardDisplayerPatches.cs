using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for handling emissive portrait lookup failures.
/// </summary>
[HarmonyPatch(typeof(CardDisplayer3D))]
internal static class CardDisplayerPatches
{
    [HarmonyFinalizer, HarmonyPatch(nameof(CardDisplayer3D.GetEmissivePortrait))]
    private static Exception GetEmissivePortrait(Exception __exception, ref Sprite __result)
    {
        if (__exception != null)
        {
            __result = null;
        }
        return null;
    }
}
