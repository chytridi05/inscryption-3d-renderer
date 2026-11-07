using HarmonyLib;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for gravestone card effects in card choice sequences.
/// </summary>
[HarmonyPatch(typeof(CardSingleChoicesSequencer))]
internal static class CardSingleChoicesPatches
{
    [HarmonyTranspiler, HarmonyPatch(nameof(CardSingleChoicesSequencer.CardSelectionSequence), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Is(OpCodes.Isinst, typeof(GravestoneCardAnimationController)))
            {
                codes[i] = CodeInstruction.CallClosure<Func<CardAnimationController, GravestoneCardAnimationController>>(instance =>
                {
                    return null;
                });
            }
        }
        return codes;
    }
}
