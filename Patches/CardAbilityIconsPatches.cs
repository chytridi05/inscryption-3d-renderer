using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardAbilityIcons))]
internal static class CardAbilityIconsPatches
{
    [HarmonyTranspiler, HarmonyPatch(nameof(CardAbilityIcons.UpdateAbilityIcons))]
    private static IEnumerable<CodeInstruction> UpdateAbilityIcons(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        FieldInfo field1 = AccessTools.Field(typeof(CardModificationInfo), nameof(CardModificationInfo.fromCardMerge));
        FieldInfo field2 = AccessTools.Field(typeof(CardModificationInfo), nameof(CardModificationInfo.fromTotem));
        FieldInfo field3 = AccessTools.Field(typeof(CardModificationInfo), nameof(CardModificationInfo.fromLatch));
        FieldInfo field4 = AccessTools.Field(typeof(CardAbilityIcons), nameof(CardAbilityIcons.defaultIconGroups));
        MethodInfo method = AccessTools.PropertyGetter(typeof(List<GameObject>), nameof(List<>.Count));
        CodeInstruction code1 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, CardInfo, bool>>((flag, instance, info) =>
        {
            if (info.temple != CardTemple.Nature && info.temple != CardTemple.Wizard && (flag &= Config.UsingPaperMergeAbilities))
            {
                CardAnimationControllerManager manager = instance.GetComponentInParent<CardAnimationControllerManager>();
                if (manager != null)
                {
                    CardAbilityIcons abilityIcons = manager.AddAnim<PaperCardAnimationController>(true, x =>
                    {
                        PaperRenderStatsLayer layer = x.GetComponentsInChildren<PaperRenderStatsLayer>(true).FirstOrDefault(x => x is not CanvasRenderStatsLayer);
                        foreach (PaperRenderStatsLayer item in x.GetComponentsInChildren<PaperRenderStatsLayer>(true))
                        {
                            if (item != layer)
                            {
                                item.enabled = false;
                            }
                        }
                        if (layer != null)
                        {
                            layer.enabled = true;
                        }
                    }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                    if (instance.mergeIcons == null || instance.mergeIcons.Count == 0)
                    {
                        instance.mergeIcons = abilityIcons.mergeIcons;
                    }
                    if (instance.emissiveIconMat == null)
                    {
                        instance.emissiveIconMat = abilityIcons.emissiveIconMat;
                    }
                }
            }
            return flag;
        });
        CodeInstruction code2 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, CardInfo, bool>>((flag, instance, info) =>
        {
            if (info.temple != CardTemple.Nature && info.temple != CardTemple.Wizard && (flag &= Config.UsingPaperTotemAbilities))
            {
                CardAnimationControllerManager manager = instance.GetComponentInParent<CardAnimationControllerManager>();
                if (manager != null)
                {
                    CardAbilityIcons abilityIcons = manager.AddAnim<PaperCardAnimationController>(true, x =>
                    {
                        PaperRenderStatsLayer layer = x.GetComponentsInChildren<PaperRenderStatsLayer>(true).FirstOrDefault(x => x is not CanvasRenderStatsLayer);
                        foreach (PaperRenderStatsLayer item in x.GetComponentsInChildren<PaperRenderStatsLayer>(true))
                        {
                            if (item != layer)
                            {
                                item.enabled = false;
                            }
                        }
                        if (layer != null)
                        {
                            layer.enabled = true;
                        }
                    }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                    if (instance.totemIcons == null || instance.totemIcons.Count == 0)
                    {
                        instance.totemIcons = abilityIcons.totemIcons;
                    }
                    if (instance.emissiveTotemIcons == null || instance.emissiveTotemIcons.Count == 0)
                    {
                        instance.emissiveTotemIcons = abilityIcons.emissiveTotemIcons;
                    }
                    if (instance.emissiveIconMat == null)
                    {
                        instance.emissiveIconMat = abilityIcons.emissiveIconMat;
                    }
                    if (instance.totemIconMat == null)
                    {
                        instance.totemIconMat = abilityIcons.totemIconMat;
                    }
                }
            }
            return flag;
        });
        CodeInstruction code3 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, CardInfo, bool>>((flag, instance, info) =>
        {
            if (info.temple != CardTemple.Tech && (flag &= Config.UsingDiskLatchAbility))
            {
                CardAnimationControllerManager manager = instance.GetComponentInParent<CardAnimationControllerManager>();
                if (manager != null)
                {
                    CardAbilityIcons abilityIcons = manager.AddAnim<DiskCardAnimationController>(true, x =>
                    {
                        x.cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(true).enabled = true;
                    }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                    if (instance.latchIcon == null)
                    {
                        instance.latchIcon = abilityIcons.latchIcon;
                    }
                }
            }
            return flag;
        });
        CodeInstruction code4 = CodeInstruction.CallClosure<Func<int, CardAbilityIcons, CardInfo, int>>((count, instance, info) =>
        {
            CardRenderCamera camera = instance.GetComponentInParent<CardRenderCamera>();
            if (camera != null && camera != CardRenderCameras[(int)info.temple])
            {
                return 0;
            }
            return count;
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].LoadsField(field1))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(code1)
                });
                i += 3;
            }
            else if (codes[i].LoadsField(field2))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(code2)
                });
                i += 3;
            }
            else if (codes[i].LoadsField(field3))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(code3)
                });
                i += 3;
            }
            else if (codes[i].LoadsField(field4) && i + 1 < codes.Count && codes[i + 1].Calls(method))
            {
                codes.InsertRange(i + 2, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(code4)
                });
                i += 4;
            }
        }
        return codes;
    }
}