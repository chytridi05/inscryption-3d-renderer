using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(DiskCardAnimationController))]
public static class DiskCardAnimationExtension
{
    public static bool OnAwake(this Card card, DiskCardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return false;
        }
        Card prefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<Card>();
        CardAbilityIcons abilityIcons = card.abilityIcons;
        foreach (AbilityIconInteractable abilityIcon in prefab.abilityIcons.mergeIcons)
        {
            AbilityIconInteractable icon = UnityEngine.Object.Instantiate(abilityIcon);
            icon.transform.SetParentRel(abilityIcons.transform, prefab.transform, card.transform);
            abilityIcons.mergeIcons.Add(icon);
        }
        foreach (AbilityIconInteractable abilityIcon in prefab.abilityIcons.totemIcons)
        {
            AbilityIconInteractable icon = UnityEngine.Object.Instantiate(abilityIcon);
            icon.transform.SetParentRel(abilityIcons.transform, prefab.transform, card.transform);
            abilityIcons.totemIcons.Add(icon);
        }
        foreach (AbilityIconInteractable abilityIcon in prefab.abilityIcons.emissiveTotemIcons)
        {
            AbilityIconInteractable icon = UnityEngine.Object.Instantiate(abilityIcon);
            icon.transform.SetParentRel(abilityIcons.transform, prefab.transform, card.transform);
            abilityIcons.totemIcons.Add(icon);
        }
        abilityIcons.boonIcon = UnityEngine.Object.Instantiate(prefab.abilityIcons.boonIcon);
        abilityIcons.boonIcon.transform.SetParentRel(abilityIcons.transform, prefab.transform, card.transform);
        abilityIcons.emissiveIconMat = prefab.abilityIcons.emissiveIconMat;
        abilityIcons.totemIconMat = prefab.abilityIcons.totemIconMat;
        PaperCardAnimationController paperCardAnim = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<PaperCardAnimationController>();
        Transform parent = anim.cardRenderer.transform.parent;
        anim.sacrificeMarker = UnityEngine.Object.Instantiate(paperCardAnim.sacrificeMarker);
        anim.sacrificeMarker.transform.SetParentRel(parent, prefab.transform, card.transform);
        anim.sacrificeHoveringMarker = UnityEngine.Object.Instantiate(paperCardAnim.sacrificeHoveringMarker);
        anim.sacrificeHoveringMarker.transform.SetParentRel(parent, prefab.transform, card.transform);
        return true;
    }
}
