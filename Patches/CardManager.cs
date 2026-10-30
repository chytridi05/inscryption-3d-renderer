using UnityEngine;

namespace DiskCardGame.Patches;

public static class CardManager
{
    public static void OnAwake()
    {
        GameObject[] prefabs = new[]
        {
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard"),
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora"),
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus"),
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3"),
            Resources.Load<GameObject>("Prefabs/Cards/SelectableCard"),
            Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Grimora"),
            Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Part3"),
        };
        original = prefabs.Select(x => UnityEngine.Object.Instantiate(x)).ToArray();
        for (int i = 0; i < 4; i++)
        {
            PlayableCard card = prefabs[i].GetComponent<PlayableCard>();
            card.OnAwake(card.GetComponent<PaperCardAnimationController>(), original[0]);
            card.OnAwake(card.GetComponent<GravestoneCardAnimationController>(), original[1]);
            card.OnAwake(card.GetComponent<DiskCardAnimationController>(), original[3]);
            card.OnAwake(card.GetComponent<WizardCardAnimationController>());
        }
        foreach (GameObject obj in original)
        {
            UnityEngine.Object.Destroy(obj);
        }
    }
    private static GameObject[] original;
}
