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
        instances = prefabs.Select(x => UnityEngine.Object.Instantiate(x)).ToArray();
        foreach (GameObject obj in instances)
        {
            obj.SetActive(value: false);
        }
        for (int i = 0; i < 4; i++)
        {
            prefabs[i].SetActive(value: false);
            PlayableCard card = prefabs[i].GetComponent<PlayableCard>();
            CardTemple temple = card.GetCurrentTemple();
            if (temple == CardTemple.Wizard)
            {
                UnityEngine.Object.Destroy(card.GetComponent<WizardCardAnimationController>());
                for (int j = 0; j < card.transform.childCount; j++)
                {
                    UnityEngine.Object.Destroy(card.transform.GetChild(j).gameObject);
                }
            }
            card.AddAnimator();
            card.AddAudioKeyframeEvents();
            card.AddAnimationController<PaperCardAnimationController>();
            card.AddAnimationController<GravestoneCardAnimationController>();
            card.AddAnimationController<DiskCardAnimationController>();
            card.AddAnimationController<WizardCardAnimationController>();
            card.RecoverConduitReference();
            card.DisableAll();
            card.Enable(card.GetComponents<CardAnimationController3D>().First(x => x.GetCurrentTemple() == temple));
            prefabs[i].SetActive(value: true);
        }
        foreach (GameObject obj in instances)
        {
            UnityEngine.Object.Destroy(obj);
        }
    }
    private static GameObject[] instances;
    private static T AddAnimationController<T>(this Card card) where T : CardAnimationController
    {
        T anim = card.GetComponent<T>();
        if (anim != null)
        {
            return anim;
        }
        anim = card.gameObject.AddComponent<T>();
        if (anim is WizardCardAnimationController wizardCardAnim)
        {
            wizardCardAnim.cardRenderer = card.AddAnimationController<PaperCardAnimationController>().cardRenderer;
            PaperRenderStatsLayer paperStatsLayer = wizardCardAnim.cardRenderer.GetComponentInChildren<PaperRenderStatsLayer>(includeInactive: true);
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
        animator.runtimeAnimatorController = instances[0].GetComponent<Animator>().runtimeAnimatorController;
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
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(instances[0].GetComponent<AudioKeyframeEvents>()), events);
        return events;
    }
    private static void RecoverConduitReference(this PlayableCard card)
    {
        DiskCardAnimationController anim = card.AddAnimationController<DiskCardAnimationController>();
        anim.cardRenderer.GetComponent<DiskRenderStatsLayer>().conduitParent.GetComponent<DiskCardConduitIcon>().card = card;
    }
    private static T GetAnimationController<T>() where T : CardAnimationController
    {
        if (typeof(T) == typeof(PaperCardAnimationController))
        {
            return instances[0].GetComponent<T>();
        }
        else if(typeof(T) == typeof(GravestoneCardAnimationController))
        {
            return instances[1].GetComponent<T>();
        }
        else if(typeof(T) == typeof(WizardCardAnimationController))
        {
            return instances[2].GetComponent<T>();
        }
        return instances[3].GetComponent<T>();
    }
}
