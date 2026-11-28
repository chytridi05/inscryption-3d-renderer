using HarmonyLib;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattlePortraitSlot))]
internal static class WizardBattlePortraitSlotPatches
{
    private static readonly ConditionalWeakTable<WizardBattle3DPortrait, WizardCardAnimationController> portraitOwners = new();
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.InstantiateWizardPortrait))]
    private static void TrackPortraitOwner(WizardBattlePortraitSlot __instance, PlayableCard card)
    {
        if (__instance.WizardPortrait != null && card.Anim is WizardCardAnimationController anim)
        {
            portraitOwners.Add(__instance.WizardPortrait, anim);
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.PlayDeathAnimation))]
    private static void DropDyingPortraitReference(WizardBattle3DPortrait __instance, float shrinkDelay)
    {
        WizardBattlePortraitSlot slot = __instance.GetComponentInParent<WizardBattlePortraitSlot>();
        if (slot != null && slot.WizardPortrait == __instance)
        {
            if (UsesBoardPortraitStats && slot.CardSlot != null && slot.CardSlot.IsPlayerSlot && slot.statsPanelParent.gameObject.activeSelf)
            {
                slot.HideStatsPanel(shrinkDelay);
            }
            slot.WizardPortrait = null;
            StopSummonParticles(slot);
        }
        ForgetPortraitOwner(__instance);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.ManagedUpdate))]
    private static void ReleaseOrphanedPortrait(WizardBattlePortraitSlot __instance)
    {
        if (__instance.WizardPortrait == null)
        {
            return;
        }
        CardSlot slot = __instance.CardSlot;
        if (slot == null || !HasPortraitFor(__instance, slot.Card))
        {
            ReleasePortrait(__instance);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.SummonAnimation))]
    private static IEnumerator GuardSummon(IEnumerator original, WizardBattlePortraitSlot __instance, PlayableCard card)
    {
        using (original as IDisposable)
        {
            if (!IsCurrentOccupant(__instance, card) || card.Anim is not WizardCardAnimationController anim || __instance.WizardPortrait != null)
            {
                yield break;
            }
            string cardName = card.Info.name;
            WizardBattle3DPortrait expectedPortrait = __instance.WizardPortrait;
            while (IsCurrentOccupant(__instance, card) && !card.Dead && card.Anim == anim && card.Info.name == cardName && ReferenceEquals(__instance.WizardPortrait, expectedPortrait) && original.MoveNext())
            {
                expectedPortrait = __instance.WizardPortrait;
                yield return original.Current;
            }
        }
    }
    private static bool IsCurrentOccupant(WizardBattlePortraitSlot slot, PlayableCard card)
    {
        return slot != null && card != null && card.OnBoard && slot.CardSlot == card.Slot && slot.CardSlot.Card == card;
    }
    internal static bool HasPortraitFor(WizardBattlePortraitSlot slot, PlayableCard card)
    {
        return IsCurrentOccupant(slot, card) && slot.WizardPortrait != null && card.Anim is WizardCardAnimationController anim && anim.WizardPortrait == slot.WizardPortrait;
    }
    private static bool IsOutsideMagnificus => Singleton<BoardManager3D>.Instance is BoardManager3D and not MagnificusBoardManager;
    private static bool UsesBoardPortraitStats => IsOutsideMagnificus && Config.UsingWizard3DPortraits;

    private static bool UseCardStats(CardSlot slot)
    {
        return IsOutsideMagnificus ? !Config.UsingWizard3DPortraits : slot.IsPlayerSlot;
    }
    internal static void ShowStatsPanelForCurrentCard(WizardBattlePortraitSlot slot)
    {
        if (slot != null && slot.CardSlot != null && !UseCardStats(slot.CardSlot) && HasPortraitFor(slot, slot.CardSlot.Card))
        {
            slot.ShowStatsPanel();
        }
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(WizardBattlePortraitSlot.ShowStatsPanel))]
    private static IEnumerable<CodeInstruction> RouteSlotAbilityDisplay(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        List<CodeInstruction> code = instructions.ToList();
        FieldInfo previousHealth = AccessTools.DeclaredField(typeof(WizardBattlePortraitSlot), "prevHealthValue");
        MethodInfo abilities = AccessTools.PropertyGetter(typeof(CardInfo), nameof(CardInfo.Abilities));
        int savedHealth = previousHealth == null ? -1 : code.FindIndex(instruction => instruction.StoresField(previousHealth));
        int abilityLookup = abilities == null ? -1 : code.FindIndex(instruction => instruction.Calls(abilities));
        CodeInstruction last = code.LastOrDefault();
        if (savedHealth < 0 || abilityLookup <= savedHealth || last?.opcode != OpCodes.Ret
            || code.FindLastIndex(instruction => instruction.StoresField(previousHealth)) != savedHealth)
        {
            Debug.LogWarning("3DRenderer: could not locate the Wizard slot ability display.");
            return code;
        }

        Label done = generator.DefineLabel();
        last.labels.Add(done);
        code.InsertRange(savedHealth + 1, new[]
        {
            new CodeInstruction(OpCodes.Ldarg_0),
            CodeInstruction.Call(typeof(WizardBattlePortraitSlotPatches), nameof(ShowManagedAbilities)),
            new CodeInstruction(OpCodes.Brtrue, done)
        });
        return code;
    }

    private static bool ShowManagedAbilities(WizardBattlePortraitSlot slot)
    {
        if (!UsesBoardPortraitStats || !slot.TryGetComponent(out WizardSlotAbilityIcons icons))
        {
            return false;
        }

        icons.Refresh(slot.CardSlot.Card);
        return true;
    }

    internal static void RefreshVisibleAbilities(PlayableCard card)
    {
        if (UsesBoardPortraitStats && !card.Dead && card.OnBoard)
        {
            WizardBattlePortraitSlot slot = Singleton<WizardPortraitSlotManager>.Instance?.GetPortraitSlotForCardSlot(card.Slot);
            if (HasPortraitFor(slot, card) && slot.statsPanelParent.gameObject.activeSelf
                && slot.TryGetComponent(out WizardSlotAbilityIcons icons))
            {
                icons.Refresh(card);
            }
        }
    }
    internal static bool HasVisibleSlotStats(PlayableCard card, WizardCardAnimationController anim, bool wasHidden)
    {
        if (!UsesBoardPortraitStats || card == null || !card.OnBoard || card.Slot.Card != card)
        {
            return false;
        }
        if (card.Dead && wasHidden)
        {
            return true;
        }
        WizardBattlePortraitSlot slot = Singleton<WizardPortraitSlotManager>.Instance?.GetPortraitSlotForCardSlot(card.Slot);
        return slot != null && slot.WizardPortrait != null && slot.WizardPortrait == anim.WizardPortrait
            && slot.statsPanelParent.gameObject.activeSelf;
    }
    internal static void SpawnPortraitImmediately(WizardBattlePortraitSlot slot, PlayableCard card, CardInfo info)
    {
        GameObject prefab = slot.glitched ? null : ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_" + info.name);
        if (prefab == null)
        {
            prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
        }
        if (prefab != null)
        {
            ReleasePortrait(slot);
            slot.InstantiateWizardPortrait(card, prefab);
            slot.WizardPortrait.PlaySpawnAnimation(immediate: true);
        }
    }
    internal static WizardBattle3DPortrait UnbindPortrait(WizardBattlePortraitSlot slot)
    {
        WizardBattle3DPortrait portrait = slot.WizardPortrait;
        slot.WizardPortrait = null;
        if (slot.statsPanelParent.gameObject.activeSelf)
        {
            slot.HideStatsPanel(0f);
        }
        StopSummonParticles(slot);
        slot.glowSlotParent.gameObject.SetActive(false);
        return portrait;
    }
    internal static void ReleasePortrait(WizardBattlePortraitSlot slot)
    {
        if (slot == null || slot.WizardPortrait == null)
        {
            return;
        }
        WizardBattle3DPortrait portrait = UnbindPortrait(slot);
        if (portrait.transform.parent == slot.transform)
        {
            DestroyPortrait(portrait);
        }
    }
    internal static void ReleaseDetachedPortrait(WizardBattle3DPortrait portrait)
    {
        if (portrait == null || !portraitOwners.TryGetValue(portrait, out _))
        {
            return;
        }
        WizardBattlePortraitSlot slot = portrait.GetComponentInParent<WizardBattlePortraitSlot>();
        if (slot == null || slot.WizardPortrait != portrait)
        {
            DestroyPortrait(portrait);
        }
    }
    internal static void DestroyPortrait(WizardBattle3DPortrait portrait)
    {
        ForgetPortraitOwner(portrait);
        portrait.CleanUpAndDestroy();
    }
    private static void ForgetPortraitOwner(WizardBattle3DPortrait portrait)
    {
        if (portraitOwners.TryGetValue(portrait, out WizardCardAnimationController owner) && owner != null && owner.WizardPortrait == portrait)
        {
            owner.WizardPortrait = null;
        }
        portraitOwners.Remove(portrait);
    }
    private static void StopSummonParticles(WizardBattlePortraitSlot slot)
    {
        ParticleSystem.EmissionModule emission = slot.glowSlotParticles.emission;
        emission.rateOverTime = 0f;
    }
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardResolve))]
    private static void RespondsToOtherCardResolve(WizardBattlePortraitSlot __instance, PlayableCard otherCard, ref bool __result)
    {
        __result = __result && (NeedsPortrait(otherCard) || HasQueuedFrameFor(__instance, otherCard));
    }
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.OnOtherCardResolve))]
    private static IEnumerator CloseQueueFrameWithoutSummon(IEnumerator original, WizardBattlePortraitSlot __instance, PlayableCard otherCard)
    {
        if (otherCard.Dead || (IsCurrentOccupant(__instance, otherCard) && NeedsPortrait(otherCard)))
        {
            yield return original;
        }
        else if (HasQueuedFrameFor(__instance, otherCard))
        {
            __instance.queueCardAnim.Play("hidden", 0, 0f);
        }
    }
    private static bool NeedsPortrait(PlayableCard card)
    {
        return card.Anim is WizardCardAnimationController anim && anim.WizardPortrait == null;
    }
    private static bool HasQueuedFrameFor(WizardBattlePortraitSlot slot, PlayableCard card)
    {
        return card.OpponentCard && card.OriginatedFromQueue && slot.CardSlot == card.Slot && slot.queueCardParent.gameObject.activeSelf && slot.queueCard.Info == card.Info;
    }
    [HarmonyPostfix, HarmonyPatch(nameof(WizardBattlePortraitSlot.RespondsToOtherCardDie))]
    private static void RespondsToOtherCardDie(WizardBattlePortraitSlot __instance, PlayableCard card, ref bool __result)
    {
        __result = __result && card.Anim is WizardCardAnimationController anim && __instance.WizardPortrait == anim.WizardPortrait;
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(WizardBattlePortraitSlot.OnOtherCardResolve), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> OnOtherCardResolve(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        MethodInfo method1 = AccessTools.Method(typeof(MagnificusDuelDisk), nameof(MagnificusDuelDisk.OnCardPlayed));
        MethodInfo method2 = AccessTools.Method(typeof(ViewManager), nameof(ViewManager.SwitchToView));
        MethodInfo method3 = AccessTools.PropertySetter(typeof(ViewController), nameof(ViewController.LockState));
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(method1))
            {
                Label label1 = generator.DefineLabel();
                Label label2 = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Dup).MoveLabelsFrom(instruction);
                yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(UnityEngine.Object), "op_Implicit"));
                yield return new CodeInstruction(OpCodes.Brtrue, label1);
                for (int i = 0; i < ((MethodInfo)instruction.operand).GetParameters().Length + 1; i++)
                {
                    yield return new CodeInstruction(OpCodes.Pop);
                }
                yield return CodeInstruction.Call(typeof(WizardBattlePortraitSlotPatches), nameof(OnCardPlayed));
                yield return new CodeInstruction(OpCodes.Br, label2);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label1 } };
                yield return new CodeInstruction(instruction);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label2 } };
                continue;
            }
            else if (instruction.Calls(method2) || instruction.Calls(method3))
            {
                Label label1 = generator.DefineLabel();
                Label label2 = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Call, AccessTools.PropertyGetter(typeof(SaveManager), nameof(SaveManager.SaveFile))).MoveLabelsFrom(instruction);
                yield return new CodeInstruction(OpCodes.Callvirt, AccessTools.PropertyGetter(typeof(SaveFile), nameof(SaveFile.IsMagnificus)));
                yield return new CodeInstruction(OpCodes.Brtrue, label1);
                for (int i = 0; i < ((MethodInfo)instruction.operand).GetParameters().Length + 1; i++)
                {
                    yield return new CodeInstruction(OpCodes.Pop);
                }
                yield return new CodeInstruction(OpCodes.Br, label2);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label1 } };
                yield return new CodeInstruction(instruction);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label2 } };
                continue;
            }
            yield return instruction;
        }
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(WizardBattlePortraitSlot.SummonAnimation), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> SummonAnimation(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        List<CodeInstruction> list = instructions.ToList();
        MethodInfo method = AccessTools.Method(typeof(ResourceBank), nameof(ResourceBank.Get), new[] { typeof(string) }, new[] { typeof(GameObject) });
        MethodInfo hasObject = AccessTools.Method(typeof(UnityEngine.Object), "op_Implicit");
        MethodInfo isPlayerSlot = AccessTools.PropertyGetter(typeof(CardSlot), nameof(CardSlot.IsPlayerSlot));
        MethodInfo useCardStats = AccessTools.Method(typeof(WizardBattlePortraitSlotPatches), nameof(UseCardStats));
        for (int i = 0; i < list.Count; i++)
        {
            CodeInstruction instruction = list[i];
            if (instruction.Calls(isPlayerSlot))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = useCardStats;
            }
            yield return instruction;
            if (i > 0 && list[i].Calls(method) && list[i - 1].opcode != OpCodes.Ldstr)
            {
                Label loadedPrefab = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Dup);
                yield return new CodeInstruction(OpCodes.Call, hasObject);
                yield return new CodeInstruction(OpCodes.Brtrue, loadedPrefab);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Ldstr, "Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
                yield return new CodeInstruction(OpCodes.Call, method);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { loadedPrefab } };
            }
        }
    }
    private static void OnCardPlayed()
    {
        AudioController.Instance.PlaySound3D("dueldisk_card_played", MixerGroup.TableObjectsSFX, Singleton<BoardManager>.Instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.8f;
    }
}