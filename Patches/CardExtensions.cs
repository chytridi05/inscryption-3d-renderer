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
        float intendedRendererYPos = 0f;
        if (card.Anim() != null)
        {
            intendedRendererYPos = card.Anim().intendedRendererYPos;
        }
        CardAnimationController3D anim = card.gameObject.AddComponent(type) as CardAnimationController3D;
        anim.intendedRendererYPos = intendedRendererYPos;
        if (anim == null)
        {
            return null;
        }
        anim.Instantiate(action);
        return anim;
    }
    /// <summary>
    /// Instantiate subordinate game objects and components for the 3d card animation controller, then disable it before invoking the callback.
    /// </summary>
    /// <param name="anim">The 3d card animation controller whose subordinate objects should be initialized.</param>
    /// <param name="action">The callback action to perform after initializing and disabling the animation controller.</param>
    public static void Instantiate(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        if (anim is not CardAnimationController3D)
        {
            return;
        }
        Component comp = GetPrefab(anim.Card.GetType(), anim.GetType());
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
    }
    public static T Validate<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Validate(typeof(T), x => action?.Invoke(x as T)) as T;
    public static Component Validate(this Card card, Type type, Action<Component> action = null)
    {
        if (card.GetComponent(type) != null)
        {
            return card.GetComponent(type);
        }
        if (typeof(PaperCardAnimationController).IsAssignableFrom(type))
        {
            CardAnimationController3D anim = card.GetComponent<PaperCardAnimationController>();
            if (anim != null)
            {
                CardAnimationController3D comp = anim.Card.gameObject.AddComponent(type) as CardAnimationController3D;
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), comp);
                comp.intendedRendererYPos = anim.intendedRendererYPos;
                return comp;
            }
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(type))
        {
            CardAnimationController3D anim = card.GetComponent<GravestoneCardAnimationController>();
            if (anim != null)
            {
                CardAnimationController3D comp = anim.Card.gameObject.AddComponent(type) as CardAnimationController3D;
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), comp);
                comp.intendedRendererYPos = anim.intendedRendererYPos;
                return comp;
            }
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(type))
        {
            CardAnimationController3D anim = card.GetComponent<DiskCardAnimationController>();
            if (anim != null)
            {
                CardAnimationController3D comp = anim.Card.gameObject.AddComponent(type) as CardAnimationController3D;
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), comp);
                comp.intendedRendererYPos = anim.intendedRendererYPos;
                return comp;
            }
        }
        else if (typeof(WizardCardAnimationController).IsAssignableFrom(type))
        {
            CardAnimationController3D anim = card.GetComponent<PaperCardAnimationController>();
            if (anim != null)
            {
                CardAnimationController3D comp = anim.Card.gameObject.AddComponent(type) as CardAnimationController3D;
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), comp);
                comp.intendedRendererYPos = anim.intendedRendererYPos;
                return comp;
            }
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
        if (anim is not CardAnimationController3D)
        {
            return;
        }
        anim.Disable();
        UnityEngine.Object.Destroy(anim);
        Transform transform = anim.cardRenderer.transform;
        while (transform.parent != anim.transform)
        {
            transform = transform.parent;
        }
        transform.SetParent(null);
        UnityEngine.Object.Destroy(transform.gameObject);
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
        if (anim is not CardAnimationController3D)
        {
            return;
        }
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
        if (anim is not CardAnimationController3D)
        {
            return;
        }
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
        if (anim != null && (anim.GetTemple() != temple || anim.IsGiant() != giant))
        {
            anim.Disable();
        }
        switch (temple)
        {
            case CardTemple.Nature:
                anim = giant ? card.Validate<GiantCardAnimationController>() : card.Validate<PaperCardAnimationController>();
                break;
            case CardTemple.Undead:
                anim = giant ? card.Validate<GiantGravestoneCardAnimationController>() : card.Validate<GravestoneCardAnimationController>();
                break;
            case CardTemple.Tech:
                anim = giant ? card.Validate<GiantDiskCardAnimationController>() : card.Validate<DiskCardAnimationController>();
                break;
            case CardTemple.Wizard:
                anim = giant ? card.Validate<GiantWizardCardAnimationController>() : card.Validate<WizardCardAnimationController>();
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
    public static RenderStatsLayer StatsLayer(this Card card) => card.Anim().cardRenderer.GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
    /// <summary>
    /// Get the card temple of the 3d card animation controller.
    /// </summary>
    /// <param name="anim">The 3d card animation controller component.</param>
    /// <returns>The card temple matching the animation controller type, or default if the type is not recognized.</returns>
    public static CardTemple GetTemple(this CardAnimationController3D anim) => anim.GetType().GetTemple();
    public static CardTemple GetTemple(this RenderStatsLayer layer) => layer.GetType().GetTemple();
    /// <summary>
    /// Get the card temple of a 3d card animation controller type or render stats layer type.
    /// </summary>
    /// <typeparam name="T">The type of the animation controller or render stats layer.</typeparam>
    /// <returns>The matching card temple, or default if the type is not recognized.</returns>
    public static CardTemple GetTemple<T>() where T : ManagedBehaviour => typeof(T).GetTemple();
    /// <summary>
    /// Get the card temple of a 3d card animation controller type or render stats layer type.
    /// </summary>
    /// <param name="type">The type of the animation controller or render stats layer.</param>
    /// <returns>The matching card temple, or default if the type is not recognized.</returns>
    public static CardTemple GetTemple(this Type type)
    {
        if (typeof(WizardCardAnimationController).IsAssignableFrom(type) || typeof(CanvasRenderStatsLayer).IsAssignableFrom(type))
        {
            return CardTemple.Wizard;
        }
        else if (typeof(PaperCardAnimationController).IsAssignableFrom(type) || typeof(PaperRenderStatsLayer).IsAssignableFrom(type))
        {
            return CardTemple.Nature;
        }
        else if (typeof(GravestoneCardAnimationController).IsAssignableFrom(type) || typeof(GravestoneRenderStatsLayer).IsAssignableFrom(type))
        {
            return CardTemple.Undead;
        }
        else if (typeof(DiskCardAnimationController).IsAssignableFrom(type) || typeof(DiskRenderStatsLayer).IsAssignableFrom(type))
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
    public static bool IsGiant(this CardAnimationController3D anim) => anim.GetType().IsGiant();
    /// <summary>
    /// Get whether the given type is a supported giant 3d card animation controller type.
    /// </summary>
    /// <typeparam name="T">The managed behaviour type to check.</typeparam>
    /// <returns>Whether the type is a supported giant animation controller type; false for other types.</returns>
    public static bool IsGiant<T>() where T : ManagedBehaviour => typeof(T).IsGiant();
    /// <summary>
    /// Get whether the given type is a supported giant 3d card animation controller type.
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <returns>Whether the type is a supported giant animation controller type; false for other types.</returns>
    public static bool IsGiant(this Type type) => typeof(CardAnimationController3D).IsAssignableFrom(type) || typeof(GiantGravestoneCardAnimationController).IsAssignableFrom(type) || typeof(GiantDiskCardAnimationController).IsAssignableFrom(type) || typeof(GiantWizardCardAnimationController).IsAssignableFrom(type);
    /// <summary>
    /// Get the card component from the resource prefab selected by the given card type, temple and giant flag.
    /// </summary>
    /// <typeparam name="T">The type of the card component.</typeparam>
    /// <param name="temple">The card temple of the prefab.</param>
    /// <param name="giant">Whether to use the giant prefab for a playable card type.</param>
    /// <returns>The card component on the selected prefab.</returns>
    public static T GetPrefab<T>(CardTemple temple = CardTemple.Nature, bool giant = false) where T : Card => typeof(T).GetPrefab(temple, giant) as T;
    public static T GetPrefab<T, U>() where T : Card where U : CardAnimationController3D => typeof(T).GetPrefab(typeof(U)) as T;
    /// <summary>
    /// Get the card component from the resource prefab selected using the given animation controller's temple and giant flag.
    /// </summary>
    /// <typeparam name="T">The type of the card component.</typeparam>
    /// <param name="anim">The animation controller providing the card temple and giant flag.</param>
    /// <returns>The card component on the selected prefab.</returns>
    public static T GetPrefab<T>(CardAnimationController3D anim) where T : Card => typeof(T).GetPrefab(anim) as T;
    /// <summary>
    /// Get the card component from the resource prefab selected by the given card type, temple and giant flag.
    /// </summary>
    /// <param name="cardType">The card component type whose name is used to select the prefab.</param>
    /// <param name="temple">The card temple of the prefab.</param>
    /// <param name="giant">Whether to use the giant prefab for a playable card type.</param>
    /// <returns>The requested card component on the selected prefab.</returns>
    public static Component GetPrefab(this Type cardType, CardTemple temple, bool giant = false)
    {
        string path = "Prefabs/Cards/" + cardType.Name;
        switch (temple)
        {
            case CardTemple.Undead:
                path += "_Grimora";
                break;
            case CardTemple.Tech:
                path += "_Part3";
                break;
            case CardTemple.Wizard:
                path += "_Part3";
                break;
        }
        return Resources.Load<GameObject>(path).GetComponent(cardType);
    }
    public static Component GetPrefab(this Type cardType, Type animType)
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
        Component comp = Resources.Load<GameObject>(path).GetComponent(cardType);
        comp.gameObject.SetActive(value: false);
        return UnityEngine.Object.Instantiate(comp);
    }
    /// <summary>
    /// Get the card component from the resource prefab selected using the given animation controller's temple and giant flag.
    /// </summary>
    /// <param name="type">The card component type whose name is used to select the prefab.</param>
    /// <param name="anim">The animation controller providing the card temple and giant flag.</param>
    /// <returns>The requested card component on the selected prefab.</returns>
    public static Component GetPrefab(this Type type, CardAnimationController3D anim) => GetPrefab(type, anim.GetTemple(), anim.IsGiant());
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
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __instance.SetAnim(info.temple, info.HasTrait(Trait.Giant));
    }
}
