using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(CardSpawner))]
internal static class CardSpawnerPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(CardSpawner.SpawnPlayableCard))]
    private static bool SpawnPlayableCard(CardInfo info, ref PlayableCard __result)
    {
        GameObject playableCardPrefab = !info.HasTrait(Trait.Giant) ? Singleton<CardSpawner>.Instance.PlayableCardPrefab : Singleton<CardSpawner>.Instance.GiantPlayableCardPrefab;
        if (playableCardPrefab.GetComponent<CardAnimationController3D>() is not CardAnimationController3D anim)
        {
            return true;
        }
        if (info.temple == CardTemple.Nature && anim is not PaperCardAnimationController)
        {
            playableCardPrefab = !info.HasTrait(Trait.Giant) ? Resources.Load<GameObject>("Prefabs/Cards/PlayableCard") : Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Giant");
        }
        else if (info.temple == CardTemple.Undead && anim is not GravestoneCardAnimationController)
        {
            playableCardPrefab = !info.HasTrait(Trait.Giant) ? Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora") : null;
        }
        else if (info.temple == CardTemple.Tech && anim is not DiskCardAnimationController)
        {
            playableCardPrefab = !info.HasTrait(Trait.Giant) ? Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3") : null;
        }
        else if (info.temple == CardTemple.Wizard && anim is not WizardCardAnimationController)
        {
            playableCardPrefab = !info.HasTrait(Trait.Giant) ? Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus") : null;
        }
        GameObject gameObject = UnityEngine.Object.Instantiate(playableCardPrefab);
        __result = gameObject.GetComponent<PlayableCard>();
        __result.SetInfo(info);
        return false;
    }
}
