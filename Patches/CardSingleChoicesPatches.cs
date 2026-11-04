using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for gravestone card effects in card choice sequences.
/// </summary>
[HarmonyPatch(typeof(CardSingleChoicesSequencer))]
internal static class CardSingleChoicesPatches
{
    private static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(CardSingleChoicesSequencer), nameof(CardSingleChoicesSequencer.CardSelectionSequence)));
    /// <summary>
    /// Return null in place of a gravestone animation controller cast to bypass the glitch branch.
    /// </summary>
    /// <param name="_">The ignored object.</param>
    /// <returns>Always null.</returns>
    private static GravestoneCardAnimationController DisableGlitch(object _) => null;
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var code in instructions)
        {
            if (code.Is(OpCodes.Isinst, typeof(GravestoneCardAnimationController)))
            {
                code.opcode = OpCodes.Call;
                code.operand = AccessTools.Method(typeof(CardSingleChoicesPatches),nameof(DisableGlitch));
            }
            yield return code;
        }
    }
}
