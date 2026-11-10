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
    public CardAnimationController SetAnim(Type type, Action<CardAnimationController> action = null)
    {
        CardAnimationController anim = AddAnim(type);
        if (anim.enabled == true)
        {
            action?.Invoke(anim);
            return anim;
        }
        Renderer cardRenderer = Anim.cardRenderer;
        if (typeof(PaperCardAnimationController).IsAssignableFrom(Anim.GetType()))
        {
            GetComponent<Animator>().enabled = false;
            GetComponent<AudioKeyframeEvents>().enabled = false;
            if (typeof(GiantCardAnimationController).IsAssignableFrom(Anim.GetType()))
            {
                cardRenderer.transform.localPosition -= GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[1]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = false;
            }
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(Anim.GetType()))
        {
            GetComponent<Animator>().enabled = false;
            if (typeof(GiantGravestoneCardAnimationController).IsAssignableFrom(Anim.GetType()))
            {
                cardRenderer.transform.localPosition -= GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[1]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = false;
            }
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(Anim.GetType()))
        {
            RenderStatsLayer layer = GetComponentInChildren<DiskRenderStatsLayer>(true);
            for (int i = 0; i < layer.transform.childCount; i++)
            {
                Transform child = layer.transform.GetChild(i);
                if (DISK_SPECIFIC_RENDERERS.Contains(child.name))
                {
                    foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(true))
                    {
                        renderer.forceRenderingOff = true;
                    }
                }
            }
            if (typeof(GiantDiskCardAnimationController).IsAssignableFrom(Anim.GetType()))
            {
                cardRenderer.transform.localPosition -= GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[1]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = false;
            }
            if (SelectableCard != null)
            {
                SelectableCard.localRotationOffset = Vector3.zero;
            }
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(Anim.GetType()))
        {
            GetComponent<Animator>().enabled = false;
            GetComponent<AudioKeyframeEvents>().enabled = false;
            if (typeof(GiantWizardCardAnimationController).IsAssignableFrom(Anim.GetType()))
            {
                cardRenderer.transform.localPosition -= GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[1]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = false;
            }
            if ((Anim as WizardCardAnimationController).WizardPortrait != null)
            {
                Destroy((Anim as WizardCardAnimationController).WizardPortrait.gameObject);
            }
        }
        cardRenderer = anim.cardRenderer;
        if (typeof(PaperCardAnimationController).IsAssignableFrom(type))
        {
            Card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(true);
            Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>().enabled = true;
            if (typeof(GiantCardAnimationController).IsAssignableFrom(type))
            {
                cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[0]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = true;
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = cardRenderer.transform;
                for (int i = 0; i < transform.childCount; i++)
                {
                    if (SelectableCard.dustParticles != null)
                    {
                        break;
                    }
                    Transform child = transform.GetChild(i);
                    SelectableCard.dustParticles = child.GetComponent<ParticleSystem>();
                }
            }
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(type))
        {
            Card.abilityIcons = cardRenderer.transform.parent.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = null;
            Card.defaultCardback = null;
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/GravestoneCard/GravestoneCardAnim");
            GetComponent<Animator>().enabled = true;
            if (typeof(GiantGravestoneCardAnimationController).IsAssignableFrom(type))
            {
                cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[0]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = true;
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = anim.cardRenderer.transform.parent.parent;
                SelectableCard.dustParticles = null;
            }
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(type))
        {
            RenderStatsLayer layer = cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(true);
            for (int i = 0; i < layer.transform.childCount; i++)
            {
                Transform child = layer.transform.GetChild(i);
                if (DISK_SPECIFIC_RENDERERS.Contains(child.name))
                {
                    foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(true))
                    {
                        renderer.forceRenderingOff = false;
                    }
                }
            }
            Card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(true);
            Card.defaultCardback = null;
            if (typeof(GiantDiskCardAnimationController).IsAssignableFrom(type))
            {
                cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[0]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = true;
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = anim.cardRenderer.transform;
                SelectableCard.dustParticles = null;
            }
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(type))
        {
            Card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
            Card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
            Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>().enabled = true;
            if (typeof(GiantWizardCardAnimationController).IsAssignableFrom(type))
            {
                cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE[0]);
                GetComponent<TableAnimationKeyframeEvents>().enabled = true;
            }
            if (PlayableCard != null && PlayableCard.OnBoard && (Anim as WizardCardAnimationController).WizardPortrait == null)
            {
                WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(PlayableCard.Slot);
                GameObject prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_" + PlayableCard.Info.name);
                if (prefab == null || portraitSlot.glitched)
                {
                    prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
                }
                portraitSlot.InstantiateWizardPortrait(PlayableCard, prefab);
                portraitSlot.WizardPortrait.PlaySpawnAnimation(immediate: true);
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = anim.cardRenderer.transform;
                for (int i = 0; i < transform.childCount; i++)
                {
                    if (SelectableCard.dustParticles != null)
                    {
                        break;
                    }
                    Transform child = transform.GetChild(i);
                    SelectableCard.dustParticles = child.GetComponent<ParticleSystem>();
                }
            }
        }
        foreach (CardAnimationController item in anims)
        {
            item.enabled = false;
        }
        anim.enabled = true;
        action?.Invoke(anim);
        return anim;
    }
    public T AddAnim<T>(Action<T> action = null) where T : CardAnimationController3D => AddAnim(typeof(T), x => action?.Invoke(x as T)) as T;
    public CardAnimationController AddAnim(Type type, Action<CardAnimationController> action = null)
    {
        CardAnimationController anim = GetAnim(type);
        if (anim != null)
        {
            action?.Invoke(anim);
            return anim;
        }
        CardAnimationController @new = gameObject.AddComponent(type) as CardAnimationController;
        if (typeof(PaperCardAnimationController).IsAssignableFrom(type))
        {
            if (typeof(PaperCardAnimationController).Equals(type))
            {
                anim = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/" + Card.GetType()).GetComponent<CardAnimationController3D>());
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                if (GetComponent<Animator>() == null)
                {
                    gameObject.AddComponent<Animator>();
                }
                if (GetComponent<AudioKeyframeEvents>() == null)
                {
                    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim.GetComponent<AudioKeyframeEvents>()), gameObject.AddComponent<AudioKeyframeEvents>());
                }
                if (typeof(GiantCardAnimationController).IsAssignableFrom(type))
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
                anim = AddAnim<PaperCardAnimationController>();
            }
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(type))
        {
            if (typeof(GravestoneCardAnimationController).Equals(type))
            {
                anim = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/" + Card.GetType() + "_Grimora").GetComponent<CardAnimationController3D>());
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                if (GetComponent<Animator>() == null)
                {
                    gameObject.AddComponent<Animator>();
                }
                if (typeof(GiantGravestoneCardAnimationController).IsAssignableFrom(type))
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
                anim = AddAnim<GravestoneCardAnimationController>();
            }
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(type))
        {
            if (typeof(DiskCardAnimationController).Equals(type))
            {
                anim = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/" + Card.GetType() + "_Part3").GetComponent<CardAnimationController3D>());
                anim.GetComponentInChildren<DiskRenderStatsLayer>(true).conduitParent.GetComponent<DiskCardConduitIcon>().card = PlayableCard;
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                if (typeof(GiantDiskCardAnimationController).IsAssignableFrom(type))
                {
                    if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
                Destroy(anim.gameObject);
            }
            else
            {
                anim = AddAnim<DiskCardAnimationController>();
            }
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(type))
        {
            if (typeof(WizardCardAnimationController).Equals(type))
            {
                anim = AddAnim<PaperCardAnimationController>();
            }
            else
            {
                anim = AddAnim<WizardCardAnimationController>();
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
        action?.Invoke(anim);
        return @new;
    }
    public CardAnimationController GetAnim(Type type)
    {
        return anims.SingleOrDefault(x => x.GetType() == type);
    }
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3[] GIANT_RENDERER_SCALE = new Vector3[]
    {
        new(4.4f, 2.1f, 1f),
        new(1f / 4.4f, 1f / 2.1f, 1f),
    };
    private static readonly string[] DISK_SPECIFIC_RENDERERS = new[]
    {
        "Rails",
        "ScreenFront",
        "ScreenBack",
        "Bottom",
        "Top",
    };
}
