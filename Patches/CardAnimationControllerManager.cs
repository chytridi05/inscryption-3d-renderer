using UnityEngine;

namespace DiskCardGame.Patches;

public class CardAnimationControllerManager : ManagedBehaviour
{
    internal List<CardAnimationController> anims = new();
    private bool paperEffectsNeedRebind;
    private PaperRenderStatsLayer renderedPaperAbilityLayer;
    private PaperRenderStatsLayer borrowedAbilityLayer;
    private CardAbilityIcons borrowedAbilityIcons;
    private Transform borrowedAbilityModel;
    private bool borrowingMergeIcons;
    private bool borrowingTotemIcons;
    private bool abilityInteractionEnabled = true;
    private bool wizardCardHiddenBySlot;
    public Card Card => GetComponent<Card>();
    public PlayableCard PlayableCard => GetComponent<PlayableCard>();
    public SelectableCard SelectableCard => GetComponent<SelectableCard>();
    internal uint RenderBindingRevision { get; private set; }
    private readonly Dictionary<GameObject, uint> paperSurfaceRevisions = new();
    internal uint GetSurfaceRevision(RenderStatsLayer layer)
    {
        return layer is PaperRenderStatsLayer && paperSurfaceRevisions.TryGetValue(layer.gameObject, out uint revision) ? revision : 0;
    }
    private CardAnimationController activeAnim;
    private RenderStatsLayer activeLayer;
    private bool bindingSuspended;
    public CardAnimationController Anim => activeAnim;
    public RenderStatsLayer StatsLayer => FindStatsLayer(activeAnim);

    internal static CardAnimationControllerManager GetOrCreate(Card card, CardInfo info)
    {
        CardAnimationControllerManager manager = card.GetComponent<CardAnimationControllerManager>();
        if (manager != null)
        {
            return manager;
        }
        CardAnimationController anim = card.GetComponents<CardAnimationController>().FirstOrDefault(item => item.enabled);
        if (!CardModelSelection.TryResolve(info, card is PlayableCard, out _, out _)
            || anim == null || !CardModelSelection.IsKnownController(anim.GetType())
            || FindStatsLayer(anim) == null || !HasSupportedLayout(card))
        {
            return null;
        }
        return card.gameObject.AddComponent<CardAnimationControllerManager>();
    }

    internal bool TryGetMainRenderBinding(out CardAnimationController anim, out RenderStatsLayer layer)
    {
        anim = activeAnim;
        layer = null;
        if (bindingSuspended || anim == null || !anim.enabled)
        {
            return false;
        }
        layer = FindStatsLayer(anim);
        if (!ReferenceEquals(activeLayer, layer))
        {
            activeLayer = layer;
            InvalidateRenderBinding();
        }
        return layer != null && layer.enabled;
    }

    private static RenderStatsLayer FindStatsLayer(CardAnimationController anim)
    {
        if (anim == null || anim.cardRenderer == null)
        {
            return null;
        }

        Type type = anim switch
        {
            WizardCardAnimationController => typeof(CanvasRenderStatsLayer),
            DiskCardAnimationController => typeof(DiskRenderStatsLayer),
            GravestoneCardAnimationController => typeof(GravestoneRenderStatsLayer),
            PaperCardAnimationController => typeof(PaperRenderStatsLayer),
            _ => null
        };
        return type == null ? null : anim.GetComponentsInChildren<RenderStatsLayer>(true).FirstOrDefault(layer =>
            (layer.GetType() == type || type == typeof(PaperRenderStatsLayer) && layer.GetType() == typeof(RenderLiveStatsLayer))
            && layer.Renderer != null);
    }

    private static bool HasSupportedLayout(Card card)
    {
        if (card == null)
        {
            return false;
        }
        CardAnimationController[] controllers = card.GetComponentsInChildren<CardAnimationController>(true);
        RenderStatsLayer[] layers = card.GetComponentsInChildren<RenderStatsLayer>(true);
        return controllers.Count(anim => anim.enabled) == 1
            && !controllers.GroupBy(anim => anim.GetType()).Any(group => group.Count() > 1)
            && layers.Length <= 4
            && !layers.GroupBy(layer => layer.GetType()).Any(group => group.Count() > 1)
            && !layers.Where(layer => layer.enabled && layer.Renderer != null).GroupBy(layer => layer.Renderer).Any(group => group.Count() > 1);
    }

    private bool CanChangeBinding()
    {
        if (bindingSuspended)
        {
            return false;
        }
        if (!TryGetMainRenderBinding(out _, out _) || !HasSupportedLayout(Card))
        {
            bindingSuspended = true;
            ClearBorrowedAbilityIcons();
            InvalidateRenderBinding();
            return false;
        }
        return true;
    }

