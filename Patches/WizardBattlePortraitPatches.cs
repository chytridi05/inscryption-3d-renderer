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
                Label label = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Dup);
                yield return new CodeInstruction(OpCodes.Brtrue, label);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Ldarg_3);
                yield return CodeInstruction.Call(typeof(CardSlot), "transform");
                yield return new CodeInstruction(OpCodes.Nop)
                {
                    labels = { label }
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
        List<CodeInstruction> list = instructions.ToList();
        for (int i = 0; i < list.Count; i++)
        {
            if ((list[i].opcode != OpCodes.Call && list[i].opcode != OpCodes.Callvirt) || !(list[i].operand is MethodInfo info) || info.IsStatic || info.DeclaringType == null || (!typeof(WizardPortraitSlotManager).IsAssignableFrom(info.DeclaringType) && !typeof(Animator).IsAssignableFrom(info.DeclaringType)))
            {
                yield return list[i];
                continue;
            }
            if (i > 0 && (list[i - 1].opcode == OpCodes.Constrained || list[i - 1].opcode == OpCodes.Tailcall || list[i - 1].opcode == OpCodes.Readonly || list[i - 1].opcode == OpCodes.Volatile || list[i - 1].opcode == OpCodes.Unaligned))
            {
                yield return list[i];
                continue;
            }
            if (list[i].blocks.Count > 0)
            {
                yield return list[i];
                continue;
            }
            ParameterInfo[] parameters = info.GetParameters();
            Type returnType = info.ReturnType;
            if (info.ContainsGenericParameters || parameters.Any(p => p.ParameterType.IsByRef || p.ParameterType.IsPointer || p.ParameterType.ContainsGenericParameters) || returnType.IsByRef || returnType.IsPointer || returnType.ContainsGenericParameters)
            {
                yield return list[i];
                continue;
            }
            Label invoke = generator.DefineLabel();
            Label end = generator.DefineLabel();
            LocalBuilder[] locals = parameters.Select(p => generator.DeclareLocal(p.ParameterType)).ToArray();
            yield return new CodeInstruction(OpCodes.Nop)
            {
                labels = list[i].labels
            };
            for (int j = locals.Length - 1; j >= 0; j--)
            {
                yield return new CodeInstruction(OpCodes.Stloc, locals[j]);
            }
            yield return new CodeInstruction(OpCodes.Dup);
            yield return new CodeInstruction(OpCodes.Brtrue, invoke);
            yield return new CodeInstruction(OpCodes.Pop);
            if (returnType != typeof(void))
            {
                if (returnType.IsValueType)
                {
                    LocalBuilder result = generator.DeclareLocal(returnType);
                    yield return new CodeInstruction(OpCodes.Ldloca, result);
                    yield return new CodeInstruction(OpCodes.Initobj, returnType);
                    yield return new CodeInstruction(OpCodes.Ldloc, result);
                }
                else
                {
                    yield return new CodeInstruction(OpCodes.Ldnull);
                }
            }
            yield return new CodeInstruction(OpCodes.Br, end);
            yield return new CodeInstruction(OpCodes.Nop)
            {
                labels = { invoke }
            };
            for (int j = 0; j < locals.Length; j++)
            {
                yield return new CodeInstruction(OpCodes.Ldloc, locals[j]);
            }
            yield return new CodeInstruction(list[i])
            {
                labels = new()
            };
            yield return new CodeInstruction(OpCodes.Nop)
            {
                labels = { end }
            };
        }
    }
}
