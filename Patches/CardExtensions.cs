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
    public static T Add<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Add(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Add a 3d card animation controller component to the card with independent children objects, instantiated from corresponding card prefabs.
    /// </summary>
    /// <param name="card">The card to add the comnoent on.</param>
    /// <param name="type">The type of component to add, supporting only 3d card animation controllers.</param>
    /// <returns>The added 3d card animation controller component.</returns>
    public static Component Add(this Card card, Type type, Action<Component> action = null)
    {
        Component comp = UnityEngine.Object.Instantiate(card.GetType().GetCardPrefab(type.GetTemple()).GetComponent(type));
        comp.gameObject.SetActive(value: false);
        while (comp.transform.childCount > 0)
        {
            Transform child = comp.transform.GetChild(0);
            child.SetParent(card.transform, false);
        }
        Component anim = card.gameObject.AddComponent(type);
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
        return anim;
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static T Enable<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Enable(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static Component Enable(this Card card, Type type, Action<Component> action = null)
    {
        Behaviour anim = card.GetComponent(type) as Behaviour;
        if (anim == null)
        {
            return null;
        }
        anim.enabled = true;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnEnable();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnEnable();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnEnable();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnEnable();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnEnable();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnEnable();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnEnable();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnEnable();
            }
        }
        action?.Invoke(anim);
        return anim;
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static void Enable(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.enabled = true;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnEnable();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnEnable();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnEnable();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnEnable();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnEnable();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnEnable();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnEnable();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnEnable();
            }
        }
        action?.Invoke(anim);
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static T Disable<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.Disable(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static Component Disable(this Card card, Type type, Action<Component> action = null)
    {
        Behaviour anim = card.GetComponent(type) as Behaviour;
        if (anim == null)
        {
            return null;
        }
        anim.enabled = false;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnDisable();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnDisable();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnDisable();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnDisable();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnDisable();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnDisable();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnDisable();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnDisable();
            }
        }
        action?.Invoke(anim);
        return anim;
    }
    /// <summary>
    /// Enable a 3d card animation controller component on the card.
    /// </summary>
    public static void Disable(this CardAnimationController3D anim, Action<CardAnimationController3D> action = null)
    {
        anim.enabled = false;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).OnDisable();
            if (anim is GiantCardAnimationController)
            {
                (anim as GiantCardAnimationController).OnDisable();
            }
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).OnDisable();
            if (anim is GiantGravestoneCardAnimationController)
            {
                (anim as GiantGravestoneCardAnimationController).OnDisable();
            }
        }
        else if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).OnDisable();
            if (anim is GiantDiskCardAnimationController)
            {
                (anim as GiantDiskCardAnimationController).OnDisable();
            }
        }
        else if (anim is WizardCardAnimationController)
        {
            (anim as WizardCardAnimationController).OnDisable();
            if (anim is GiantWizardCardAnimationController)
            {
                (anim as GiantWizardCardAnimationController).OnDisable();
            }
        }
        action?.Invoke(anim);
    }
    public static void SyncRenderer(this Card card) => card.SetRenderer(card.Info.temple, card.Info.HasTrait(Trait.Giant));
    public static void SetRenderer(this Card card, CardTemple temple, bool giant = false)
    {
        card.GetAnim()?.Disable();
        card.GetAnim(temple, giant)?.Enable();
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
    public static RenderStatsLayer GetStatsLayer(this Card card, CardTemple temple)
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return card.GetAnim(temple).GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => (x as CanvasRenderStatsLayer) == null);
            case CardTemple.Undead:
                return card.GetAnim(temple).GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
            case CardTemple.Tech:
                return card.GetAnim(temple).GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
            case CardTemple.Wizard:
                return card.GetAnim(temple).GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
        }
        return null;
    }
    public static CardTemple GetTemple(this Card card) => card.GetAnim().GetType().GetTemple();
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
    /// <summary>
    /// Get the card prefab from resources of given card type and temple.
    /// </summary>
    /// <typeparam name="T">The card type</typeparam>
    /// <param name="temple">The card temple</param>
    /// <returns>The card component on the prefab of given type and temple</returns>
    public static T GetCardPrefab<T>(CardTemple temple = CardTemple.Nature, bool giant = false) where T : Card => typeof(T).GetCardPrefab(temple, giant) as T;
    public static Component GetCardPrefab(this Type type, CardTemple temple = CardTemple.Nature, bool giant = false)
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
        if (giant)
        {
            path += "_Giant";
        }
        return Resources.Load<GameObject>(path).GetComponent(type);
    }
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
