using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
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
    private static IEnumerable<CodeInstruction> OnOtherCardResolve(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        List<CodeInstruction> list = instructions.ToList();
        MethodInfo method1 = AccessTools.Method(typeof(MagnificusDuelDisk), "OnCardPlayed");
        MethodInfo method2 = AccessTools.Method(typeof(ViewManager), "SwitchToView");
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i].Calls(method1)) // MagnificusDuelDisk.OnCardPlayed
            {
                Label label1 = generator.DefineLabel();
                Label label2 = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Nop) { labels = list[i].labels };
                yield return new CodeInstruction(OpCodes.Dup);
                yield return new CodeInstruction(OpCodes.Brtrue, label1);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return CodeInstruction.CallClosure<Action<MagnificusDuelDisk>>(instance =>
                {
                    AudioController.Instance.PlaySound3D("dueldisk_card_played", MixerGroup.TableObjectsSFX, Singleton<BoardManager>.Instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.8f;
                });
                yield return new CodeInstruction(OpCodes.Br, label2);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label1 } };
                yield return new CodeInstruction(list[i]) { labels = { } };
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label2 } };
            }
            else if (list[i].Calls(method2)) // ViewManager.SwitchToView
            {
                Label label1 = generator.DefineLabel();
                Label label2 = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Nop) { labels = list[i].labels };
                yield return new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(SaveManager), "saveFile"));
                yield return new CodeInstruction(OpCodes.Call, AccessTools.PropertyGetter(typeof(SaveFile), "IsMagnificus"));
                yield return new CodeInstruction(OpCodes.Brtrue, label1);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Br, label2);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label1 } };
                yield return new CodeInstruction(list[i]) { labels = { } };
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label2 } };
            }
            else
            {
                yield return list[i];
            }
        }
    }
    [HarmonyTranspiler, HarmonyPatch("SummonAnimation", MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> SummonAnimation(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        List<CodeInstruction> list = instructions.ToList();
        MethodInfo method = AccessTools.Method(typeof(ResourceBank), "Get", new[] { typeof(string) }, new[] { typeof(GameObject) });
        for (int i = 1; i < list.Count; i++)
        {
            yield return list[i];
            if (list[i].Calls(method) && list[i - 1].opcode != OpCodes.Ldstr) // ResourceBank.Get<GameObject>
            {
                Label label1 = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Brtrue, label1);
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Ldstr, "Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
                yield return new CodeInstruction(OpCodes.Call, method);
                yield return new CodeInstruction(OpCodes.Nop) { labels = { label1 } };
            }
        }
    }
}
