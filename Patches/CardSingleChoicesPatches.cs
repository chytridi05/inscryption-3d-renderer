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
        CodeInstruction code = CodeInstruction.CallClosure<Func<CardAnimationController, GravestoneCardAnimationController>>(instance =>
        {
            if (SaveManager.saveFile.IsGrimora)
            {
                return instance as GravestoneCardAnimationController;
            }
            return null;
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Is(OpCodes.Isinst, typeof(GravestoneCardAnimationController)))
            {
                codes[i].opcode = code.opcode;
                codes[i].operand = code.operand;
            }
        }
        return codes;
    }
}
