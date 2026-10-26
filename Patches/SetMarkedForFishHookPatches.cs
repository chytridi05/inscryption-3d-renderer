using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

[HarmonyPatch]
internal static class SetMarkedForFishHookPatches
{
    private static MethodBase TargetMethod() => AccessTools.Method(typeof(FishHookGrab), nameof(FishHookGrab.SetHookTargetSlot));
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo original = AccessTools.Method(typeof(PaperCardAnimationController), nameof(PaperCardAnimationController.SetMarkedForFishHook));
        MethodInfo replacement = AccessTools.Method(typeof(CardAnimationExtension), nameof(CardAnimationExtension.SetMarkedForFishHook));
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
