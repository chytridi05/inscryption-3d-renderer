using UnityEngine;

namespace DiskCardGame.Patches;

public class CardAnimationControllerManager : ManagedBehaviour
{
    public List<CardAnimationController> anims = new();
    public Card Card => GetComponent<Card>();
    public PlayableCard PlayableCard => GetComponent<PlayableCard>();
    public SelectableCard SelectableCard => GetComponent<SelectableCard>();
    public CardAnimationController Anim => anims.Single(x => x.enabled);
    public RenderStatsLayer StatsLayer
    {
        get
        {
            CardAnimationController anim = Anim;
            if (anim is PaperCardAnimationController)
            {
                return GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer);
            }
            else if (anim is GravestoneCardAnimationController)
            {
                return GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
            }
            else if (anim is DiskCardAnimationController)
            {
                return GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
            }
            else if (anim is WizardCardAnimationController)
            {
                return GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
            }
            return null;
        }
    }
    private void Awake()
    {
        CardAnimationController anim = GetComponent<CardAnimationController>();
        if (anim == null)
        {
            return;
        }
        if (anim is WizardCardAnimationController)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                Destroy(child.gameObject);
            }
            Destroy(anim);
            anim = AddAnim<WizardCardAnimationController>();
        }
        anims.Add(anim);
    }
    public T SetAnim<T>(Action<T> action = null) where T : CardAnimationController3D => SetAnim(typeof(T), x => action?.Invoke(x as T)) as T;
    public CardAnimationController SetAnim(Type type, Action<CardAnimationController> _ = null)
    {
        CardAnimationController anim = AddAnim(type);
        if (anim.enabled == true)
        {
            return anim;
        }
        foreach (CardAnimationController item in anims)
        {
            item.enabled = false;
        }
        anim.enabled = true;
        if (type == typeof(PaperCardAnimationController))
        {
            // TODO
        }
        else if (type == typeof(GravestoneCardAnimationController))
        {
            // TODO
        }
        else if (type == typeof(DiskCardAnimationController))
        {
            // TODO
        }
        else if (type == typeof(WizardCardAnimationController))
        {
            // TODO
        }
        return anim;
    }
    public T AddAnim<T>(Action<T> action = null) where T : CardAnimationController3D => AddAnim(typeof(T), x => action?.Invoke(x as T)) as T;
    public CardAnimationController AddAnim(Type type, Action<CardAnimationController> _ = null)
    {
        CardAnimationController anim = GetAnim(type);
        if (anim != null)
        {
            return anim;
        }
        CardAnimationController @new = gameObject.AddComponent(type) as CardAnimationController;
        if (typeof(PaperCardAnimationController).IsAssignableFrom(type))
        {
            if (type == typeof(PaperCardAnimationController))
            {
                anim = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/" + Card.GetType()).GetComponent<CardAnimationController3D>());
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), @new);
                (@new as CardAnimationController3D).intendedRendererYPos = (anim as CardAnimationController3D).intendedRendererYPos;
                if (GetComponent<Animator>() == null)
                {
                    gameObject.AddComponent<Animator>();
                }
                if (GetComponent<AudioKeyframeEvents>() == null)
                {
                    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim.GetComponent<AudioKeyframeEvents>()), gameObject.AddComponent<AudioKeyframeEvents>());
                }
                if (@new is GiantCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
                Destroy(anim.gameObject);
            }
            else
            {
                anim = AddAnim(typeof(PaperCardAnimationController));
            }
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(type))
        {
            if (type == typeof(GravestoneCardAnimationController))
            {
                // TODO
            }
            else
            {
                anim = AddAnim(typeof(GravestoneCardAnimationController));
            }
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(type))
        {
            if (type == typeof(DiskCardAnimationController))
            {
                // TODO
            }
            else
            {
                anim = AddAnim(typeof(DiskCardAnimationController));
            }
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(type))
        {
            if (type == typeof(WizardCardAnimationController))
            {
                // TODO
            }
            else
            {
                anim = AddAnim(typeof(WizardCardAnimationController));
            }
        }
        if (anim != null)
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), @new);
            (@new as CardAnimationController3D).intendedRendererYPos = (anim as CardAnimationController3D).intendedRendererYPos;
        }
        bool flag = @new.enabled = false;
        foreach (CardAnimationController item in anims)
        {
            if (!item.enabled)
            {
                continue;
            }
            if (flag)
            {
                item.enabled = false;
            }
            else
            {
                flag = true;
            }
        }
        if (!flag)
        {
            @new.enabled = true;
        }
        anims.Add(@new);
        return @new;
    }
    public CardAnimationController GetAnim(Type type)
    {
        return anims.SingleOrDefault(x => x.GetType() == type);
    }
}
