using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension callbacks for managing the lifetime and display settings of wizard card models.
/// </summary>
[HarmonyPatch(typeof(WizardCardAnimationController))]
public static class WizardCardAnimationExtension
{
    /// <summary>
    /// The callback method when the wizard card animation controller is instantiated.
    /// </summary>
    /// <param name="anim">The instantiated wizard card animation controller component.</param>
    public static void OnInstantiated(this WizardCardAnimationController anim)
    {
        if (anim.GetComponent<Animator>() == null)
        {
            anim.gameObject.AddComponent<Animator>();
        }
        if (anim.GetComponent<AudioKeyframeEvents>() == null)
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<AudioKeyframeEvents>()), anim.gameObject.AddComponent<AudioKeyframeEvents>());
        }
        if (anim.cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>() == null)
        {
            RenderStatsLayer comp = anim.cardRenderer.GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
            if (comp != null)
            {
                CanvasRenderStatsLayer layer = comp.gameObject.AddComponent<CanvasRenderStatsLayer>();
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(comp), layer);
                layer.bendable = layer.bendableCardRenderer != null;
            }
        }
        if (anim is GiantWizardCardAnimationController)
        {
            if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
            {
                anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
            }
        }
    }
    /// <summary>
    /// The callback method when the wizard card animation controller is scheduled for destruction.
    /// </summary>
    /// <param name="anim">The wizard card animation controller component being destroyed.</param>
    public static void OnDestroyed(this WizardCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the wizard card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled wizard card animation controller component.</param>
    public static void OnEnabled(this WizardCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        cardRenderer.transform.localPosition = Vector3.zero;
        cardRenderer.transform.localScale = Vector3.one;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        layer.enabled = true;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = false;
        }
        anim.Card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        anim.Card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
        anim.Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
        anim.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
        anim.GetComponent<Animator>().enabled = true;
        anim.GetComponent<AudioKeyframeEvents>().enabled = true;
        if (anim is GiantWizardCardAnimationController)
        {
            cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
            cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            anim.GetComponent<TableAnimationKeyframeEvents>().enabled = true;
        }
        else
        {
            anim.GetComponent<TableAnimationKeyframeEvents>()?.enabled = false;
        }
        SelectableCard card = anim.Card as SelectableCard;
        if (card != null)
        {
            card.animationParent = anim.cardRenderer.transform;
            card.localRotationOffset = Vector3.zero;
            for (int i = 0; i < card.transform.childCount; i++)
            {
                if (card.dustParticles != null)
                {
                    break;
                }
                Transform child = card.transform.GetChild(i);
                card.dustParticles = child.GetComponent<ParticleSystem>();
            }
        }
    }
    /// <summary>
    /// The callback method when the wizard card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled wizard card animation controller component.</param>
    public static void OnDisabled(this WizardCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        foreach (Renderer renderer in layer.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            renderer.forceRenderingOff = true;
        }
    }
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
        WizardCardAnimationController anim = otherCard.Anim() as WizardCardAnimationController;
        __result &= anim != null && anim.WizardPortrait == null;
    }
    [HarmonyPostfix, HarmonyPatch(typeof(WizardBattlePortraitSlot), nameof(WizardBattlePortraitSlot.RespondsToOtherCardDie))]
    private static void RespondsToOtherCardDie(PlayableCard card, ref bool __result)
    {
        WizardCardAnimationController anim = card.Anim() as WizardCardAnimationController;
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
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3 GIANT_RENDERER_SCALE = new(4.4f, 2.1f, 1f);
}

/// <summary>
/// The wizard card animation controller type used for giant cards.
/// </summary>
public class GiantWizardCardAnimationController : WizardCardAnimationController
{
}