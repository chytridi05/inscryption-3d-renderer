using GBC;
using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for selecting temple-specific prefabs when playable cards are spawned.
/// </summary>
[HarmonyPatch(typeof(CardSpawner))]
internal static class CardSpawnerPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(CardSpawner.SpawnPlayableCard))]
    private static void SpawnPlayableCard(CardInfo info)
    {
        if (!info.HasTrait(Trait.Giant))
        {
            CardAnimationController3D anim = Singleton<CardSpawner>.Instance.PlayableCardPrefab != null ? Singleton<CardSpawner>.Instance.PlayableCardPrefab.GetComponent<CardAnimationController3D>() : null;
            if (Singleton<CardSpawner>.Instance.PlayableCardPrefab != null && anim == null)
            {
                return;
            }
            if (info.temple == CardTemple.Nature && anim is not PaperCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.playableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard");
            }
            else if (info.temple == CardTemple.Undead && anim is not GravestoneCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.playableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora");
            }
            else if (info.temple == CardTemple.Tech && anim is not DiskCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.playableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3");
            }
            else if (info.temple == CardTemple.Wizard && anim is not WizardCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.playableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus");
            }
        }
        else
        {
            CardAnimationController3D anim = Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab != null ? Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab.GetComponent<CardAnimationController3D>() : null;
            if (Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab != null && anim == null)
            {
                return;
            }
            if (info.temple == CardTemple.Nature && anim is not PaperCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.giantPlayableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Giant");
            }
            else if (info.temple == CardTemple.Undead && anim is not GravestoneCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.giantPlayableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora");
            }
            else if (info.temple == CardTemple.Tech && anim is not DiskCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.giantPlayableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3");
            }
            else if (info.temple == CardTemple.Wizard && anim is not WizardCardAnimationController)
            {
                Singleton<CardSpawner>.Instance.giantPlayableCardPrefab = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus");
            }
        }
    }
}
