using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Card))]
public static class CardExtensions
{
    /// <summary>
    /// Add a 3d card animation controller component to the card with independent children objects, instantiated from corresponding card prefabs.
    /// </summary>
    /// <typeparam name="T">The type of component to add, supporting only 3d card animation controllers.</typeparam>
    /// <param name="card">The card to add the comnoent on.</param>
    /// <returns>The added 3d card animation controller component.</returns>
    public static T AddRenderer<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.AddRenderer(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Add a 3d card animation controller component to the card with independent children objects, instantiated from corresponding card prefabs.
    /// </summary>
    /// <param name="card">The card to add the comnoent on.</param>
    /// <param name="type">The type of component to add, supporting only 3d card animation controllers.</param>
    /// <returns>The added 3d card animation controller component.</returns>
    public static Component AddRenderer(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.gameObject.AddComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        anim.AddRenderer(action);
        return anim;
    }
    public static void AddRenderer(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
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
            (anim as PaperCardAnimationController).OnAwake();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnAwake();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnAwake();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnAwake();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnAwake();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnAwake();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnAwake();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnAwake();
            }
        }
        action?.Invoke(anim);
    }
    public static T DestroyRenderer<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.DestroyRenderer(typeof(T), x => action?.Invoke(x as T)) as T;
    public static Component DestroyRenderer(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.GetComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        anim.DestroyRenderer(action);
        return anim;
    }
    public static void DestroyRenderer(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.DisableRenderer();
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
            (anim as PaperCardAnimationController).OnDestroy();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnDestroy();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnDestroy();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnDestroy();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnDestroy();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnDestroy();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnDestroy();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnDestroy();
            }
        }
        action?.Invoke(anim);
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static T EnableRenderer<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.EnableRenderer(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static Component EnableRenderer(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.GetComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        anim.EnableRenderer(action);
        return anim;
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static void EnableRenderer(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.enabled = true;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnEnabled();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnEnabled();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnEnabled();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnEnabled();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnEnabled();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnEnabled();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnEnabled();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnEnabled();
            }
        }
        action?.Invoke(anim);
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static T DisableRenderer<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.DisableRenderer(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static Component DisableRenderer(this Card card, Type type, Action<Component> action = null)
    {
        CardAnimationController3D anim = card.GetComponent(type) as CardAnimationController3D;
        if (anim == null)
        {
            return null;
        }
        anim.DisableRenderer(action);
        return anim;
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static void DisableRenderer(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.enabled = false;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnDisabled();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnDisabled();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnDisabled();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnDisable();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnDisabled();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnDisabled();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnDisabled();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnDisabled();
            }
        }
        anim.Card.GetAnim()?.EnableRenderer(); // to recover components of existing renderer if any
        action?.Invoke(anim);
    }
    public static void SyncRenderer(this Card card) => card.SetRenderer(card.Info.temple, card.Info.HasTrait(Trait.Giant));
    public static void SetRenderer(this Card card, CardTemple temple, bool giant = false)
    {
        CardAnimationController3D anim = card.GetAnim();
        if (anim != null && (anim.GetTemple() != temple || anim.IsGiant() != giant))
        {
            anim.DisableRenderer();
        }
        anim = card.GetAnim(temple, giant);
        if (anim == null)
        {
            switch (temple)
            {
                case CardTemple.Nature:
                    anim = giant ? card.AddRenderer<GiantCardAnimationController>() : card.AddRenderer<PaperCardAnimationController>();
                    break;
                case CardTemple.Undead:
                    anim = giant ? card.AddRenderer<GiantGravestoneCardAnimationController>() : card.AddRenderer<GravestoneCardAnimationController>();
                    break;
                case CardTemple.Tech:
                    anim = giant ? card.AddRenderer<GiantDiskCardAnimationController>() : card.AddRenderer<DiskCardAnimationController>();
                    break;
                case CardTemple.Wizard:
                    anim = giant ? card.AddRenderer<GiantWizardCardAnimationController>() : card.AddRenderer<WizardCardAnimationController>();
                    break;
            }
        }
        anim.EnableRenderer();
    }
    /// <summary>
    /// Get enabled 3d card animation controller component from the card, or null if no enabled component exists.
    /// </summary>
    public static CardAnimationController3D GetAnim(this Card card) => card.GetComponents<CardAnimationController3D>().FirstOrDefault(x => x.enabled);
    /// <summary>
    /// Get enabled 3d card animation controller component from the card, or null if no enabled component exists.
    /// </summary>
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
    /// Get enabled render stats layer component from the card, or null if no enabled component exists.
    /// </summary>
    public static RenderStatsLayer GetStatsLayer(this Card card) => card.GetComponentsInChildren<RenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x.enabled);
    public static RenderStatsLayer GetStatsLayer(this Card card, CardTemple temple, bool giant = false)
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return card.GetAnim(temple, giant).cardRenderer.GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
            case CardTemple.Undead:
                return card.GetAnim(temple, giant).cardRenderer.GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
            case CardTemple.Tech:
                return card.GetAnim(temple, giant).cardRenderer.GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
            case CardTemple.Wizard:
                return card.GetAnim(temple, giant).cardRenderer.GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
        }
        return null;
    }
    public static CardTemple GetTemple(this Card card) => card.GetAnim().GetTemple();
    public static CardTemple GetTemple(this CardAnimationController3D anim) => anim.GetType().GetTemple();
    /// <summary>
    /// Get the temple of a managed behaviour type, or default if the type is not expected.
    /// </summary>
    public static CardTemple GetTemple<T>() where T : ManagedBehaviour => typeof(T).GetTemple();
    /// <summary>
    /// Get the temple of a managed behaviour type, or default if the type is not expected.
    /// </summary>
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
    /// Get the giant of a managed behaviour type.
    /// </summary>
    public static bool IsGiant<T>() where T : ManagedBehaviour => typeof(T).IsGiant();
    /// <summary>
    /// Get the giant of a managed behaviour type.
    /// </summary>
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
        if (giant && typeof(PlayableCard).IsAssignableFrom(type))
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
        __instance.SetRenderer(info.temple, info.HasTrait(Trait.Giant));
    }
}
