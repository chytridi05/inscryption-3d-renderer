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

    [HarmonyPostfix, HarmonyPatch("InstantiateWizardPortrait")]
    private static void TrackPortraitOwner(WizardBattlePortraitSlot __instance, PlayableCard card)
    {
        if (__instance.WizardPortrait != null && card.Anim is WizardCardAnimationController anim)
        {
            portraitOwners.Add(__instance.WizardPortrait, anim);
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.PlayDeathAnimation))]
    private static void DropDyingPortraitReference(WizardBattle3DPortrait __instance)
    {
        WizardBattlePortraitSlot slot = __instance.GetComponentInParent<WizardBattlePortraitSlot>();
        if (slot != null && slot.WizardPortrait == __instance)
        {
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

    [HarmonyPostfix, HarmonyPatch("SummonAnimation")]
    private static IEnumerator GuardSummon(IEnumerator original, WizardBattlePortraitSlot __instance, PlayableCard card)
    {
        using (original as IDisposable)
        {
            if (!IsCurrentOccupant(__instance, card) || card.Anim is not WizardCardAnimationController || __instance.WizardPortrait != null)
            {
                yield break;
            }

            CardInfo info = card.Info;
            WizardBattle3DPortrait expectedPortrait = __instance.WizardPortrait;
            while (IsCurrentOccupant(__instance, card) && !card.Dead && card.Info == info
                && ReferenceEquals(__instance.WizardPortrait, expectedPortrait) && original.MoveNext())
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

    [HarmonyPostfix, HarmonyPatch("RespondsToOtherCardResolve")]
    private static void RespondsToOtherCardResolve(PlayableCard otherCard, ref bool __result)
    {
        __result &= otherCard.Anim is WizardCardAnimationController anim && anim.WizardPortrait == null;
    }
    [HarmonyPostfix, HarmonyPatch("RespondsToOtherCardDie")]
    private static void RespondsToOtherCardDie(WizardBattlePortraitSlot __instance, PlayableCard card, ref bool __result)
    {
        __result = __result && card.Anim is WizardCardAnimationController anim && __instance.WizardPortrait == anim.WizardPortrait;
    }
    [HarmonyTranspiler, HarmonyPatch("OnOtherCardResolve", MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> OnOtherCardResolve(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        MethodInfo playCard = AccessTools.Method(typeof(MagnificusDuelDisk), nameof(MagnificusDuelDisk.OnCardPlayed)); // MagnificusDuelDisk.OnCardPlayed(): void
        MethodInfo switchView = AccessTools.Method(typeof(ViewManager), nameof(ViewManager.SwitchToView)); // ViewManager.SwitchToView(View view, bool immediate = false, bool lockAfter = false): void
        MethodInfo setViewLock = AccessTools.PropertySetter(typeof(ViewController), nameof(ViewController.LockState));
        MethodInfo hasObject = AccessTools.Method(typeof(UnityEngine.Object), "op_Implicit");
        MethodInfo getSaveFile = AccessTools.PropertyGetter(typeof(SaveManager), nameof(SaveManager.SaveFile));
        MethodInfo isMagnificus = AccessTools.PropertyGetter(typeof(SaveFile), nameof(SaveFile.IsMagnificus));
        foreach (CodeInstruction instruction in instructions)
        {
            bool playsDuelDisk = instruction.Calls(playCard);
            if (!playsDuelDisk && !instruction.Calls(switchView) && !instruction.Calls(setViewLock))
            {
                yield return instruction;
                continue;
            }

            Label callOriginal = generator.DefineLabel();
            Label done = generator.DefineLabel();
            if (playsDuelDisk)
            {
                yield return new CodeInstruction(OpCodes.Dup).MoveLabelsFrom(instruction);
                yield return new CodeInstruction(OpCodes.Call, hasObject);
            }
            else
            {
                yield return new CodeInstruction(OpCodes.Call, getSaveFile).MoveLabelsFrom(instruction);
                yield return new CodeInstruction(OpCodes.Callvirt, isMagnificus);
            }
            yield return new CodeInstruction(OpCodes.Brtrue, callOriginal);

            int stackValues = ((MethodInfo)instruction.operand).GetParameters().Length + 1;
            for (int i = 0; i < stackValues; i++)
            {
                yield return new CodeInstruction(OpCodes.Pop);
            }
            if (playsDuelDisk)
            {
                yield return CodeInstruction.Call(typeof(WizardBattlePortraitSlotPatches), nameof(PlayCardSound));
            }
            yield return new CodeInstruction(OpCodes.Br, done);
            instruction.labels.Add(callOriginal);
            yield return instruction;
            yield return new CodeInstruction(OpCodes.Nop) { labels = { done } };
        }
    }
    private static void PlayCardSound()
    {
        AudioController.Instance.PlaySound3D("dueldisk_card_played", MixerGroup.TableObjectsSFX, Singleton<BoardManager>.Instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.8f;
    }
    [HarmonyTranspiler, HarmonyPatch("SummonAnimation", MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> SummonAnimation(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        List<CodeInstruction> list = instructions.ToList();
        MethodInfo method = AccessTools.Method(typeof(ResourceBank), "Get", new[] { typeof(string) }, new[] { typeof(GameObject) });
        MethodInfo hasObject = AccessTools.Method(typeof(UnityEngine.Object), "op_Implicit");
        for (int i = 0; i < list.Count; i++)
        {
            yield return list[i];
            if (i > 0 && list[i].Calls(method) && list[i - 1].opcode != OpCodes.Ldstr) // ResourceBank.Get<GameObject>(string pathName): GameObject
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
}
