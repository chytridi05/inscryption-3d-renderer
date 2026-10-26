using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardSingleChoicesSequencer))]
internal static class CardSingleChoicesPatches
{
    private static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(CardSingleChoicesSequencer), nameof(CardSingleChoicesSequencer.CardSelectionSequence)));
    private static GravestoneCardAnimationController DisableGlitch(object _) => null;
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var code in instructions)
        {
            if (code.opcode == OpCodes.Isinst && Equals(code.operand, typeof(GravestoneCardAnimationController)))
            {
                code.opcode = OpCodes.Call;
                code.operand = AccessTools.Method(typeof(CardSingleChoicesPatches),nameof(DisableGlitch));
            }
            yield return code;
        }
    }
}
