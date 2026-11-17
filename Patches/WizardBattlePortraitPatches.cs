using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattle3DPortrait))]
internal static class WizardBattlePortraitPatches
{
    [HarmonyTranspiler, HarmonyPatch("PlayAttackAnimation")]
    private static IEnumerable<CodeInstruction> PlayAttackAnimation1(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        MethodInfo method1 = AccessTools.PropertyGetter(typeof(WizardPortraitSlotManager), "transform");
        MethodInfo method2 = AccessTools.PropertyGetter(typeof(Vector3), "up");
        foreach (CodeInstruction item in instructions)
        {
            yield return item;
            if (item.IsLdarg(2))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return CodeInstruction.LoadField(typeof(WizardBattle3DPortrait), "projectileTargetSlot");
                yield return CodeInstruction.CallClosure<Func<bool, WizardBattlePortraitSlot, bool>>((attackPlayer, slot) =>
                {
                    return attackPlayer || slot == null || slot.WizardPortrait == null;
                });
            }
            else if (item.Calls(method1))
            {
                Label label1 = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Dup);
                yield return new CodeInstruction(OpCodes.Brtrue, label1);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Ldarg_3);
                yield return CodeInstruction.Call(typeof(CardSlot), "transform");
                yield return new CodeInstruction(OpCodes.Nop)
                {
                    labels = { label1 }
                };
            }
            else if (item.Calls(method2))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Ldarg_3);
                yield return CodeInstruction.CallClosure<Func<Vector3, WizardBattle3DPortrait, CardSlot, Vector3>>((vector, instance, target) =>
                {
                    if (instance.projectileTargetSlot == null)
                    {
                        Transform renderer = target.transform.Find("Quad").GetComponent<Renderer>().transform;
                        return vector * renderer.TransformVector(Vector3.right).magnitude / 6.967659f;
                    }
                    return vector * instance.projectileTargetSlot.transform.TransformVector(Vector3.up).magnitude;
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
    [HarmonyTranspiler, HarmonyPatch("PlayAttackAnimation"), HarmonyPriority(Priority.Low)]
    private static IEnumerable<CodeInstruction> UseNullPropagation(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        foreach (CodeInstruction item in instructions)
        {
            if ((item.opcode == OpCodes.Call || item.opcode == OpCodes.Callvirt) && item.operand is MethodInfo info1 && (info1.DeclaringType == typeof(WizardPortraitSlotManager) || info1.DeclaringType == typeof(Animator)) && !info1.IsStatic)
            {
                Label label1 = generator.DefineLabel();
                Label label2 = generator.DefineLabel();
                LocalBuilder[] locals = info1.GetParameters().Select(p => generator.DeclareLocal(p.ParameterType)).ToArray();
                for (int j = locals.Length - 1; j >= 0; j--)
                {
                    yield return new CodeInstruction(OpCodes.Stloc, locals[j]);
                }
                yield return new CodeInstruction(OpCodes.Dup);
                yield return new CodeInstruction(OpCodes.Brtrue, label1);
                yield return new CodeInstruction(OpCodes.Pop);
                if (info1.ReturnType != typeof(void))
                {
                    if (info1.ReturnType.IsValueType)
                    {
                        LocalBuilder result = generator.DeclareLocal(info1.ReturnType);
                        yield return new CodeInstruction(OpCodes.Ldloca, result);
                        yield return new CodeInstruction(OpCodes.Initobj, info1.ReturnType);
                        yield return new CodeInstruction(OpCodes.Ldloc, result);
                    }
                    else
                    {
                        yield return new CodeInstruction(OpCodes.Ldnull);
                    }
                }
                yield return new CodeInstruction(OpCodes.Br, label2);
                yield return new CodeInstruction(OpCodes.Nop)
                {
                    labels = { label1 }
                };
                for (int j = 0; j < locals.Length; j++)
                {
                    yield return new CodeInstruction(OpCodes.Ldloc, locals[j]);
                }
                yield return item;
                yield return new CodeInstruction(OpCodes.Nop)
                {
                    labels = { label2 }
                };
                continue;
            }
            yield return item;
        }
    }
}
