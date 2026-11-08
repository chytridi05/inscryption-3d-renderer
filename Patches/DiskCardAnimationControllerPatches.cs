using HarmonyLib;
using System.Reflection;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(DiskCardAnimationController))]
internal static class DiskCardAnimationControllerPatches
{
    [HarmonyTranspiler, HarmonyPatch(nameof(DiskCardAnimationController.PlayHitAnimation))]
    private static IEnumerable<CodeInstruction> PlayHitAnimation(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method = AccessTools.Method(typeof(TableVisualEffectsManager), nameof(TableVisualEffectsManager.ThumpTable));
        CodeInstruction code = CodeInstruction.CallClosure<Action<TableVisualEffectsManager, float>>((instance, intensity) =>
        {
            if (instance != null)
            {
                instance.ThumpTable(intensity);
            }
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method))
            {
                codes[i].opcode = code.opcode;
                codes[i].operand = code.operand;
            }
        }
        return codes;
    }
}
