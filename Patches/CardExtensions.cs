using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardExtensions
{
    /// <summary>
    /// Instantiate a 3d card animation controller component of given type from corresponding card prefabs.
    /// </summary>
    /// <typeparam name="T">The type of the animation controller.</typeparam>
    /// <param name="card">The card to instantiate the animation controller on.</param>
    /// <param name="action">The callback action to perform on the instantiated animation controller after instantiated.</param>
    /// <returns>The instantiated 3d card animation controller component.</returns>
    public static T Instantiate<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Instantiate(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Instantiate a 3d card animation controller component of given type from corresponding card prefabs.
    /// </summary>
    /// <param name="card">The card to instantiate the animation controller on.</param>
    /// <param name="type">The type of the animation controller.</param>
    /// <param name="action">The callback action to perform on the instantiated animation controller after instantiated.</param>
    /// <returns>The instantiated 3d card animation controller component.</returns>
    public static Component Instantiate(this Card card, Type type, Action<Component> action = null)
    {
        float intendedRendererYPos = 0f;
        if (card.GetAnim() != null)
        {
            intendedRendererYPos = card.GetAnim().intendedRendererYPos;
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
    /// Instantiate subordinate game objects and components to the 3d card animation controller component.
    /// </summary>
    /// <param name="action">The callback action to perform on the instantiated animation controller after instantiated.</param>
    /// <returns>The instantiated 3d card animation controller component.</returns>
    public static void Instantiate(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        Component comp = UnityEngine.Object.Instantiate(anim.Card.GetType().GetPrefab(anim).GetComponent(anim.GetType()));
        comp.gameObject.SetActive(value: false);
        while (comp.transform.childCount > 0)
        {
            Transform child = comp.transform.GetChild(0);
            child.SetParent(anim.transform, false);
        }
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(comp), anim);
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
    /// <summary>
    /// Destroy a 3d card animation controller component of given type.
    /// </summary>
    /// <typeparam name="T">The type of the animation controller.</typeparam>
    /// <param name="card">The card to destroy the animation controller on.</param>
    /// <param name="action">The callback action to perform on the destroyed animation controller after destroyed.</param>
    /// <returns>The destroyed 3d card animation controller component.</returns>
    public static T Destroy<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Destroy(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Destroy a 3d card animation controller component of given type.
    /// </summary>
    /// <param name="card">The card to destroy the animation controller on.</param>
    /// <param name="type">The type of the animation controller.</param>
    /// <param name="action">The callback action to perform on the destroyed animation controller after destroyed.</param>
    /// <returns>The destroyed 3d card animation controller component.</returns>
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
    /// Destroy subordinate game objects and components of the 3d card animation controller component.
    /// </summary>
    /// <param name="action">The callback action to perform on the destroyed animation controller after destroyed.</param>
    /// <returns>The destroyed 3d card animation controller component.</returns>
    public static void Destroy(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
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
    /// Enable a 3d card animation controller component of given type.
    /// </summary>
    /// <typeparam name="T">The type of the animation controller.</typeparam>
    /// <param name="card">The card to enable the animation controller on.</param>
    /// <param name="action">The callback action to perform on the enabled animation controller after enabled.</param>
    /// <returns>The enabled 3d card animation controller component.</returns>
    public static T Enable<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Enable(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Enable a 3d card animation controller component of given type.
    /// </summary>
    /// <param name="card">The card to enable the animation controller on.</param>
    /// <param name="type">The type of the animation controller.</param>
    /// <param name="action">The callback action to perform on the enabled animation controller after enabled.</param>
    /// <returns>The enabled 3d card animation controller component.</returns>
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
    /// Enable subordinate game objects and components of the 3d card animation controller component.
    /// </summary>
    /// <param name="action">The callback action to perform on the enabled animation controller after enabled.</param>
    /// <returns>The enabled 3d card animation controller component.</returns>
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
    /// Disable a 3d card animation controller component of given type.
    /// </summary>
    /// <typeparam name="T">The type of the animation controller.</typeparam>
    /// <param name="card">The card to disable the animation controller on.</param>
    /// <param name="action">The callback action to perform on the disabled animation controller after disabled.</param>
    /// <returns>The disabled 3d card animation controller component.</returns>
    public static T Disable<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Disable(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Disable a 3d card animation controller component of given type.
    /// </summary>
    /// <param name="card">The card to disable the animation controller on.</param>
    /// <param name="type">The type of the animation controller.</param>
    /// <param name="action">The callback action to perform on the disabled animation controller after disabled.</param>
    /// <returns>The disabled 3d card animation controller component.</returns>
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
    /// Disable subordinate game objects and components of the 3d card animation controller component.
    /// </summary>
    /// <param name="action">The callback action to perform on the disabled animation controller after disabled.</param>
    /// <returns>The disabled 3d card animation controller component.</returns>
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
    /// Sync card displayed card temple and giant to its card info.
    /// </summary>
    /// <param name="card">The card to sync displayed card temple and giant.</param>
    public static void SyncAnim(this Card card) => card.SetAnim(card.Info.temple, card.Info.HasTrait(Trait.Giant));
    /// <summary>
    /// Set card displayed card temple and giant with given values, instantiating necessary 3d card animation controller if they do not exist.
    /// </summary>
    /// <param name="card">The card to set displayed card temple and giant.</param>
    /// <param name="temple">Which card temple the card should be displayed in.</param>
    /// <param name="giant">Whether the card should be displayed as a giant card.</param>
    public static void SetAnim(this Card card, CardTemple temple, bool giant = false)
    {
        CardAnimationController3D anim = card.GetAnim();
        if (anim != null && (anim.GetTemple() != temple || anim.IsGiant() != giant))
        {
            anim.Disable();
        }
        anim = card.GetAnim(temple, giant);
        if (anim == null)
        {
            switch (temple)
            {
                case CardTemple.Nature:
                    anim = giant ? card.Instantiate<GiantCardAnimationController>() : card.Instantiate<PaperCardAnimationController>();
                    break;
                case CardTemple.Undead:
                    anim = giant ? card.Instantiate<GiantGravestoneCardAnimationController>() : card.Instantiate<GravestoneCardAnimationController>();
                    break;
                case CardTemple.Tech:
                    anim = giant ? card.Instantiate<GiantDiskCardAnimationController>() : card.Instantiate<DiskCardAnimationController>();
                    break;
                case CardTemple.Wizard:
                    anim = giant ? card.Instantiate<GiantWizardCardAnimationController>() : card.Instantiate<WizardCardAnimationController>();
                    break;
            }
        }
        anim.Enable();
    }
    /// <summary>
    /// Get current active 3d card animation controller component from the card, or null if no active component exists.
    /// </summary>
    /// <param name="card">The card to get the animation controller from.</param>
    /// <returns>The current active 3d card animation controller component.</returns>
    public static CardAnimationController3D GetAnim(this Card card) => card.GetComponents<CardAnimationController3D>().FirstOrDefault(x => x.enabled);
    /// <summary>
    /// Get the 3d card animation controller component from the card of given card temple and giant, or null if no active component exists.
    /// </summary>
    /// <param name="card">The card to get the animation controller from.</param>
    /// <param name="temple">Which card temple the animation controller is.</param>
    /// <param name="giant">Whether the animation controller is giant.</param>
    /// <returns>The 3d card animation controller component of given card temple and giant.</returns>
    public static CardAnimationController3D GetAnim(this Card card, CardTemple temple, bool giant = false)
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return giant ? card.GetComponent<GiantCardAnimationController>() : card.GetComponents<PaperCardAnimationController>().FirstOrDefault(x => (x as GiantCardAnimationController) == null);
            case CardTemple.Undead:
                return giant ? card.GetComponent<GiantGravestoneCardAnimationController>() : card.GetComponents<GravestoneCardAnimationController>().FirstOrDefault(x => (x as GiantGravestoneCardAnimationController) == null);
            case CardTemple.Tech:
                return giant ? card.GetComponent<GiantDiskCardAnimationController>() : card.GetComponents<DiskCardAnimationController>().FirstOrDefault(x => (x as GiantDiskCardAnimationController) == null);
            case CardTemple.Wizard:
                return giant ? card.GetComponent<GiantWizardCardAnimationController>() : card.GetComponents<WizardCardAnimationController>().FirstOrDefault(x => (x as GiantWizardCardAnimationController) == null);
        }
        return null;
    }
    /// <summary>
    /// Get current active render stats layer component from the card, or null if no active component exists.
    /// </summary>
    /// <param name="card">The card to get the render stats layer from.</param>
    /// <returns>The current active render stats layer component.</returns>
    public static RenderStatsLayer GetStatsLayer(this Card card) => card.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x.enabled);
    public static CardTemple GetTemple(this CardAnimationController3D anim) => anim.GetType().GetTemple();
    /// <summary>
    /// Get the card temple of a 3d animation controller type or a render stats layer type, or default if the type is not expected.
    /// </summary>
    /// <typeparam name="T">The type of the animation controller or render stats layer.</typeparam>
    /// <returns>The card temple of the given type.</returns>
    public static CardTemple GetTemple<T>() where T : ManagedBehaviour => typeof(T).GetTemple();
    /// <summary>
    /// Get the card temple of a 3d animation controller type or a render stats layer type, or default if the type is not expected.
    /// </summary>
    /// <param name="type">The type of the animation controller or render stats layer.</param>
    /// <returns>The card temple of the given type.</returns>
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
    public static bool IsGiant(this CardAnimationController3D anim) => anim.GetType().IsGiant();
    /// <summary>
    /// Get whether a 3d animation controller type or a render stats layer type is giant or not, or false if the type is not expected.
    /// </summary>
    /// <typeparam name="T">The type of the animation controller or render stats layer.</typeparam>
    /// <returns>Whether the given type is giant or not</returns>
    public static bool IsGiant<T>() where T : ManagedBehaviour => typeof(T).IsGiant();
    /// <summary>
    /// Get whether a 3d animation controller type or a render stats layer type is giant or not, or false if the type is not expected.
    /// </summary>
    /// <param name="type">The type of the animation controller or render stats layer.</param>
    /// <returns>Whether the given type is giant or not</returns>
    public static bool IsGiant(this Type type) => typeof(GiantCardAnimationController).IsAssignableFrom(type) || typeof(GiantGravestoneCardAnimationController).IsAssignableFrom(type) || typeof(GiantDiskCardAnimationController).IsAssignableFrom(type) || typeof(GiantWizardCardAnimationController).IsAssignableFrom(type);
    /// <summary>
    /// Get the card prefab from resources of given card type and temple.
    /// </summary>
    /// <typeparam name="T">The card type</typeparam>
    /// <param name="temple">The card temple</param>
    /// <returns>The card component on the prefab of given type and temple</returns>
    public static T GetPrefab<T>(CardTemple temple = CardTemple.Nature, bool giant = false) where T : Card => typeof(T).GetPrefab(temple, giant) as T;
    public static T GetPrefab<T>(CardAnimationController3D anim) where T : Card => typeof(T).GetPrefab(anim) as T;
    public static Component GetPrefab(this Type type, CardTemple temple = CardTemple.Nature, bool giant = false)
    {
        string path = "Prefabs/Cards/" + type.Name;
        switch (temple)
        {
            case CardTemple.Undead:
                path += "_Grimora";
                break;
            case CardTemple.Wizard:
                path += "_Magnificus";
                break;
            case CardTemple.Tech:
                path += "_Part3";
                break;
        }
        if (giant && typeof(PlayableCard).IsAssignableFrom(type)) // not sure whether to introduce giant selectable cards in the future
        {
            path += "_Giant";
        }
        return Resources.Load<GameObject>(path).GetComponent(type);
    }
    public static Component GetPrefab(this Type type, CardAnimationController3D anim) => GetPrefab(type, anim.GetTemple(), anim.IsGiant());
    [HarmonyPostfix, HarmonyPatch(nameof(Card.Anim), MethodType.Getter)]
    private static void Anim(Card __instance, ref CardAnimationController __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.GetAnim();
    }
    [HarmonyPostfix, HarmonyPatch(nameof(Card.StatsLayer), MethodType.Getter)]
    private static void StatsLayer(Card __instance, ref RenderStatsLayer __result)
    {
        if (__instance.GetComponent<CardAnimationController3D>() == null)
        {
            return;
        }
        __result = __instance.GetStatsLayer();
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
