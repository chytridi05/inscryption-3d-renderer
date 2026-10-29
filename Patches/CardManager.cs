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
        };
        for (int i = 0; i < 4; i++)
        {
            prefabs[i].SetActive(value: false);
            PlayableCard card = prefabs[i].GetComponent<PlayableCard>();
            Animator animator = card.AddAnimator();
            card.AddAudioKeyframeEvents();
            card.AddAnimationController<PaperCardAnimationController>();
            card.AddAnimationController<GravestoneCardAnimationController>();
            card.AddAnimationController<DiskCardAnimationController>();
            card.AddAnimationController<WizardCardAnimationController>();
        }
    }
    private static GameObject playableCard = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard"));
    private static GameObject playableCard_Grimora = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora"));
    private static GameObject playableCard_Magnificus = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus"));
    private static GameObject playableCard_Part3 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3"));
    private static T AddAnimationController<T>(this Card card) where T : CardAnimationController
    {
        T anim = card.GetComponent<T>();
        if (anim != null && anim is not WizardCardAnimationController)
        {
            return anim;
        }
        anim = card.gameObject.AddComponent<T>();
        if (anim is WizardCardAnimationController wizardCardAnim)
        {
            for (int i = 0; i < card.transform.childCount; i++)
            {
                UnityEngine.Object.Destroy(card.transform.GetChild(i).gameObject);
            }
            wizardCardAnim.cardRenderer = card.AddAnimationController<PaperCardAnimationController>().cardRenderer;
            PaperRenderStatsLayer paperStatsLayer = card.GetComponentInChildren<PaperRenderStatsLayer>(includeInactive: true);
            CanvasRenderStatsLayer canvasStatsLayer = paperStatsLayer.GetComponent<CanvasRenderStatsLayer>();
            if (canvasStatsLayer == null)
            {
                canvasStatsLayer = paperStatsLayer.gameObject.AddComponent<CanvasRenderStatsLayer>();
            }
            canvasStatsLayer.bendableCardRenderer = paperStatsLayer.bendableCardRenderer;
            return anim;
        }
        T tmp = UnityEngine.Object.Instantiate(GetAnimationController<T>());
        while (tmp.transform.childCount > 0)
        {
            Transform child = tmp.transform.GetChild(0);
            child.SetParent(card.transform, false);
        }
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(tmp), anim);
        UnityEngine.Object.Destroy(tmp.gameObject);
        card.Disable(anim);
        return anim;
    }
    private static Animator AddAnimator(this Card card)
    {
        Animator animator = card.GetComponent<Animator>();
        if (animator != null)
        {
            return animator;
        }
        animator = card.gameObject.AddComponent<Animator>();
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(playableCard.GetComponent<Animator>()), animator);
        if (card.GetComponent<DiskCardAnimationController>() != null)
        {
            animator.enabled = false;
        }
        return animator;
    }
    private static AudioKeyframeEvents AddAudioKeyframeEvents(this Card card)
    {
        AudioKeyframeEvents events = card.GetComponent<AudioKeyframeEvents>();
        if (events != null)
        {
            return events;
        }
        events = card.gameObject.AddComponent<AudioKeyframeEvents>();
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(playableCard.GetComponent<AudioKeyframeEvents>()), events);
        return events;
    }
    private static T GetAnimationController<T>() where T : CardAnimationController
    {
        if (typeof(T) == typeof(PaperCardAnimationController))
        {
            return playableCard.GetComponent<T>();
        }
        else if(typeof(T) == typeof(GravestoneCardAnimationController))
        {
            return playableCard_Grimora.GetComponent<T>();
        }
        else if(typeof(T) == typeof(WizardCardAnimationController))
        {
            return playableCard_Magnificus.GetComponent<T>();
        }
        return playableCard_Part3.GetComponent<T>();
    }
}