    private static bool IsNativePaperLayer(RenderStatsLayer layer)
    {
        Type type = layer.GetType();
        return type == typeof(PaperRenderStatsLayer) || type == typeof(CanvasRenderStatsLayer) || type == typeof(RenderLiveStatsLayer);
    }

    private bool CanEnableStatsLayer(RenderStatsLayer layer)
    {
        return layer != null && !GetComponentsInChildren<RenderStatsLayer>(true).Any(other =>
            other != layer && other.enabled && other.Renderer == layer.Renderer &&
            !(other.gameObject == layer.gameObject && IsNativePaperLayer(other) && IsNativePaperLayer(layer)));
    }
    internal bool flipped
    {
        get
        {
            CardAnimationController anim = Anim;
            if (anim is GravestoneCardAnimationController)
            {
                return false;
            }
            else if (anim is DiskCardAnimationController)
            {
                return (anim.cardRenderer.transform.localRotation * Vector3.right).y < 0f;
            }
            return anim.cardRenderer.transform.localRotation.z != 0f;
        }
        set
        {
            CardAnimationController anim = Anim;
            bool flipMesh = value && anim is not GravestoneCardAnimationController;
            foreach (CardAnimationController item in anims)
            {
                if (!item.enabled && item.cardRenderer != anim.cardRenderer)
                {
                    item.SetCardRendererFlipped(flipMesh);
                }
            }
        }
    }
    internal bool faceDown
    {
        get
        {
            return Anim.FaceDown;
        }
        set
        {
            foreach (CardAnimationController item in anims)
            {
                item.FaceDown = value;
            }
            if (renderedPaperAbilityLayer != null)
            {
                UpdateAnim(Anim);
            }
            ApplyBorrowedInteraction();
        }
    }
    internal float intendedRendererYPos
    {
        get
        {
            CardAnimationController3D anim = Anim as CardAnimationController3D ?? GetAnim<CardAnimationController3D>(true);
            return anim != null ? anim.intendedRendererYPos - GetGiantRendererYOffset(anim) : 0f;
        }
        set
        {
            foreach (CardAnimationController item in anims)
            {
                if (!item.enabled && item is CardAnimationController3D item2)
                {
                    item2.SetRendererYPos(value + GetGiantRendererYOffset(item2));
                }
            }
        }
    }
    private void Awake()
    {
        if (anims.Count != 0)
        {
            return;
        }
        anims.AddRange(GetComponents<CardAnimationController>().Where(item => CardModelSelection.IsKnownController(item.GetType())));
        activeAnim = anims.FirstOrDefault(item => item.enabled);
        activeLayer = FindStatsLayer(activeAnim);
    }
    public void SetInfo(CardInfo info)
    {
        Awake();
        if (!CanChangeBinding())
        {
            return;
        }
        CardAnimationController target = activeAnim;
        if (CardModelSelection.TryResolve(info, PlayableCard != null, out Type type, out _))
        {
            CardAnimationController prepared = AddAnim(type);
            if (CanEnableStatsLayer(FindStatsLayer(prepared)))
            {
                target = prepared;
            }
        }
        WizardBattlePortraitSlot portraitSlot = null;
        if (PlayableCard is PlayableCard playableCard && playableCard.OnBoard && playableCard.Slot.Card == playableCard)
        {
            portraitSlot = Singleton<WizardPortraitSlotManager>.Instance?.GetPortraitSlotForCardSlot(playableCard.Slot);
            if (Anim is WizardCardAnimationController anim && anim.WizardPortrait != null && (anim != target || Card.Info?.name != info.name || !WizardBattlePortraitSlotPatches.HasPortraitFor(portraitSlot, playableCard)))
            {
                if (portraitSlot != null && portraitSlot.WizardPortrait == anim.WizardPortrait)
                {
                    WizardBattlePortraitSlotPatches.ReleasePortrait(portraitSlot);
                }
                else
                {
                    WizardBattlePortraitSlotPatches.DestroyPortrait(anim.WizardPortrait);
                }
                anim.WizardPortrait = null;
            }
        }
        if (Anim is PaperCardAnimationController && StatsLayer is RenderLiveStatsLayer layer)
        {
            CardInfo prev = Card.Info;
            if (target is not PaperCardAnimationController || !info.appearanceBehaviour.Contains(layer.Giant ? CardAppearanceBehaviour.Appearance.GiantAnimatedPortrait : CardAppearanceBehaviour.Appearance.AnimatedPortrait) || prev?.AnimatedPortrait != info.AnimatedPortrait)
            {
                GameObject paperSurface = layer.gameObject;
                Renderer bendableRenderer = layer.bendableCardRenderer;
                bool bendable = layer.bendable;
                bool layerWasEnabled = layer.enabled;
                layer.enabled = false;
                layer.PreserveMaterialOnDestroy = true;
                foreach (SetMaterialTiling tiling in layer.GetComponentsInChildren<SetMaterialTiling>(true))
                {
                    if (tiling.MaterialIndex == 0)
                    {
                        tiling.AdjustOffset(Vector2.zero);
                    }
                }
                Type appearanceType = layer.Giant ? typeof(GiantAnimatedPortrait) : typeof(AnimatedPortrait);
                AnimatedPortrait appearance = GetComponents<AnimatedPortrait>().FirstOrDefault(item => item.GetType() == appearanceType);
                if (appearance != null)
                {
                    DestroyImmediate(appearance);
                }
                CardRenderInfo renderInfo = Card.RenderInfo;
                if (prev != null && renderInfo.prefabPortrait == prev.AnimatedPortrait)
                {
                    renderInfo.prefabPortrait = null;
                    renderInfo.hidePortrait = false;
                }
                if (layer.Giant)
                {
                    if (renderInfo.baseTextureOverride == ResourceBank.Get<Texture>("Art/Cards/card_empty_giant"))
                    {
                        renderInfo.baseTextureOverride = null;
                    }
                    if (renderInfo.defaultAbilitiesOffset == new Vector2(0f, -0.034f))
                    {
                        renderInfo.defaultAbilitiesOffset = Vector2.zero;
                    }
                }
                DestroyImmediate(layer);
                PaperRenderStatsLayer replacement = paperSurface.AddComponent<PaperRenderStatsLayer>();
                replacement.bendableCardRenderer = bendableRenderer;
                replacement.bendable = bendable;
                replacement.enabled = layerWasEnabled;
            }
        }
        ActivateAnim(target, x =>
        {
            if (portraitSlot != null && x is WizardCardAnimationController anim && anim.WizardPortrait == null && PlayableCard is PlayableCard card && !card.Dead)
            {
                WizardBattlePortraitSlotPatches.SpawnPortraitImmediately(portraitSlot, card, info);
            }
        });
    }
    public T SetAnim<T>(Action<T> action = null, bool includeDerivedTypes = false) where T : CardAnimationController3D => SetAnim(typeof(T), x => action?.Invoke(x as T), includeDerivedTypes) as T;
    public CardAnimationController SetAnim(Type type, Action<CardAnimationController> action = null, bool includeDerivedTypes = false)
    {
        return ActivateAnim(AddAnim(type, null, includeDerivedTypes), action);
    }

