using HarmonyLib;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardSpawner))]
internal static class CardSpawnerPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(CardSpawner.SpawnPlayableCard))]
    private static void SpawnPlayableCard(CardInfo info, ref PlayableCard __result)
    {
        CardAnimationController3D anim1 = Singleton<CardSpawner>.Instance.PlayableCardPrefab.GetComponent<CardAnimationController3D>();
        CardAnimationController3D anim2 = Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab.GetComponent<CardAnimationController3D>();
        if (anim1 != null && anim1.GetTemple() != info.temple)
        {
            Singleton<CardSpawner>.Instance.playableCardPrefab = CardExtensions.GetPrefab<PlayableCard>(info.temple, false).gameObject;
        }
        if (anim2 != null && anim2.GetTemple() != info.temple)
        {
            Singleton<CardSpawner>.Instance.giantPlayableCardPrefab = CardExtensions.GetPrefab<PlayableCard>(info.temple, true).gameObject;
        }
    }
}
