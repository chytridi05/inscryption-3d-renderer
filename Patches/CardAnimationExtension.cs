using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardAnimationController3D))]
public static class CardAnimationExtension
{
    public static void PlayGlitchOutAnimation(this CardAnimationController anim)
    {
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).PlayGlitchOutAnimation();
            return;
        }
        if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).PlayGlitchOutAnimation();
            return;
        }
        GlitchOutAssetEffect.GlitchModel(anim.cardRenderer.transform);
    }
    public static void PlayBloodCostParticles(this CardAnimationController anim)
    {
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).PlayGlitchOutAnimation();
            return;
        }
        anim.Card.OnDisable(anim.Card.OnAwake(anim as PaperCardAnimationController)).PlayBloodCostParticles();
    }
    public static void SetMarkedForFishHook(this CardAnimationController anim, bool marked)
    {
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).SetMarkedForFishHook(marked);
            return;
        }
        anim.Card.OnDisable(anim.Card.OnAwake(anim as PaperCardAnimationController)).SetMarkedForFishHook(marked);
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
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController3D.Awake))]
    private static bool Awake(CardAnimationController3D __instance)
    {
        return __instance.cardRenderer != null;
    }
}
