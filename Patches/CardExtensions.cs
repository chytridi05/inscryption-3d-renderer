using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension methods for constructing, selecting and managing 3d card models.
/// </summary>
[HarmonyPatch(typeof(Card))]
public static class CardExtensions
{
    /// <summary>
    /// Instantiate a 3d card animation controller component from its corresponding card prefab and disable it before invoking the callback.
    /// </summary>
    /// <typeparam name="T">The type of the 3d card animation controller.</typeparam>
    /// <param name="card">The card to instantiate the animation controller on.</param>
    /// <param name="action">The callback action to perform after initializing and disabling the animation controller.</param>
    /// <returns>The instantiated 3d card animation controller component.</returns>
    public static T Instantiate<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Instantiate(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Instantiate a 3d card animation controller component from its corresponding card prefab and disable it before invoking the callback.
    /// </summary>
    /// <param name="card">The card to instantiate the animation controller on.</param>
    /// <param name="type">The type of the 3d card animation controller.</param>
    /// <param name="action">The callback action to perform after initializing and disabling the animation controller.</param>
    /// <returns>The instantiated 3d card animation controller component.</returns>
    public static Component Instantiate(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.gameObject.AddComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        Component prefab = card.GetType().Prefab(type);
        prefab.gameObject.SetActive(value: false);
        Component comp = UnityEngine.Object.Instantiate(prefab);
        prefab.gameObject.SetActive(value: true);
        while (comp.transform.childCount > 0)
        {
            Transform child = comp.transform.GetChild(0);
            child.SetParent(anim.transform, false);
        }
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(comp.GetComponent<CardAnimationController3D>()), anim);
        UnityEngine.Object.Destroy(comp.gameObject);
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnInstantiated();
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnInstantiated();
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnInstantiated();
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnInstantiated();
        }
        anim.Disable();
        action?.Invoke(anim);
        return anim;
    }
    public static T Validate<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Validate(typeof(T), x => action?.Invoke(x as T)) as T;
    public static T Validate<T>(this CardAnimationController3D anim, Action<T> action = null) where T : CardAnimationController3D => anim.Card.Validate(action);
    public static Component Validate(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D comp = card.GetComponents<CardAnimationController3D>().FirstOrDefault(x => x.GetType() == type);
        if (comp != null)
        {
            action?.Invoke(comp);
            return comp;
        }
        if (typeof(PaperCardAnimationController).IsAssignableFrom(type))
        {
            comp = card.GetComponent<PaperCardAnimationController>();
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(type))
        {
            comp = card.GetComponent<GravestoneCardAnimationController>();
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(type))
        {
            comp = card.GetComponent<DiskCardAnimationController>();
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(type))
        {
            comp = card.GetComponent<WizardCardAnimationController>();
            if (card is SelectableCard)
            {
                comp ??= card.Validate<PaperCardAnimationController>();
            }
        }
        if (comp != null)
        {
            CardAnimationController3D anim = comp.Card.gameObject.AddComponent(type) as CardAnimationController3D;
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(comp), anim);
            anim.intendedRendererYPos = comp.intendedRendererYPos;
            if (anim is PaperCardAnimationController)
            {
                (anim as PaperCardAnimationController).OnInstantiated();
            }
            else if (anim is GravestoneCardAnimationController)
            {
                (anim as GravestoneCardAnimationController).OnInstantiated();
            }
            else if (anim is DiskCardAnimationController)
            {
                (anim as DiskCardAnimationController).OnInstantiated();
            }
            else if (anim is WizardCardAnimationController)
            {
                (anim as WizardCardAnimationController).OnInstantiated();
            }
            anim.Disable();
            action?.Invoke(anim);
            return anim;
        }
        return card.Instantiate(type, action);
    }
    /// <summary>
    /// Schedule a 3d card animation controller component and its subordinate objects for destruction.
    /// </summary>
    /// <typeparam name="T">The type of the 3d card animation controller.</typeparam>
    /// <param name="card">The card to destroy the animation controller on.</param>
    /// <param name="action">The callback action to perform after scheduling destruction of the animation controller.</param>
    /// <returns>The 3d card animation controller component scheduled for destruction, or null if no matching component exists.</returns>
    public static T Destroy<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Destroy(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Schedule a 3d card animation controller component and its subordinate objects for destruction.
    /// </summary>
    /// <param name="card">The card to destroy the animation controller on.</param>
    /// <param name="type">The type of the 3d card animation controller.</param>
    /// <param name="action">The callback action to perform after scheduling destruction of the animation controller.</param>
    /// <returns>The 3d card animation controller component scheduled for destruction, or null if no matching component exists.</returns>
    public static Component Destroy(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.GetComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        anim.Destroy(action);
        return anim;
    }
    /// <summary>
    /// Disable the 3d card animation controller and schedule it and its subordinate objects for destruction.
    /// </summary>
    /// <param name="anim">The 3d card animation controller component to destroy.</param>
    /// <param name="action">The callback action to perform after scheduling destruction of the animation controller.</param>
    public static void Destroy(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.Disable();
        UnityEngine.Object.Destroy(anim);
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnDestroyed();
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnDestroyed();
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnDestroyed();
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnDestroyed();
        }
        action?.Invoke(anim);
    }
    /// <summary>
    /// Enable a 3d card animation controller component and apply its card display settings.
    /// </summary>
    /// <typeparam name="T">The type of the 3d card animation controller.</typeparam>
    /// <param name="card">The card to enable the animation controller on.</param>
    /// <param name="action">The callback action to perform after enabling the animation controller.</param>
    /// <returns>The enabled 3d card animation controller component, or null if no matching component exists.</returns>
    public static T Enable<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Enable(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Enable a 3d card animation controller component and apply its card display settings.
    /// </summary>
    /// <param name="card">The card to enable the animation controller on.</param>
    /// <param name="type">The type of the 3d card animation controller.</param>
    /// <param name="action">The callback action to perform after enabling the animation controller.</param>
    /// <returns>The enabled 3d card animation controller component, or null if no matching component exists.</returns>
    public static Component Enable(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.GetComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        anim.Enable(action);
        return anim;
    }
    /// <summary>
    /// Enable the 3d card animation controller, show its temple-specific renderers and apply its card display settings.
    /// </summary>
    /// <param name="anim">The 3d card animation controller component to enable.</param>
    /// <param name="action">The callback action to perform after enabling the animation controller.</param>
    public static void Enable(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.enabled = true;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnEnabled();
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnEnabled();
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnEnabled();
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnEnabled();
        }
        action?.Invoke(anim);
    }
    /// <summary>
    /// Disable a 3d card animation controller component and hide its temple-specific renderers.
    /// </summary>
    /// <typeparam name="T">The type of the 3d card animation controller.</typeparam>
    /// <param name="card">The card to disable the animation controller on.</param>
    /// <param name="action">The callback action to perform after disabling the animation controller.</param>
    /// <returns>The disabled 3d card animation controller component, or null if no matching component exists.</returns>
    public static T Disable<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Disable(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Disable a 3d card animation controller component and hide its temple-specific renderers.
    /// </summary>
    /// <param name="card">The card to disable the animation controller on.</param>
    /// <param name="type">The type of the 3d card animation controller.</param>
    /// <param name="action">The callback action to perform after disabling the animation controller.</param>
    /// <returns>The disabled 3d card animation controller component, or null if no matching component exists.</returns>
    public static Component Disable(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.GetComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        anim.Disable(action);
        return anim;
    }
    /// <summary>
    /// Disable the 3d card animation controller and hide its temple-specific renderers.
    /// </summary>
    /// <param name="anim">The 3d card animation controller component to disable.</param>
    /// <param name="action">The callback action to perform after disabling the animation controller.</param>
    public static void Disable(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.enabled = false;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnDisabled();
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnDisabled();
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnDisabled();
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnDisabled();
        }
        action?.Invoke(anim);
    }
    /// <summary>
    /// Sync the card's displayed temple and giant state with its card info.
    /// </summary>
    /// <param name="card">The card whose displayed model should match its card info.</param>
    public static void SyncAnim(this Card card) => card.SetAnim(card.Info.temple, card.Info.HasTrait(Trait.Giant));
    /// <summary>
    /// Set the card's displayed temple and giant state, instantiating the required 3d card animation controller if it does not exist.
    /// </summary>
    /// <param name="card">The card whose displayed model should be set.</param>
    /// <param name="temple">The card temple to display.</param>
    /// <param name="giant">Whether to display the card as a giant card.</param>
    public static void SetAnim(this Card card, CardTemple temple, bool giant = false)
    {
        CardAnimationController3D anim = card.Anim();
        if (anim != null)
        {
            if (anim.Temple() == temple && anim.Giant() == giant)
            {
                return;
            }
            anim.Disable();
        }
        Action<CardAnimationController3D> action = x =>
        {
            if (x.FaceDown != anim.FaceDown)
            {
                x.PlayFaceDownAnimation(anim.FaceDown, true);
            }
            x.FaceDown = anim.FaceDown;
            x.intendedRendererYPos = anim.intendedRendererYPos - (x.Giant() ? 0.52f : 0f) + (anim.Giant() ? 0.52f : 0f);
        };
        switch (temple)
        {
            case CardTemple.Nature:
                anim = giant ? card.Validate<GiantCardAnimationController>(action) : card.Validate<PaperCardAnimationController>(action);
                break;
            case CardTemple.Undead:
                anim = giant ? card.Validate<GiantGravestoneCardAnimationController>(action) : card.Validate<GravestoneCardAnimationController>(action);
                break;
            case CardTemple.Tech:
                anim = giant ? card.Validate<GiantDiskCardAnimationController>(action) : card.Validate<DiskCardAnimationController>(action);
                break;
            case CardTemple.Wizard:
                anim = giant ? card.Validate<GiantWizardCardAnimationController>(action) : card.Validate<WizardCardAnimationController>(action);
                break;
        }
        anim.Enable();
    }
    /// <summary>
    /// Get the first enabled 3d card animation controller component on the card.
    /// </summary>
    /// <param name="card">The card to get the animation controller from.</param>
    /// <returns>The first enabled 3d card animation controller component, or null if none exists.</returns>
    public static CardAnimationController3D Anim(this Card card) => card.GetComponents<CardAnimationController3D>().FirstOrDefault(x => x.enabled);
    /// <summary>
    /// Get the 3d card animation controller matching the given card temple and giant state, including disabled components.
    /// </summary>
    /// <param name="card">The card to get the animation controller from.</param>
    /// <param name="temple">The card temple of the animation controller.</param>
    /// <param name="giant">Whether to get a giant animation controller.</param>
    /// <returns>The matching 3d card animation controller component, or null if none exists.</returns>
    public static CardAnimationController3D Anim(this Card card, CardTemple temple, bool giant = false)
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return giant ? card.GetComponent<GiantCardAnimationController>() : card.GetComponents<PaperCardAnimationController>().FirstOrDefault(x => x is not GiantCardAnimationController);
            case CardTemple.Undead:
                return giant ? card.GetComponent<GiantGravestoneCardAnimationController>() : card.GetComponents<GravestoneCardAnimationController>().FirstOrDefault(x => x is not GiantGravestoneCardAnimationController);
            case CardTemple.Tech:
                return giant ? card.GetComponent<GiantDiskCardAnimationController>() : card.GetComponents<DiskCardAnimationController>().FirstOrDefault(x => x is not GiantDiskCardAnimationController);
            case CardTemple.Wizard:
                return giant ? card.GetComponent<GiantWizardCardAnimationController>() : card.GetComponents<WizardCardAnimationController>().FirstOrDefault(x => x is not GiantWizardCardAnimationController);
        }
        return null;
    }
    /// <summary>
    /// Get the first enabled render stats layer among the card's children, including inactive game objects.
    /// </summary>
    /// <param name="card">The card to get the render stats layer from.</param>
    /// <returns>The first enabled render stats layer component, or null if none exists.</returns>
    public static RenderStatsLayer StatsLayer(this Card card)
    {
        Renderer cardRenderer = card.Anim().cardRenderer;
        switch (card.Anim().Temple())
        {
            case CardTemple.Nature:
                return cardRenderer.GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer);
            case CardTemple.Undead:
                return cardRenderer.GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
            case CardTemple.Tech:
                return cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
            case CardTemple.Wizard:
                return cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        }
        return null;
    }
    /// <summary>
    /// Get the card temple of the 3d card animation controller.
    /// </summary>
    /// <param name="anim">The 3d card animation controller component.</param>
    /// <returns>The card temple matching the animation controller type, or default if the type is not recognized.</returns>
    public static CardTemple Temple(this CardAnimationController3D anim) => anim.GetType().AnimTemple();
    public static CardTemple AnimTemple(this Type type)
    {
        if (typeof(PaperCardAnimationController).IsAssignableFrom(type))
        {
            return CardTemple.Nature;
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(type))
        {
            return CardTemple.Undead;
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(type))
        {
            return CardTemple.Tech;
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(type))
        {
            return CardTemple.Wizard;
        }
        return default;
    }
    public static CardTemple Temple(this RenderStatsLayer layer) => layer.GetType().StatsLayerTemple();
    public static CardTemple StatsLayerTemple(this Type type)
    {
        if (typeof(CanvasRenderStatsLayer).IsAssignableFrom(type))
        {
            return CardTemple.Wizard;
        }
        else if (typeof(PaperRenderStatsLayer).IsAssignableFrom(type))
        {
            return CardTemple.Nature;
        }
        else if (typeof(GravestoneRenderStatsLayer).IsAssignableFrom(type))
        {
            return CardTemple.Undead;
        }
        else if (typeof(DiskRenderStatsLayer).IsAssignableFrom(type))
        {
            return CardTemple.Tech;
        }
        return default;
    }
    /// <summary>
    /// Get whether the 3d card animation controller is a giant animation controller.
    /// </summary>
    /// <param name="anim">The 3d card animation controller component.</param>
    /// <returns>Whether the animation controller type is a supported giant animation controller type.</returns>
    public static bool Giant(this CardAnimationController3D anim) => anim.GetType().Giant();
    public static bool Giant(this Type type) => typeof(GiantCardAnimationController).IsAssignableFrom(type) || typeof(GiantGravestoneCardAnimationController).IsAssignableFrom(type) || typeof(GiantDiskCardAnimationController).IsAssignableFrom(type) || typeof(GiantWizardCardAnimationController).IsAssignableFrom(type);
    public static T Prefab<T>(CardTemple temple) where T : Card
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return Prefab<T, PaperCardAnimationController>();
            case CardTemple.Undead:
                return Prefab<T, GravestoneCardAnimationController>();
            case CardTemple.Tech:
                return Prefab<T, DiskCardAnimationController>();
            case CardTemple.Wizard:
                return Prefab<T, WizardCardAnimationController>();
        }
        return default;
    }
    public static T Prefab<T, U>() where T : Card where U : CardAnimationController3D => Prefab(typeof(T), typeof(U)) as T;
    public static Component Prefab(this Type cardType, Type animType)
    {
        string path = "Prefabs/Cards/" + cardType.Name;
        if (typeof(GravestoneCardAnimationController).IsAssignableFrom(animType))
        {
            path += "_Grimora";
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(animType))
        {
            path += "_Part3";
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(animType) && typeof(PlayableCard).IsAssignableFrom(cardType))
        {
            path += "_Magnificus";
        }
        return Resources.Load<GameObject>(path).GetComponent(cardType);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.Anim();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.StatsLayer();
    }
    [HarmonyPrefix, HarmonyPatch(nameof(Card.SetInfo))]
    private static void SetInfo(Card __instance, CardInfo info)
    {
        CardAnimationController3D anim = __instance.Anim();
        if (anim == null)
        {
            return;
        }
        PlayableCard card = __instance as PlayableCard;
        if (card == null || card.Slot == null || Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            __instance.SetAnim(info.temple, info.HasTrait(Trait.Giant));
            return;
        }
        WizardCardAnimationController wizard = anim as WizardCardAnimationController;
        if (wizard != null && wizard.WizardPortrait != null && (__instance.Info == null || __instance.Info.name != info.name))
        {
            UnityEngine.Object.Destroy((anim as WizardCardAnimationController).WizardPortrait.gameObject);
        }
        __instance.SetAnim(info.temple, info.HasTrait(Trait.Giant));
        wizard = __instance.Anim() as WizardCardAnimationController;
        if (wizard != null && wizard.WizardPortrait == null)
        {
            WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(card.Slot);
            GameObject prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_" + info.name);
            if (prefab == null || portraitSlot.glitched)
            {
                prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
            }
            portraitSlot.InstantiateWizardPortrait(card, prefab);
            (anim as WizardCardAnimationController).WizardPortrait.PlaySpawnAnimation(immediate: true);
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.UnassignFromSlot))]
    private static void UnassignFromSlot(PlayableCard __instance)
    {
        if (Singleton<WizardPortraitSlotManager>.Instance == null)
        {
            return;
        }
        if (__instance.OnBoard)
        {
            WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(__instance.Slot);
            if (portraitSlot.WizardPortrait != null)
            {
                portraitSlot.WizardPortrait.CleanUpAndDestroy();
            }
        }
    }
}
