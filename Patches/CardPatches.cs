using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
internal static class CardPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.Anim();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.StatsLayer();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        CardAnimationController3D anim = __instance.Anim();
        if (anim == null)
        {
            return;
        }
        PlayableCard card = __instance as PlayableCard;
        if (card == null || card.Slot == null || Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            __instance.SetAnim(info.temple, info.HasTrait(Trait.Giant));
            return;
        }
        WizardCardAnimationController wizard = anim as WizardCardAnimationController;
        if (wizard != null && wizard.WizardPortrait != null && (__instance.Info == null || __instance.Info.name != info.name))
        {
            UnityEngine.Object.Destroy((anim as WizardCardAnimationController).WizardPortrait.gameObject);
        }
        __instance.SetAnim(info.temple, info.HasTrait(Trait.Giant));
        wizard = __instance.Anim() as WizardCardAnimationController;
        if (wizard != null && wizard.WizardPortrait == null)
        {
            WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(card.Slot);
            GameObject prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_" + info.name);
            if (prefab == null || portraitSlot.glitched)
            {
                prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
            }
            portraitSlot.InstantiateWizardPortrait(card, prefab);
            wizard.WizardPortrait.PlaySpawnAnimation(immediate: true);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.RenderCard))]
    private static void RenderCard(Card __instance)
    {
        RenderStatsLayer layer = __instance.StatsLayer;
        foreach (CardAnimationController3D anim in __instance.GetComponents<CardAnimationController3D>())
        {
            foreach (RenderStatsLayer layer2 in anim.cardRenderer.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true))
            {
                if (layer2.enabled && layer2 != layer)
                {
                    layer2.RenderCard(__instance.RenderInfo);
                }
            }
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.UnassignFromSlot))]
    private static void UnassignFromSlot(PlayableCard __instance)
    {
        if (Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            return;
        }
        if (__instance.OnBoard)
        {
            WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(__instance.Slot);
            if (portraitSlot.WizardPortrait != null)
            {
                portraitSlot.WizardPortrait.CleanUpAndDestroy();
            }
        }
    }
}
