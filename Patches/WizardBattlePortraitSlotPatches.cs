using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardBattlePortraitSlot))]
internal static class WizardBattlePortraitSlotPatches
{
    [HarmonyPostfix, HarmonyPatch("RespondsToOtherCardResolve")]
    private static void RespondsToOtherCardResolve(PlayableCard otherCard, ref bool __result)
    {
        __result &= otherCard.Anim is WizardCardAnimationController anim && anim.WizardPortrait == null;
    }
    [HarmonyPostfix, HarmonyPatch("RespondsToOtherCardDie")]
    private static void RespondsToOtherCardDie(PlayableCard card, ref bool __result)
    {
        __result &= card.Anim is WizardCardAnimationController;
    }
    [HarmonyTranspiler, HarmonyPatch("OnOtherCardResolve", MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> OnOtherCardResolve(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method1 = AccessTools.Method(typeof(MagnificusDuelDisk), nameof(MagnificusDuelDisk.OnCardPlayed));
        MethodInfo method2 = AccessTools.Method(typeof(ViewManager), nameof(ViewManager.SwitchToView));
        CodeInstruction code1 = CodeInstruction.CallClosure<Action<MagnificusDuelDisk>>(instance =>
        {
            if (instance != null)
            {
                instance.OnCardPlayed();
                return;
            }
            AudioController.Instance.PlaySound3D("dueldisk_card_played", MixerGroup.TableObjectsSFX, Singleton<BoardManager>.Instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.8f;
        });
        CodeInstruction code2 = CodeInstruction.CallClosure<Action<ViewManager, View, bool, bool>>((instance, view, immediate, lockAfter) =>
        {
            if (SaveManager.saveFile.IsMagnificus)
            {
                instance.SwitchToView(view, immediate, lockAfter);
            }
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method1))
            {
                codes[i].opcode = code1.opcode;
                codes[i].operand = code1.operand;
            }
            else if (codes[i].Calls(method2))
            {
                codes[i].opcode = code2.opcode;
                codes[i].operand = code2.operand;
            }
        }
        return codes;
    }
    [HarmonyTranspiler, HarmonyPatch("SummonAnimation", MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> SummonAnimation(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method = AccessTools.Method(typeof(ResourceBank), nameof(ResourceBank.Get), new[] { typeof(string) }, new[] { typeof(GameObject) });
        CodeInstruction code = CodeInstruction.CallClosure<Func<string, GameObject>>(pathName =>
        {
            return ResourceBank.Get<GameObject>(pathName) ?? ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method))
            {
                codes[i].opcode = code.opcode;
                codes[i].operand = code.operand;
            }
        }
        return codes;
    }
}
