using HarmonyLib;
using System.Reflection;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(GravestoneCardAnimationController))]
internal static class GravestoneCardAnimationControllerPatches
{
    [HarmonyTranspiler, HarmonyPatch(nameof(GravestoneCardAnimationController.PlayDeathAnimation))]
    private static IEnumerable<CodeInstruction> PlayDeathAnimation(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo method1 = AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayableCard));
        MethodInfo method2 = AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.Card));
        MethodInfo method3 = AccessTools.PropertyGetter(typeof(UnityEngine.Random), nameof(UnityEngine.Random.value));
        CodeInstruction code1 = CodeInstruction.CallClosure<Func<float>>(() =>
        {
            return 1f;
        });
        foreach (CodeInstruction code in instructions)
        {
            if (code.Calls(method1))
            {
                code.operand = method2;
            }
            else if (code.Calls(method3))
            {
                code.opcode = code1.opcode;
                code.operand = code1.operand;
            }
            yield return code;
        }
    }
}
