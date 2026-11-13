using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardCardAnimationController))]
internal class WizardCardAnimationControllerPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(WizardCardAnimationController.PlayHitAnimation))]
    private static void PlayHitAnimation(WizardCardAnimationController __instance)
    {
        if (__instance.WizardPortrait == null)
        {
            if (!__instance.Anim.GetBool("dying"))
            {
                AudioController.Instance.PlaySound3D("card_attack_damage", MixerGroup.TableObjectsSFX, __instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
                __instance.Anim.SetTrigger("take_hit");
            }
        }
    }
    [HarmonyPrefix, HarmonyPatch(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.PlayAttackAnimation))]
    private static void Prefix(ref bool attackPlayer, CardSlot target)
    {
        attackPlayer |= Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(target).WizardPortrait == null;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(WizardBattle3DPortrait), nameof(WizardBattle3DPortrait.PlayAttackAnimation))]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method = AccessTools.PropertyGetter(typeof(Vector3), nameof(Vector3.up));
        CodeInstruction code = CodeInstruction.CallClosure<Func<Vector3, WizardBattle3DPortrait, Vector3>>((vector, instance) =>
        {
            return vector *= instance.projectileTargetSlot.transform.TransformVector(Vector3.up).magnitude;
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method))
            {
                codes.InsertRange(i + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    code
                });
                i += 2;
            }
        }
        return codes;
    }
    [HarmonyPostfix, HarmonyPatch(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.RespondsToOtherCardResolve))]
    private static void RespondsToOtherCardResolve(PlayableCard otherCard, ref bool __result)
    {
        CardAnimationControllerManager manager = otherCard.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        WizardCardAnimationController anim = manager.GetAnim<WizardCardAnimationController>();
        __result &= anim != null && anim.WizardPortrait == null;
    }
    [HarmonyPostfix, HarmonyPatch(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.RespondsToOtherCardDie))]
    private static void RespondsToOtherCardDie(PlayableCard card, ref bool __result)
    {
        CardAnimationControllerManager manager = card.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        WizardCardAnimationController anim = manager.GetAnim<WizardCardAnimationController>();
        __result &= anim != null;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.OnOtherCardResolve), MethodType.Enumerator)]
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
    [HarmonyTranspiler, HarmonyPatch(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.SummonAnimation), MethodType.Enumerator)]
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
