using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattle3DPortrait))]
internal static class WizardBattlePortraitPatches
{
    [HarmonyTranspiler, HarmonyPatch("PlayAttackAnimation")]
    private static IEnumerable<CodeInstruction> PlayAttackAnimation(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method = AccessTools.PropertyGetter(typeof(Vector3), "up");
        foreach (CodeInstruction item in instructions)
        {
            yield return item;
            if (item.IsLdarg(2))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(WizardBattle3DPortrait), "projectileTargetSlot"));

                yield return CodeInstruction.CallClosure<Func<bool, WizardBattlePortraitSlot, bool>>((attackPlayer, slot) =>
                {
                    return attackPlayer || slot.WizardPortrait == null;
                });
            }
            else if (item.Calls(method))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return CodeInstruction.CallClosure<Func<Vector3, WizardBattle3DPortrait, Vector3>>((vector, instance) =>
                {
                    return vector *= instance.projectileTargetSlot.transform.TransformVector(Vector3.up).magnitude;
                });
            }
        }
    }
    [HarmonyTranspiler, HarmonyPatch("OnFireProjectileKeyframe")]
    private static IEnumerable<CodeInstruction> OnFireProjectileKeyframe(IEnumerable<CodeInstruction> instructions)
    {
        FieldInfo field = AccessTools.Field(typeof(GameColors), "limeGreen");
        foreach (CodeInstruction item in instructions)
        {
            yield return item;
            if (item.LoadsField(field))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(WizardBattle3DPortrait), "gemType"));
                yield return CodeInstruction.CallClosure<Func<Color, GemType, Color>>((color, gemType) =>
                {
                    return gemType == GemType.Green ? color : GameColors.Instance.lightGray;
                });
            }
        }
    }
}
