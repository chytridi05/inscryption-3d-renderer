using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(WizardCardAnimationController))]
public static class WizardCardAnimationExtension
{
    public static bool OnAwake(this Card card, WizardCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return false;
        }
        Card prefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<Card>();
        Card prefab_part3 = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3").GetComponent<Card>();
        CardAbilityIcons abilityIcons = card.abilityIcons;
        abilityIcons.latchIcon = UnityEngine.Object.Instantiate(prefab_part3.abilityIcons.latchIcon);
        abilityIcons.latchIcon.transform.SetParentRel(abilityIcons.transform, prefab_part3.transform, card.transform);
        PaperCardAnimationController paperCardAnim = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<PaperCardAnimationController>();
        Transform parent = anim.cardRenderer.transform.parent;
        anim.sacrificeMarker = UnityEngine.Object.Instantiate(paperCardAnim.sacrificeMarker);
        anim.sacrificeMarker.transform.SetParentRel(parent, prefab.transform, card.transform);
        anim.sacrificeHoveringMarker = UnityEngine.Object.Instantiate(paperCardAnim.sacrificeHoveringMarker);
        anim.sacrificeHoveringMarker.transform.SetParentRel(parent, prefab.transform, card.transform);
        return true;
    }
}
