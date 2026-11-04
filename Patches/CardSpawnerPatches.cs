using HarmonyLib;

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
            if (Singleton<CardSpawner>.Instance.PlayableCardPrefab != null)
            {
                CardAnimationController3D anim = Singleton<CardSpawner>.Instance.PlayableCardPrefab.GetComponent<CardAnimationController3D>();
                if (anim == null || anim.GetTemple() == info.temple)
                {
                    return;
                }
            }
            Singleton<CardSpawner>.Instance.playableCardPrefab = CardExtensions.GetPrefab<PlayableCard>(info.temple, false).gameObject;
        }
        else
        {
            if (Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab != null)
            {
                CardAnimationController3D anim = Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab.GetComponent<CardAnimationController3D>();
                if (anim == null || anim.GetTemple() == info.temple)
                {
                    return;
                }
            }
            Singleton<CardSpawner>.Instance.giantPlayableCardPrefab = CardExtensions.GetPrefab<PlayableCard>(info.temple, true).gameObject;
        }
    }
}
