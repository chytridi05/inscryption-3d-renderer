using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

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
        MethodInfo method = AccessTools.PropertyGetter(typeof(List<>), nameof(List<>.Count));
        CodeInstruction code1 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, bool>>((flag, instance) =>
        {
            Card card = instance.GetComponentInParent<Card>();
            if (card != null && card.abilityIcons == instance && card.Anim() is not PaperCardAnimationController)
            {
                flag &= Config.UsingPaperMergeAbilities;
                if (flag)
                {
                    CardAbilityIcons abilityIcons = null;
                    if (instance.mergeIcons == null || instance.mergeIcons.Count == 0)
                    {
                        abilityIcons ??= card.Validate<PaperCardAnimationController>(x =>
                        {
                            x.cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer).enabled = true;
                        }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                        instance.mergeIcons = abilityIcons.mergeIcons;
                    }
                    if (instance.emissiveIconMat == null)
                    {
                        abilityIcons ??= card.Validate<PaperCardAnimationController>(x =>
                        {
                            x.cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer).enabled = true;
                        }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                        instance.emissiveIconMat = abilityIcons.emissiveIconMat;
                    }
                }
            }
            return flag;
        });
        CodeInstruction code2 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, bool>>((flag, instance) =>
        {
            Card card = instance.GetComponentInParent<Card>();
            if (card != null && card.abilityIcons == instance && card.Anim() is not PaperCardAnimationController)
            {
                flag &= Config.UsingPaperTotemAbilities;
                if (flag)
                {
                    CardAbilityIcons abilityIcons = null;
                    if (instance.totemIcons == null || instance.totemIcons.Count == 0)
                    {
                        abilityIcons ??= card.Validate<PaperCardAnimationController>(x =>
                        {
                            x.cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer).enabled = true;
                        }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                        instance.totemIcons = abilityIcons.totemIcons;
                    }
                    if (instance.emissiveTotemIcons == null || instance.emissiveTotemIcons.Count == 0)
                    {
                        abilityIcons ??= card.Validate<PaperCardAnimationController>(x =>
                        {
                            x.cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer).enabled = true;
                        }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                        instance.emissiveTotemIcons = abilityIcons.emissiveTotemIcons;
                    }
                    if (instance.emissiveIconMat == null)
                    {
                        abilityIcons ??= card.Validate<PaperCardAnimationController>(x =>
                        {
                            x.cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer).enabled = true;
                        }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                        instance.emissiveIconMat = abilityIcons.emissiveIconMat;
                    }
                    if (instance.totemIconMat == null)
                    {
                        abilityIcons ??= card.Validate<PaperCardAnimationController>(x =>
                        {
                            x.cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer).enabled = true;
                        }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                        instance.totemIconMat = abilityIcons.totemIconMat;
                    }
                }
            }
            return flag;
        });
        CodeInstruction code3 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, bool>>((flag, instance) =>
        {
            Card card = instance.GetComponentInParent<Card>();
            if (card != null && card.abilityIcons == instance && card.Anim() is not PaperCardAnimationController)
            {
                flag &= Config.UsingDiskLatchAbility;
                if (flag)
                {
                    CardAbilityIcons abilityIcons = null;
                    if (instance.latchIcon == null)
                    {
                        abilityIcons ??= card.Validate<DiskCardAnimationController>(x =>
                        {
                            x.cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true).enabled = true;
                        }).cardRenderer.GetComponentInChildren<CardAbilityIcons>();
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
                return 0; // not to display default icon groups in auxiliary cameras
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
                    new CodeInstruction(code1)
                });
                i += 2;
            }
            else if (codes[i].LoadsField(field2))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(code2)
                });
                i += 2;
            }
            else if (codes[i].LoadsField(field3))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(code3)
                });
                i += 2;
            }
            else if (codes[i].LoadsField(field4) && i + 1 < codes.Count && codes[i + 1].Calls(method))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(code4)
                });
                i += 3;
            }
        }
        return codes;
    }
}
