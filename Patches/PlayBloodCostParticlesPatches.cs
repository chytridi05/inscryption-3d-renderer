using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

[HarmonyPatch]
internal static class PlayBloodCostParticlesPatches
{
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(PlayerHand), nameof(PlayerHand.OnCardSelected));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
    }
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo original = AccessTools.Method(typeof(PaperCardAnimationController), nameof(PaperCardAnimationController.PlayBloodCostParticles));
        MethodInfo replacement = AccessTools.Method(typeof(CardAnimationExtension), nameof(CardAnimationExtension.PlayBloodCostParticles));
        for (int i = 1; i < codes.Count; i++)
        {
            if (codes[i - 1].Is(OpCodes.Isinst, typeof(PaperCardAnimationController)) && codes[i].Calls(original))
            {
                codes[i - 1].opcode = OpCodes.Nop;
                codes[i - 1].operand = null;
                codes[i].opcode = OpCodes.Call;
                codes[i].operand = replacement;
            }
        }
        return codes;
    }
}
