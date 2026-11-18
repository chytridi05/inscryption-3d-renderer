using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardAnimationController))]
public static class CardAnimationControllerExtension
{
    public static T ValidateComponent<T>(this Component __instance) where T : Component => __instance.GetComponent<T>() ?? __instance.gameObject.AddComponent<T>();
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
    public static void PlayBloodCostParticles(this CardAnimationController __instance)
    {
        (__instance as PaperCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<PaperCardAnimationController>(true)).PlayBloodCostParticles();
    }
    public static void SetMarkedForFishHook(this CardAnimationController __instance, bool marked)
    {
        (__instance as PaperCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<PaperCardAnimationController>(true)).SetMarkedForFishHook(marked);
    }
    public static void SpawnHoloPortrait(this CardAnimationController __instance, GameObject prefab)
    {
        (__instance as DiskCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<DiskCardAnimationController>(true)).SpawnHoloPortrait(prefab);
    }
    public static void SetWeaponMesh(this CardAnimationController __instance, DiskCardWeapon weapon)
    {
        (__instance as DiskCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<DiskCardAnimationController>(true)).SetWeaponMesh(weapon);
    }
    public static void ShowWeaponAnim(this CardAnimationController __instance)
    {
        (__instance as DiskCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<DiskCardAnimationController>(true)).ShowWeaponAnim();
    }
    public static void HideWeaponAnim(this CardAnimationController __instance)
    {
        (__instance as DiskCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<DiskCardAnimationController>(true)).HideWeaponAnim();
    }
    public static void AimWeaponAnim(this CardAnimationController __instance, Vector3 target)
    {
        (__instance as DiskCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<DiskCardAnimationController>(true)).AimWeaponAnim(target);
    }
    public static void Expand(this CardAnimationController __instance, bool immediate = false)
    {
        (__instance as DiskCardAnimationController)?.Expand(immediate);
    }
    public static void Contract(this CardAnimationController __instance)
    {
        (__instance as DiskCardAnimationController)?.Contract();
    }
    public static void SetHologramShown(this CardAnimationController __instance, bool shown, Material hologramMaterial = null)
    {
        (__instance as DiskCardAnimationController ?? __instance.ValidateComponent<CardAnimationControllerManager>().AddAnim<DiskCardAnimationController>(true)).SetHologramShown(shown, hologramMaterial);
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
