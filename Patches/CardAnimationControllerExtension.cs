using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardAnimationController))]
public static class CardAnimationControllerExtension
{
    public static void PlayGlitchOutAnimation(this CardAnimationController __instance)
    {
        if (__instance is PaperCardAnimationController)
        {
            (__instance as PaperCardAnimationController).PlayGlitchOutAnimation();
        }
        else if (__instance is GravestoneCardAnimationController)
        {
            (__instance as GravestoneCardAnimationController).PlayGlitchOutAnimation();
        }
        else
        {
            if (__instance is WizardCardAnimationController)
            {
                CustomCoroutine.WaitThenExecute(0.2f, delegate
                {
                    WizardBattle3DPortrait portrait = (__instance as WizardCardAnimationController).WizardPortrait;
                    if (portrait != null)
                    {
                        UnityEngine.Object.Destroy(portrait.gameObject);
                    }
                }, unscaledTime: true);
            }
            GlitchOutAssetEffect.GlitchModel(__instance.Card.StatsLayer.Renderer.transform);
        }
    }
    [HarmonyPrefix, HarmonyPriority(Priority.Last), HarmonyPatch(typeof(PaperCardAnimationController), "PlayGlitchOutAnimation")]
    private static bool PlayGlitchOutAnimation(CardAnimationController __instance, bool __runOriginal)
    {
        if (__runOriginal)
        {
            if (__instance.PlayableCard != null)
            {
                return true;
            }
            if (__instance.Card != null && __instance.Card.StatsLayer != null && __instance.Card.StatsLayer.Renderer != null)
            {
                GlitchOutAssetEffect.GlitchModel(__instance.Card.StatsLayer.Renderer.transform);
            }
        }
        return false;
    }
}
