using HarmonyLib;
using Pixelplacement;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(FishHookGrab))]
internal static class FishHookGrabPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(FishHookGrab.SetHookTargetSlot))]
    private static bool SetHookTargetSlot(FishHookGrab __instance, CardSlot slot)
    {
        if ((__instance.hookTargetCard == null || __instance.hookTargetCard.Anim is PaperCardAnimationController) &&
            (slot?.Card == null || slot.Card.Anim is PaperCardAnimationController))
        {
            return true;
        }
        if (__instance.hookTargetCard != null)
        {
            __instance.hookTargetCard.Anim.SetMarkedForFishHook(marked: false);
        }
        __instance.hookTargetSlot = slot;
        __instance.hookTargetCard = null;
        if (__instance.hookTargetSlot != null && __instance.hookTargetSlot.Card != null)
        {
            __instance.hookTargetCard = __instance.hookTargetSlot.Card;
            __instance.hookTargetCard.Anim.SetMarkedForFishHook(marked: true);
        }
        return false;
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
}
