using HarmonyLib;
using System.Reflection;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(DiskCardAnimationController))]
internal static class DiskCardAnimationControllerPatches
{
    [HarmonyTranspiler, HarmonyPatch(nameof(DiskCardAnimationController.PlayHitAnimation))]
    private static IEnumerable<CodeInstruction> PlayHitAnimation(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo method = AccessTools.Method(typeof(TableVisualEffectsManager), nameof(TableVisualEffectsManager.ThumpTable));
        CodeInstruction code1 = CodeInstruction.CallClosure<Action<TableVisualEffectsManager, float>>((instance, intensity) =>
        {
            if (instance != null)
            {
                instance.ThumpTable(intensity);
            }
        });
        foreach (CodeInstruction code in instructions)
        {
            if (code.Calls(method))
            {
                code.opcode = code1.opcode;
                code.operand = code1.operand;
            }
            yield return code;
        }
    }
}
