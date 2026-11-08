using HarmonyLib;
using System.Reflection;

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
        CodeInstruction code1 = CodeInstruction.CallClosure<Action<bool, CardAbilityIcons, PlayableCard>>((flag, instance, playableCard) =>
        {
            if (!flag || !(instance.mergeIcons != null && instance.mergeIcons.Count > 0))
            {
                return;
            }
            CardAbilityIcons abilityIcons = playableCard.Validate<PaperCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
            instance.mergeIcons.AddRange(abilityIcons.mergeIcons);
            instance.totemIcons.AddRange(abilityIcons.totemIcons);
            instance.emissiveTotemIcons.AddRange(abilityIcons.emissiveTotemIcons);
            instance.boonIcon = abilityIcons.boonIcon;
            instance.emissiveIconMat = abilityIcons.emissiveIconMat;
            instance.totemIconMat = abilityIcons.totemIconMat;
        });
        CodeInstruction code2 = CodeInstruction.CallClosure<Action<bool, CardAbilityIcons, PlayableCard>>((flag, instance, playableCard) =>
        {
            if (!flag || instance.latchIcon != null)
            {
                return;
            }
            CardAbilityIcons abilityIcons = playableCard.Validate<DiskCardAnimationController>().cardRenderer.GetComponentInChildren<CardAbilityIcons>();
            instance.latchIcon = abilityIcons.latchIcon;
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].LoadsField(field1) || codes[i].LoadsField(field2))
            {
                codes.Insert(++i, code1);
            }
            else if (codes[i].LoadsField(field3))
            {
                codes.Insert(++i, code2);
            }
        }
        return codes;
    }
}
