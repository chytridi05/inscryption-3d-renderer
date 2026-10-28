using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(PaperCardAnimationController))]
public static class PaperCardAnimationExtension
{
    public static bool OnAwake(this Card card, PaperCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return false;
        }
        Card prefab_part3 = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3").GetComponent<Card>();
        CardAbilityIcons abilityIcons = card.abilityIcons;
        abilityIcons.latchIcon = UnityEngine.Object.Instantiate(prefab_part3.abilityIcons.latchIcon);
        abilityIcons.latchIcon.transform.SetParentRel(abilityIcons.transform, prefab_part3.transform, card.transform);
        return true;
    }
}