    private CardAnimationController ActivateAnim(CardAnimationController target, Action<CardAnimationController> action)
    {
        if (!CanEnableStatsLayer(FindStatsLayer(target)))
        {
            return activeAnim;
        }
        CardAnimationController @new = target;
        if (@new.enabled == true)
        {
            action?.Invoke(@new);
            return @new;
        }
        CardAnimationController anim = activeAnim;
        if (anim is DiskCardAnimationController anim3)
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
        }
        float intendedRendererYPos = this.intendedRendererYPos + GetGiantRendererYOffset(@new);
        Vector3 localPosition = anim != null ? anim.cardRenderer.transform.localPosition : Vector3.zero;
        if (anim is GiantCardAnimationController or GiantGravestoneCardAnimationController or GiantDiskCardAnimationController or GiantWizardCardAnimationController)
        {
            localPosition -= GIANT_RENDERER_POSITION;
        }
        @new.cardRenderer.transform.localPosition = localPosition;
        @new.cardRenderer.transform.localScale = Vector3.one;
        if (@new is PaperCardAnimationController new1)
        {
            PaperRenderStatsLayer layer = FindStatsLayer(@new) as PaperRenderStatsLayer;
            EnablePaperStatsLayer(layer);
            Card.abilityIcons = new1.cardRenderer.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = new1.cardRenderer.GetComponentInChildren<CardStatIcons>(true);
            Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>().enabled = true;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new1 is GiantCardAnimationController;
            if (new1 is GiantCardAnimationController)
            {
                new1.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new1.cardRenderer.transform.localScale = Vector3.Scale(new1.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
                GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card_Giant");
            }
            if (paperEffectsNeedRebind)
            {
                paperEffectsNeedRebind = false;
                Animator animator = GetComponent<Animator>();
                if (animator.isActiveAndEnabled)
                {
                    Transform model = new1.cardRenderer.transform;
                    Vector3 position = model.localPosition;
                    Quaternion rotation = model.localRotation;
                    Vector3 scale = model.localScale;
                    animator.Rebind();
                    model.localPosition = position;
                    model.localRotation = rotation;
                    model.localScale = scale;
                }
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new1.cardRenderer.transform;
                SelectableCard.localRotationOffset = Vector3.zero;
                for (int i = 0; i < transform.childCount && SelectableCard.dustParticles == null; i++)
                {
                    Transform child = transform.GetChild(i);
                    SelectableCard.dustParticles = child.GetComponent<ParticleSystem>();
                }
            }
        }
        else if (@new is GravestoneCardAnimationController new2)
        {
            new2.cardRenderer.transform.localScale = Vector3.Scale(new2.cardRenderer.transform.localScale, GRAVESTONE_RENDERER_SCALE);
            RenderStatsLayer layer = FindStatsLayer(@new);
            foreach (RenderStatsLayer item in GetComponentsInChildren<RenderStatsLayer>(true))
            {
                if (item.Renderer == layer.Renderer)
                {
                    item.enabled = item == layer;
                }
            }
            Card.abilityIcons = new2.cardRenderer.transform.parent.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = null;
            Card.defaultCardback = null;
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/GravestoneCard/GravestoneCardAnim");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>()?.enabled = false;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new2 is GiantGravestoneCardAnimationController;
            if (new2 is GiantGravestoneCardAnimationController)
            {
                new2.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new2.cardRenderer.transform.localScale = Vector3.Scale(new2.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new2.cardRenderer.transform.parent.parent;
                SelectableCard.localRotationOffset = Vector3.zero;
                if (!Config.UsingPaperDustParticles)
                {
                    SelectableCard.dustParticles = null;
                }
            }
        }
        else if (@new is DiskCardAnimationController new3)
        {
            new3.cardRenderer.transform.localScale = Vector3.Scale(new3.cardRenderer.transform.localScale, DISK_RENDERER_SCALE);
            RenderStatsLayer layer = FindStatsLayer(@new);
            foreach (RenderStatsLayer item in GetComponentsInChildren<RenderStatsLayer>(true))
            {
                if (item.Renderer == layer.Renderer)
                {
                    item.enabled = item == layer;
                }
            }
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
            Card.abilityIcons = new3.cardRenderer.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = new3.cardRenderer.GetComponentInChildren<CardStatIcons>(true);
            Card.defaultCardback = null;
            GetComponent<Animator>()?.enabled = false;
            GetComponent<AudioKeyframeEvents>()?.enabled = false;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new3 is GiantDiskCardAnimationController;
            if (new3 is GiantDiskCardAnimationController)
            {
                new3.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new3.cardRenderer.transform.localScale = Vector3.Scale(new3.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new3.cardRenderer.transform;
                SelectableCard.localRotationOffset = Vector3.down * 180f + Vector3.forward * 90f;
                if (!Config.UsingPaperDustParticles)
                {
                    SelectableCard.dustParticles = null;
                }
            }
        }
        else if (@new is WizardCardAnimationController new4)
        {
            PaperRenderStatsLayer layer = FindStatsLayer(@new) as PaperRenderStatsLayer;
            EnablePaperStatsLayer(layer);
            Card.abilityIcons = new4.cardRenderer.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = new4.cardRenderer.GetComponentInChildren<CardStatIcons>(true);
            Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>().enabled = true;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new4 is GiantWizardCardAnimationController;
            if (new4 is GiantWizardCardAnimationController)
            {
                new4.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new4.cardRenderer.transform.localScale = Vector3.Scale(new4.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
                GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card_Giant");
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new4.cardRenderer.transform;
                SelectableCard.localRotationOffset = Vector3.zero;
                for (int i = 0; i < transform.childCount && SelectableCard.dustParticles == null; i++)
                {
                    Transform child = transform.GetChild(i);
                    SelectableCard.dustParticles = child.GetComponent<ParticleSystem>();
                }
            }
        }
        if (activeAnim != null)
        {
            ClearBorrowedAbilityIcons();
            activeAnim.enabled = false;
        }
        activeAnim = @new;
        @new.enabled = true;
        activeLayer = FindStatsLayer(@new);
        InvalidateRenderBinding();
        renderedPaperAbilityLayer = null;
        UpdateAnim(@new);
        action += x =>
        {
            x.PlayFaceDownAnimation(x.FaceDown, true);
            if (x is CardAnimationController3D anim)
            {
                anim.SetRendererYPos(intendedRendererYPos);
                anim.cardRenderer.transform.localPosition = new(anim.cardRenderer.transform.localPosition.x, intendedRendererYPos, anim.cardRenderer.transform.localPosition.z);
            }
        };
        action.Invoke(@new);
        return @new;
    }
    public T AddAnim<T>(bool includeDerivedTypes = false, Action<T> action = null) where T : CardAnimationController3D => AddAnim(typeof(T), x => action?.Invoke(x as T), includeDerivedTypes) as T;
    public CardAnimationController AddAnim(Type type, Action<CardAnimationController> action = null, bool includeDerivedTypes = false)
    {
        if (!CardModelSelection.IsKnownController(type) || !CanChangeBinding())
        {
            return null;
        }
        CardAnimationController anim = GetAnim(type, includeDerivedTypes);
        if (anim != null)
        {
            action?.Invoke(anim);
            return anim;
        }
        if (!CanPrepareBranch(type))
        {
            return null;
        }
        CardAnimationController @new = gameObject.AddComponent(type) as CardAnimationController;
        @new.enabled = false;
        if (@new is PaperCardAnimationController new1)
        {
            if (anims.Exists(x => x is PaperCardAnimationController) || type != typeof(PaperCardAnimationController))
            {
                anim = anims.FirstOrDefault(x => x is PaperCardAnimationController) ?? AddAnim<PaperCardAnimationController>();
                if (@new is GiantCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else if (PlayableCard != null && GetAnim<WizardCardAnimationController>(true) is WizardCardAnimationController wizard)
            {
                PaperCardAnimationController source = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<PaperCardAnimationController>();
                new1.cardRenderer = wizard.cardRenderer;
                new1.sacrificeMarker = wizard.sacrificeMarker != null ? wizard.sacrificeMarker : GetOrAddPaperEffect(wizard.cardRenderer.transform, source.sacrificeMarker);
                new1.sacrificeHoveringMarker = wizard.sacrificeHoveringMarker != null ? wizard.sacrificeHoveringMarker : GetOrAddPaperEffect(wizard.cardRenderer.transform, source.sacrificeHoveringMarker);
                new1.damageMarks = GetOrAddPaperEffect(wizard.cardRenderer.transform, source.damageMarks);
                new1.damageParticles = GetOrAddPaperEffect(new1.damageMarks.transform, source.damageParticles);
                new1.deathParticles = GetOrAddPaperEffect(wizard.cardRenderer.transform, source.deathParticles);
                new1.dustParticles = GetOrAddPaperEffect(wizard.cardRenderer.transform, source.dustParticles);
                new1.bloodCostParticles = GetOrAddPaperEffect(wizard.cardRenderer.transform, source.bloodCostParticles);
                new1.fishHookMarker = GetOrAddPaperEffect(wizard.cardRenderer.transform, source.fishHookMarker);
                AddPaperStatsLayer<PaperRenderStatsLayer>(GetComponentInChildren<CanvasRenderStatsLayer>(true));
                paperEffectsNeedRebind = true;
            }
            else
            {
                anim = Instantiate(Resources.Load<GameObject>(PlayableCard == null ? "Prefabs/Cards/SelectableCard" : "Prefabs/Cards/PlayableCard").GetComponent<CardAnimationController>());
                anim.GetComponentsInChildren<PaperRenderStatsLayer>(true).FirstOrDefault(x => x is not CanvasRenderStatsLayer).enabled = false;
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
                Destroy(anim.gameObject);
            }
        }
        else if (@new is GravestoneCardAnimationController)
        {
            if (anims.Exists(x => x is GravestoneCardAnimationController) || type != typeof(GravestoneCardAnimationController))
            {
                anim = anims.FirstOrDefault(x => x is GravestoneCardAnimationController) ?? AddAnim<GravestoneCardAnimationController>();
                if (@new is GiantGravestoneCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else
            {
                anim = Instantiate(Resources.Load<GameObject>(PlayableCard == null ? "Prefabs/Cards/SelectableCard_Grimora" : "Prefabs/Cards/PlayableCard_Grimora").GetComponent<CardAnimationController>());
                anim.GetComponentInChildren<GravestoneRenderStatsLayer>(true).enabled = false;
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                if (GetComponent<Animator>() == null)
                {
                    gameObject.AddComponent<Animator>();
                }
                Destroy(anim.gameObject);
            }
        }
        else if (@new is DiskCardAnimationController)
        {
            if (anims.Exists(x => x is DiskCardAnimationController) || type != typeof(DiskCardAnimationController))
            {
                anim = anims.FirstOrDefault(x => x is DiskCardAnimationController) ?? AddAnim<DiskCardAnimationController>();
                if (@new is GiantDiskCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else
            {
                anim = Instantiate(Resources.Load<GameObject>(PlayableCard == null ? "Prefabs/Cards/SelectableCard_Part3" : "Prefabs/Cards/PlayableCard_Part3").GetComponent<CardAnimationController>());
                anim.GetComponentInChildren<DiskRenderStatsLayer>(true).enabled = false;
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                Destroy(anim.gameObject);
                DiskRenderStatsLayer layer = GetComponentInChildren<DiskRenderStatsLayer>(true);
                if (layer.conduitParent.TryGetComponent(out DiskCardConduitIcon conduitIcon))
                {
                    conduitIcon.card = PlayableCard;
                }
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
            }
        }
        else if (@new is WizardCardAnimationController)
        {
            if (anims.Exists(x => x is WizardCardAnimationController) || type != typeof(WizardCardAnimationController))
            {
                anim = anims.FirstOrDefault(x => x is WizardCardAnimationController) ?? AddAnim<WizardCardAnimationController>();
                if (@new is GiantWizardCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else
            {
                anim = AddAnim<PaperCardAnimationController>();
                if (GetComponentInChildren<CanvasRenderStatsLayer>(true) == null && anim.StatsLayer is PaperRenderStatsLayer layer)
                {
                    AddPaperStatsLayer<CanvasRenderStatsLayer>(layer);
                }
            }
        }
        if (anim != null)
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), @new);
        }
        anims.Add(@new);
        @new.enabled = false;
        UpdateAnim(Anim);
        if (@new.cardRenderer != Anim.cardRenderer)
        {
            @new.SetCardRendererFlipped(flipped);
        }
        @new.FaceDown = Anim.FaceDown;
        if (@new is CardAnimationController3D new2)
        {
            new2.SetRendererYPos(intendedRendererYPos + GetGiantRendererYOffset(@new));
        }
        action?.Invoke(@new);
        return @new;
    }
    private bool CanPrepareBranch(Type type)
    {
        if (GetComponentsInChildren<CardAnimationController>(true).Any(anim => anim.GetType() == type))
        {
            return false;
        }
        Type model = typeof(PaperCardAnimationController).IsAssignableFrom(type) ? typeof(PaperCardAnimationController)
            : typeof(WizardCardAnimationController).IsAssignableFrom(type) ? typeof(WizardCardAnimationController)
            : typeof(GravestoneCardAnimationController).IsAssignableFrom(type) ? typeof(GravestoneCardAnimationController)
            : typeof(DiskCardAnimationController);
        if (GetAnim(model, true) != null)
        {
            return true;
        }

        RenderStatsLayer[] layers = GetComponentsInChildren<RenderStatsLayer>(true);
        bool wizard = model == typeof(WizardCardAnimationController);
        bool paper = model == typeof(PaperCardAnimationController);
        bool needsPaper = paper || wizard && GetAnim<PaperCardAnimationController>(true) == null;
        Type layerType = wizard ? typeof(CanvasRenderStatsLayer) : paper ? typeof(PaperRenderStatsLayer)
            : model == typeof(GravestoneCardAnimationController) ? typeof(GravestoneRenderStatsLayer) : typeof(DiskRenderStatsLayer);
        int additionalLayers = wizard && needsPaper ? 2 : 1;
        if (layers.Length + additionalLayers > 4 || layers.Any(layer => layer.GetType() == layerType
            || needsPaper && (layer.GetType() == typeof(PaperRenderStatsLayer) || layer.GetType() == typeof(RenderLiveStatsLayer))))
        {
            return false;
        }
        if (wizard && GetAnim<PaperCardAnimationController>(true) != null)
        {
            return true;
        }

        GameObject prefab = CardModelSelection.GetBranchPrefab(wizard ? typeof(PaperCardAnimationController) : model, PlayableCard != null);
        return prefab != null && prefab.TryGetComponent(out CardAnimationController anim) && FindStatsLayer(anim) != null
            && (!paper || GetAnim<WizardCardAnimationController>(true) == null || GetComponentInChildren<CanvasRenderStatsLayer>(true) != null);
    }
    internal void ShowPaperAbilityLayer(PaperRenderStatsLayer layer)
    {
        CardAnimationController anim = Anim;
        if (layer.enabled && layer == borrowedAbilityLayer && layer != renderedPaperAbilityLayer && anim is (GravestoneCardAnimationController or DiskCardAnimationController))
        {
            renderedPaperAbilityLayer = layer;
            UpdateAnim(anim);
        }
    }
    internal bool UsesBorrowedPaperIcons => !bindingSuspended && activeAnim is (GravestoneCardAnimationController or DiskCardAnimationController);

    internal void SetBorrowedAbilityUsage(bool merge, bool totem)
    {
        if ((!merge && !totem) || !UsesBorrowedPaperIcons || !CanChangeBinding())
        {
            ClearBorrowedAbilityIcons();
            return;
        }
        if (borrowedAbilityLayer == null || !borrowedAbilityLayer.enabled || borrowedAbilityIcons == null)
        {
            ClearBorrowedAbilityIcons();
            CardAnimationController anim = GetAnim<PaperCardAnimationController>(true);
            PaperRenderStatsLayer layer = FindStatsLayer(anim) as PaperRenderStatsLayer;
            if (layer == null || !layer.enabled)
            {
                WizardCardAnimationController wizard = GetAnim<WizardCardAnimationController>(true);
                if (FindStatsLayer(wizard) is CanvasRenderStatsLayer { enabled: true } canvas)
                {
                    anim = wizard;
                    layer = canvas;
                }
                else if (layer == null)
                {
                    anim = AddAnim<PaperCardAnimationController>(true);
                    layer = FindStatsLayer(anim) as PaperRenderStatsLayer;
                }
            }
            CardAbilityIcons icons = layer != null ? anim.cardRenderer.GetComponentInChildren<CardAbilityIcons>(true) : null;
            if (icons == null || !CanEnableStatsLayer(layer))
            {
                return;
            }
            borrowedAbilityLayer = layer;
            borrowedAbilityIcons = icons;
            borrowedAbilityModel = anim.cardRenderer.transform;
            EnablePaperStatsLayer(layer);
            InvalidatePaperSurface(layer);
        }
        borrowingMergeIcons = merge;
        borrowingTotemIcons = totem;
        ApplyBorrowedInteraction();
    }

    internal bool TryGetBorrowedAbilityIcons(out PaperRenderStatsLayer layer, out CardAbilityIcons icons)
    {
        layer = borrowedAbilityLayer;
        icons = borrowedAbilityIcons;
        return UsesBorrowedPaperIcons && layer != null && layer.enabled && icons != null;
    }

    internal void SetBorrowedInteraction(CardAbilityIcons icons, bool enabled)
    {
        if (Card != null && icons == Card.AbilityIcons)
        {
            abilityInteractionEnabled = enabled;
            ApplyBorrowedInteraction();
        }
    }

    internal void ApplyBorrowedInteraction()
    {
        if (borrowedAbilityIcons != null)
        {
            bool enabled = activeAnim != null && !activeAnim.FaceDown && abilityInteractionEnabled;
            SetIconInteraction(borrowedAbilityIcons.mergeIcons, enabled && borrowingMergeIcons);
            SetIconInteraction(borrowedAbilityIcons.totemIcons, enabled && borrowingTotemIcons);
            SetIconInteraction(borrowedAbilityIcons.emissiveTotemIcons, enabled && borrowingTotemIcons);
        }
    }

    private static void SetIconInteraction(IEnumerable<AbilityIconInteractable> icons, bool enabled)
    {
        foreach (AbilityIconInteractable icon in icons ?? Array.Empty<AbilityIconInteractable>())
        {
            if (icon != null)
            {
                icon.SetEnabled(enabled && icon.AbilityAssigned);
            }
        }
    }

    private void ClearBorrowedAbilityIcons()
    {
        borrowingMergeIcons = false;
        borrowingTotemIcons = false;
        ApplyBorrowedInteraction();
        if (borrowedAbilityLayer != null)
        {
            InvalidatePaperSurface(borrowedAbilityLayer);
        }
        borrowedAbilityLayer = null;
        borrowedAbilityIcons = null;
        borrowedAbilityModel = null;
        if (renderedPaperAbilityLayer != null && activeAnim != null)
        {
            renderedPaperAbilityLayer = null;
            UpdateAnim(activeAnim);
        }
    }

    internal void EnablePaperStatsLayer(PaperRenderStatsLayer layer)
    {
        if (layer == null)
        {
            return;
        }
        bool changed = !layer.enabled;
        foreach (PaperRenderStatsLayer sibling in layer.GetComponents<PaperRenderStatsLayer>())
        {
            if (sibling != layer && sibling.enabled && IsNativePaperLayer(sibling))
            {
                sibling.enabled = false;
                changed = true;
            }
        }
        layer.enabled = true;
        if (changed)
        {
            InvalidatePaperSurface(layer);
        }
    }
    private void InvalidatePaperSurface(PaperRenderStatsLayer layer)
    {
        paperSurfaceRevisions[layer.gameObject] = GetSurfaceRevision(layer) + 1;
    }
    private void InvalidateRenderBinding()
    {
        RenderBindingRevision++;
    }
    internal void RenderAuxiliaryLayers(CardRenderInfo info)
    {
        if (CanChangeBinding())
        {
            foreach (RenderStatsLayer layer in anims.Select(FindStatsLayer).Distinct())
            {
                if (layer != null && layer.enabled && layer != activeLayer && layer.Renderer != activeLayer.Renderer)
                {
                    layer.RenderCard(info);
                }
            }
        }
    }
    internal bool OwnsRenderLayer(RenderStatsLayer layer)
    {
        return layer != null && anims.Any(anim => FindStatsLayer(anim) == layer);
    }
    public override void ManagedLateUpdate()
    {
        CardAnimationController anim = activeAnim;
        if (anim == null)
        {
            return;
        }
        if (renderedPaperAbilityLayer != null && borrowedAbilityModel != null && anim.cardRenderer != null)
        {
            FollowBorrowedAbilityModel(anim);
        }
        bool hideWizardCard = anim is WizardCardAnimationController wizard &&
            WizardBattlePortraitSlotPatches.HasVisibleSlotStats(PlayableCard, wizard, wizardCardHiddenBySlot);
        if (hideWizardCard != wizardCardHiddenBySlot)
        {
            wizardCardHiddenBySlot = hideWizardCard;
            UpdateAnim(anim);
        }
    }
    private void FollowBorrowedAbilityModel(CardAnimationController anim)
    {
        Vector3 position = transform.InverseTransformPoint(anim.cardRenderer.transform.position);
        if (anim is GravestoneCardAnimationController)
        {
            // The native tombstone pivot sits above the mesh and the paper overlay's anchor.
            position.y -= GRAVESTONE_PIVOT_HEIGHT;
        }
        position.z -= 0.01f;
        borrowedAbilityModel.position = transform.TransformPoint(position);
    }
    private void UpdateAnim(CardAnimationController anim)
    {
        bool hideWizardCard = wizardCardHiddenBySlot && anim is WizardCardAnimationController;
        foreach (CardAnimationController item in anims)
        {
            if (item is PaperCardAnimationController or WizardCardAnimationController)
            {
                bool forceRenderingOff = item.cardRenderer != anim.cardRenderer || hideWizardCard;
                item.cardRenderer.forceRenderingOff = forceRenderingOff;
                foreach (PaperRenderStatsLayer layer in item.cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(true))
                {
                    bool showIcons = forceRenderingOff && !hideWizardCard && !anim.FaceDown && renderedPaperAbilityLayer != null &&
                        renderedPaperAbilityLayer.enabled && renderedPaperAbilityLayer.gameObject == layer.gameObject;
                    if (showIcons && borrowedAbilityModel != null)
                    {
                        FollowBorrowedAbilityModel(anim);
                    }
                    layer.GetComponent<Renderer>().forceRenderingOff = forceRenderingOff && !showIcons;
                    if (layer.bendableCardRenderer != null)
                    {
                        Renderer bendable = layer.bendableCardRenderer;
                        bendable.forceRenderingOff = forceRenderingOff && !showIcons;
                        if (bendable.sharedMaterials.Length > 1)
                        {
                            MaterialPropertyBlock back = null;
                            if (showIcons)
                            {
                                back = new();
                                back.SetColor("_Color", Color.clear);
                            }
                            bendable.SetPropertyBlock(back, 1);
                        }
                    }
                }
            }
            else if (item is GravestoneCardAnimationController)
            {
                bool forceRenderingOff = item.cardRenderer != anim.cardRenderer;
                item.cardRenderer.forceRenderingOff = forceRenderingOff;
            }
        }
    }
    private static GameObject GetOrAddPaperEffect(Transform parent, GameObject source)
    {
        Transform existing = parent.Find(source.name);
        if (existing != null)
        {
            return existing.gameObject;
        }
        GameObject effect = Instantiate(source, parent, false);
        effect.name = source.name;
        return effect;
    }
    private static T GetOrAddPaperEffect<T>(Transform parent, T source) where T : Component
    {
        Transform existing = parent.Find(source.name);
        if (existing == null)
        {
            T effect = Instantiate(source, parent, false);
            effect.gameObject.name = source.name;
            return effect;
        }
        if (existing.TryGetComponent(out T compatible))
        {
            return compatible;
        }

        string fallbackName = source.name + "_3DRenderer";
        Transform fallback = parent.Find(fallbackName);
        if (fallback != null && fallback.TryGetComponent(out compatible))
        {
            return compatible;
        }
        T replacement = Instantiate(source, parent, false);
        replacement.gameObject.name = fallbackName;
        return replacement;
    }
    private static void AddPaperStatsLayer<T>(PaperRenderStatsLayer source, bool enabled = false) where T : PaperRenderStatsLayer
    {
        T layer = source.gameObject.AddComponent<T>();
        layer.bendableCardRenderer = source.bendableCardRenderer;
        layer.bendable = source.bendable;
        layer.enabled = enabled;
    }
    public T GetAnim<T>(bool includeDerivedTypes = false) where T : CardAnimationController3D => GetAnim(typeof(T), includeDerivedTypes) as T;
    public CardAnimationController GetAnim(Type type, bool includeDerivedTypes = false)
    {
        if (includeDerivedTypes)
        {
            return anims.FirstOrDefault(type.IsInstanceOfType);
        }
        return anims.SingleOrDefault(x => x.GetType() == type);
    }
    internal static float GetGiantRendererYOffset(CardAnimationController anim)
    {
        return anim is GiantCardAnimationController or GiantGravestoneCardAnimationController or GiantDiskCardAnimationController or GiantWizardCardAnimationController ? GIANT_RENDERER_POSITION.y : 0f;
    }
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3 GIANT_RENDERER_SCALE = new(4.4f, 2.1f, 1f);
    private const float GRAVESTONE_PIVOT_HEIGHT = 0.36f;
    private static readonly Vector3 GRAVESTONE_RENDERER_SCALE = new(0.635f, 0.6350002f, 0.2000001f);
    private static readonly Vector3 DISK_RENDERER_SCALE = new(0.5263159f, 0.8000001f, 1f);
    private static readonly string[] DISK_SPECIFIC_RENDERERS = new[]
    {
        "Rails",
        "ScreenFront",
        "ScreenBack",
        "Bottom",
        "Top",
    };
}
