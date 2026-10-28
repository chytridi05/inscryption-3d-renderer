using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardPatches
{
    public static void SetPrefabTemple(this Card card, CardTemple temple)
    {
        foreach (CardAnimationController3D anim in card.GetComponents<CardAnimationController3D>())
        {
            anim.enabled = false;
        }
        switch (temple)
        {
            case CardTemple.Nature:
                PaperCardAnimationController paperCardAnim = card.GetComponent<PaperCardAnimationController>();
                paperCardAnim.enabled = true;
                card.OnEnable(paperCardAnim);
                break;
            case CardTemple.Undead:
                GravestoneCardAnimationController gravestoneCardAnim = card.GetComponent<GravestoneCardAnimationController>();
                gravestoneCardAnim.enabled = true;
                card.OnEnable(gravestoneCardAnim);
                break;
            case CardTemple.Tech:
                DiskCardAnimationController diskCardAnim = card.GetComponent<DiskCardAnimationController>();
                diskCardAnim.enabled = true;
                card.OnEnable(diskCardAnim);
                break;
            case CardTemple.Wizard:
                WizardCardAnimationController wizardCardAnim = card.GetComponent<WizardCardAnimationController>();
                wizardCardAnim.enabled = true;
                card.OnEnable(wizardCardAnim);
                break;
        }
    }
    public static CardTemple GetPrefabTemple(this Card card)
    {
        CardAnimationController3D anim = card.GetComponents<CardAnimationController3D>().FirstOrDefault(static x => x.enabled = true);
        if (anim is PaperCardAnimationController)
        {
            return CardTemple.Nature;
        }
        else if (anim is GravestoneCardAnimationController)
        {
            return CardTemple.Undead;
        }
        else if (anim is DiskCardAnimationController)
        {
            return CardTemple.Tech;
        }
        else if (anim is WizardCardAnimationController)
        {
            return CardTemple.Wizard;
        }
        return CardTemple.NUM_TEMPLES;
    }
    public static void SetParentRel(this Transform transform, Transform parent, Transform originalRoot, Transform newRoot)
    {
        transform.SetParent(originalRoot, true);
        transform.SetParent(newRoot, false);
        transform.SetParent(parent, true);
    }
}
