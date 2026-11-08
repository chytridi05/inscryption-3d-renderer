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
        CodeInstruction code1 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, bool>>((flag, instance) =>
        {
            flag &= Config.UsingPaperMergeAbilities || instance.GetComponentInParent<PaperCardAnimationController>() != null;
            if (!flag)
            {
                return flag;
            }
            Card card = instance.GetComponentInParent<Card>();
            if (card == null || card.abilityIcons != instance)
            {
                return flag;
            }
            CardAbilityIcons abilityIcons = null;
            if (instance.mergeIcons == null || instance.mergeIcons.Count == 0)
            {
                abilityIcons ??= card.Validate<PaperCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                instance.mergeIcons = abilityIcons.mergeIcons;
            }
            if (instance.emissiveIconMat == null)
            {
                abilityIcons ??= card.Validate<PaperCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                instance.emissiveIconMat = abilityIcons.emissiveIconMat;
            }
            return flag;
        });
        CodeInstruction code2 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, bool>>((flag, instance) =>
        {
            flag &= Config.UsingPaperTotemAbilities || instance.GetComponentInParent<PaperCardAnimationController>() != null;
            if (!flag)
            {
                return flag;
            }
            Card card = instance.GetComponentInParent<Card>();
            if (card == null || card.abilityIcons != instance)
            {
                return flag;
            }
            CardAbilityIcons abilityIcons = null;
            if (instance.totemIcons == null || instance.totemIcons.Count == 0)
            {
                abilityIcons ??= card.Validate<PaperCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                instance.totemIcons = abilityIcons.totemIcons;
            }
            if (instance.emissiveTotemIcons == null || instance.emissiveTotemIcons.Count == 0)
            {
                abilityIcons ??= card.Validate<PaperCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                instance.emissiveTotemIcons = abilityIcons.emissiveTotemIcons;
            }
            if (instance.emissiveIconMat == null)
            {
                abilityIcons ??= card.Validate<PaperCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                instance.emissiveIconMat = abilityIcons.emissiveIconMat;
            }
            if (instance.totemIconMat == null)
            {
                abilityIcons ??= card.Validate<PaperCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
                instance.totemIconMat = abilityIcons.totemIconMat;
            }
            return flag;
        });
        CodeInstruction code3 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, bool>>((flag, instance) =>
        {
            flag &= Config.UsingDiskLatchAbility || instance.GetComponentInParent<DiskCardAnimationController>() != null;
            if (!flag)
            {
                return flag;
            }
            Card card = instance.GetComponentInParent<Card>();
            if (card == null || card.abilityIcons != instance)
            {
                return flag;
            }
            if (instance.latchIcon == null)
            {
                instance.latchIcon = card.Validate<DiskCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>().latchIcon;
            }
            return flag;
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].LoadsField(field1))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_3),
                    new CodeInstruction(code1)
                });
                i += 3;
            }
            else if (codes[i].LoadsField(field2))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_3),
                    new CodeInstruction(code2)
                });
                i += 3;
            }
            else if (codes[i].LoadsField(field3))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldarg_3),
                    new CodeInstruction(code3)
                });
                i += 3;
            }
        }
        return codes;
    }
}
