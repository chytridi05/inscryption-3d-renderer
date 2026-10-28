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
    public static bool OnEnable(this Card card, PaperCardAnimationController anim)
    {
        if (anim == null)
        {
            return false;
        }
        for (int i = 0; i < card.transform.childCount; i++)
        {
            card.transform.GetChild(i).gameObject.SetActive(value: false);
        }
        Card prefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<Card>();
        for (int i = 0; i < prefab.transform.childCount; i++)
        {
            Transform original = prefab.transform.GetChild(i);
            Transform child = card.transform.Find(original.gameObject.name);
            if (child == null)
            {
                child = UnityEngine.Object.Instantiate(original, card.transform);
            }
            child.gameObject.SetActive(value: true);
        }
        card.abilityIcons = card.GetComponentInChildren<CardAbilityIcons>();
        card.statIcons = card.GetComponentInChildren<CardStatIcons>();
        card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
        card.GetComponent<Animator>()?.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
        Transform quad = card.transform.Find("Quad");
        Transform cardBase = quad.Find("CardBase");
        anim.cardRenderer = cardBase.GetComponent<MeshRenderer>();
        card.OnAwake(anim);
        return true;
    }
}
