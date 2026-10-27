using HarmonyLib;
using Pixelplacement;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch]
public static class CardAnimationExtension
{
    public static void PlayGlitchOutAnimation(this CardAnimationController anim)
    {
        if (anim is PaperCardAnimationController paperCardAnim)
        {
            paperCardAnim.PlayGlitchOutAnimation();
            return;
        }
        if (anim is GravestoneCardAnimationController gravestoneCardAnim)
        {
            gravestoneCardAnim.PlayGlitchOutAnimation();
            return;
        }
        GlitchOutAssetEffect.GlitchModel(anim.cardRenderer.transform);
    }
    public static void PlayBloodCostParticles(this CardAnimationController anim)
    {
        if (anim is PaperCardAnimationController paperCardAnim)
        {
            paperCardAnim.PlayBloodCostParticles();
            return;
        }
        GameObject bloodCostParticles = anim.cardRenderer.transform.Find("BloodCostParticles")?.gameObject;
        if (bloodCostParticles == null)
        {
            GameObject original = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<PaperCardAnimationController>().bloodCostParticles.gameObject;
            bloodCostParticles = UnityEngine.Object.Instantiate(original, anim.cardRenderer.transform, false);
            bloodCostParticles.name = "BloodCostParticles";
        }
        bloodCostParticles.gameObject.SetActive(value: false);
        bloodCostParticles.gameObject.SetActive(value: true);
    }
    public static void SetMarkedForFishHook(this CardAnimationController anim, bool marked)
    {
        if (anim is PaperCardAnimationController paperCardAnim)
        {
            paperCardAnim.SetMarkedForFishHook(marked);
            return;
        }
        Renderer fishHookMarker = anim.cardRenderer.transform.Find("FishHookMarker")?.GetComponent<Renderer>();
        if (fishHookMarker == null)
        {
            GameObject original = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<PaperCardAnimationController>().fishHookMarker.gameObject;
            fishHookMarker = UnityEngine.Object.Instantiate(original, anim.cardRenderer.transform, false).GetComponent<Renderer>();
            fishHookMarker.gameObject.name = "FishHookMarker";
        }
        Color c = fishHookMarker.material.color;
        if (marked)
        {
            fishHookMarker.gameObject.SetActive(value: true);
            fishHookMarker.material.color = new Color(c.r, c.g, c.b, 0f);
            Tween.ShaderColor(fishHookMarker.material, "_Color", new Color(c.r, c.g, c.b, 1f), 0.25f, 0f, Tween.EaseInOut, Tween.LoopType.None, null, delegate
            {
                Tween.ShaderColor(fishHookMarker.material, "_Color", new Color(c.r, c.g, c.b, 0.5f), 1f, 0f, Tween.EaseInOut, Tween.LoopType.PingPong);
            });
        }
        else
        {
            Tween.Cancel(fishHookMarker.material.GetInstanceID());
            Tween.ShaderColor(fishHookMarker.material, "_Color", new Color(c.r, c.g, c.b, 0f), 0.25f, 0f, Tween.EaseInOut, Tween.LoopType.None, null, delegate
            {
                fishHookMarker.gameObject.SetActive(value: false);
            });
        }
    }
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(FishHookGrab), nameof(FishHookGrab.SetHookTargetSlot));
        yield return AccessTools.Method(typeof(PlayerHand), nameof(PlayerHand.OnCardSelected));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(LeshyGoodbyeBattleSequencer), nameof(LeshyGoodbyeBattleSequencer.EndSceneSequence)));
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
    }
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        for (int i = 1; i < codes.Count; i++)
        {
            if (codes[i - 1].opcode != OpCodes.Isinst || codes[i - 1].operand is not Type castType || !typeof(CardAnimationController).IsAssignableFrom(castType) ||
                codes[i].operand is not MethodInfo original || !typeof(CardAnimationController).IsAssignableFrom(original.DeclaringType) || (codes[i].opcode != OpCodes.Call && codes[i].opcode != OpCodes.Callvirt))
            {
                continue;
            }
            MethodInfo replacement = AccessTools.Method(typeof(CardAnimationExtension), original.Name);
            if (replacement != null)
            {
                codes[i - 1].opcode = OpCodes.Nop;
                codes[i - 1].operand = null;
                codes[i].opcode = OpCodes.Call;
                codes[i].operand = replacement;
            }
        }
        return codes;
    }
}
