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
        CodeInstruction code1 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, CardInfo, bool>>((flag, instance, info) =>
            flag && (Config.UsingPaperMergeAbilities || !UsesPaperModificationIcons(instance, info)));
        CodeInstruction code2 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, CardInfo, bool>>((flag, instance, info) =>
            flag && (Config.UsingPaperTotemAbilities || !UsesPaperModificationIcons(instance, info)));
        CodeInstruction code3 = CodeInstruction.CallClosure<Func<bool, CardAbilityIcons, CardInfo, bool>>((flag, instance, info) =>
        {
            if (info.temple != CardTemple.Tech && (flag &= Config.UsingDiskLatchAbility))
            {
                CardAnimationControllerManager manager = instance.GetComponentInParent<CardAnimationControllerManager>();
                if (manager != null)
                {
                    DiskCardAnimationController anim = manager.AddAnim<DiskCardAnimationController>(true);
                    if (anim != null && anim.cardRenderer.TryGetComponent(out DiskRenderStatsLayer layer))
                    {
                        layer.enabled = true;
                    }
                    if (anim != null && instance.latchIcon == null)
                    {
                        instance.latchIcon = anim.cardRenderer.GetComponentInChildren<CardAbilityIcons>(true)?.latchIcon;
                    }
                }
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
        }
        return codes;
    }
    private sealed class IconLists
    {
        private readonly List<AbilityIconInteractable> merge;
        private readonly List<AbilityIconInteractable> totem;
        private readonly List<AbilityIconInteractable> emissiveTotem;
        private readonly Material emissiveMaterial;
        private readonly Material totemMaterial;
        private readonly CardAbilityIcons source;
        internal readonly CardAnimationControllerManager Manager;

        internal IconLists(CardAbilityIcons target, CardAbilityIcons source, CardAnimationControllerManager manager, bool useMerge, bool useTotem)
        {
            this.source = source;
            Manager = manager;
            merge = target.mergeIcons;
            totem = target.totemIcons;
            emissiveTotem = target.emissiveTotemIcons;
            emissiveMaterial = target.emissiveIconMat;
            totemMaterial = target.totemIconMat;
            if (useMerge)
            {
                target.mergeIcons = source.mergeIcons;
            }
            if (useTotem)
            {
                target.totemIcons = source.totemIcons;
                target.emissiveTotemIcons = source.emissiveTotemIcons;
                target.totemIconMat ??= source.totemIconMat;
            }
            target.emissiveIconMat ??= source.emissiveIconMat;
        }

        internal void Restore(CardAbilityIcons target)
        {
            if (ReferenceEquals(target.mergeIcons, source.mergeIcons))
            {
                target.mergeIcons = merge;
            }
            if (ReferenceEquals(target.totemIcons, source.totemIcons))
            {
                target.totemIcons = totem;
            }
            if (ReferenceEquals(target.emissiveTotemIcons, source.emissiveTotemIcons))
            {
                target.emissiveTotemIcons = emissiveTotem;
            }
            if (ReferenceEquals(target.emissiveIconMat, source.emissiveIconMat))
            {
                target.emissiveIconMat = emissiveMaterial;
            }
            if (ReferenceEquals(target.totemIconMat, source.totemIconMat))
            {
                target.totemIconMat = totemMaterial;
            }
        }
    }

    [HarmonyPrefix, HarmonyPatch(nameof(CardAbilityIcons.UpdateAbilityIcons))]
    private static void PrepareBorrowedIcons(CardAbilityIcons __instance, CardInfo info, List<CardModificationInfo> mods, out IconLists __state)
    {
        __state = null;
        CardAnimationControllerManager manager = __instance.GetComponentInParent<CardAnimationControllerManager>();
        if (manager == null || manager.Card == null || manager.Card.AbilityIcons != __instance || !manager.UsesBorrowedPaperIcons || info == null)
        {
            return;
        }
        List<CardModificationInfo> allMods = info.Mods.Concat(mods ?? Enumerable.Empty<CardModificationInfo>()).ToList();
        bool merge = Config.UsingPaperMergeAbilities && allMods.Any(mod => mod.fromCardMerge);
        bool totem = Config.UsingPaperTotemAbilities && allMods.Any(mod => mod.fromTotem);
        manager.SetBorrowedAbilityUsage(merge, totem);
        if (manager.TryGetBorrowedAbilityIcons(out _, out CardAbilityIcons icons))
        {
            __state = new IconLists(__instance, icons, manager, merge, totem);
        }
    }

    [HarmonyFinalizer, HarmonyPatch(nameof(CardAbilityIcons.UpdateAbilityIcons))]
    private static void RestoreBorrowedIcons(CardAbilityIcons __instance, IconLists __state)
    {
        if (__state != null)
        {
            __state.Restore(__instance);
            __state.Manager.ApplyBorrowedInteraction();
        }
    }

    private static bool UsesPaperModificationIcons(CardAbilityIcons instance, CardInfo info)
    {
        CardAnimationControllerManager manager = instance.GetComponentInParent<CardAnimationControllerManager>();
        return manager != null ? manager.UsesBorrowedPaperIcons : info != null && info.temple is not (CardTemple.Nature or CardTemple.Wizard);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAbilityIcons.SetInteractionEnabled))]
    private static void SetInteractionEnabled(CardAbilityIcons __instance, bool interactionEnabled)
    {
        __instance.GetComponentInParent<CardAnimationControllerManager>()?.SetBorrowedInteraction(__instance, interactionEnabled);
    }
}
