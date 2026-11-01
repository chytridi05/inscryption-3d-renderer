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
    public static T AddAnim<T>(this Card card, Action<T> action = null) where T : CardAnimationController3D => card.AddAnim(typeof(T), x => action?.Invoke(x as T)) as T;
    /// <summary>
    /// Add a 3d card animation controller component to the card with independent children objects, instantiated from corresponding card prefabs.
    /// </summary>
    /// <param name="card">The card to add the comnoent on.</param>
    /// <param name="type">The type of component to add, supporting only 3d card animation controllers.</param>
    /// <returns>The added 3d card animation controller component.</returns>
    public static Component AddAnim(this Card card, Type type, Action<Component> action = null)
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
        action?.Invoke(anim);
        return anim;
    }
    public static void Enable(this Card card, CardTemple temple, bool giant = false)
    {
        CardAnimationController3D anim = card.GetAnim(temple);
        if (giant)
        {
            anim.cardRenderer.transform.localPosition = new(-1.67f, -0.52f, 0f);
            switch (temple)
            {
                case CardTemple.Nature:
                    anim.cardRenderer.transform.localScale = new(4.4f, 2.1f, 1f);
                    card.OnEnable(anim as GiantCardAnimationController);
                    break;
                case CardTemple.Undead:
                    anim.cardRenderer.transform.localScale = new(4.4f * 0.635f, 2.1f * 0.6350002f, 0.2000001f);
                    card.OnEnable(anim as GravestoneCardAnimationController);
                    break;
                case CardTemple.Tech:
                    anim.cardRenderer.transform.localScale = new(4.4f * 0.5263159f, 2.1f * 0.8000001f, 1f);
                    card.OnEnable(anim as DiskCardAnimationController);
                    break;
                case CardTemple.Wizard:
                    anim.cardRenderer.transform.localScale = new(4.4f, 2.1f, 1f);
                    card.OnEnable(anim as WizardCardAnimationController);
                    break;
            }
            card.AddTableAnimationKeyframeEvents().enabled = true;
            return;
        }
        anim.cardRenderer.transform.localPosition = Vector3.zero;
        switch (temple)
        {
            case CardTemple.Nature:
                anim.cardRenderer.transform.localScale = Vector3.one;
                card.OnEnable(anim as PaperCardAnimationController);
                return;
            case CardTemple.Undead:
                anim.cardRenderer.transform.localScale = new(0.635f, 0.6350002f, 0.2000001f);
                card.OnEnable(anim as GravestoneCardAnimationController);
                return;
            case CardTemple.Tech:
                anim.cardRenderer.transform.localScale = new(0.5263159f, 0.8000001f, 1f);
                card.OnEnable(anim as DiskCardAnimationController);
                return;
            case CardTemple.Wizard:
                anim.cardRenderer.transform.localScale = Vector3.one;
                card.OnEnable(anim as WizardCardAnimationController);
                return;
        }
    }
    public static void Disable(this Card card)
    {
        CardAnimationController3D anim = card.GetAnim();
        card.OnDisable(anim as PaperCardAnimationController);
        card.OnDisable(anim as GravestoneCardAnimationController);
        card.OnDisable(anim as DiskCardAnimationController);
        card.OnDisable(anim as WizardCardAnimationController);
        card.OnDisable(anim as GiantCardAnimationController);
        card.GetComponent<TableAnimationKeyframeEvents>()?.enabled = false;
    }
    public static void SyncRender(this Card card) => card.SetRenderTemple(card.Info.temple, card.Info.HasTrait(Trait.Giant));
    public static void SetRenderTemple(this Card card, CardTemple temple, bool giant = false)
    {
        if (card.Info.temple == temple && card.Info.HasTrait(Trait.Giant) == giant)
        {
            return;
        }
        card.Disable();
        card.Enable(temple, giant);
    }
    /// <summary>
    /// Get enabled 3d card animation controller component from the card, or null if no enabled component exists.
    /// </summary>
    public static CardAnimationController3D GetAnim(this Card card) => card.GetComponents<CardAnimationController3D>().FirstOrDefault(x => x.enabled);
    public static CardAnimationController3D GetAnim(this Card card, CardTemple temple)
    {
        switch (temple)
        {
            case CardTemple.Nature:
                return card.OnAwake(card.GetComponent<PaperCardAnimationController>());
            case CardTemple.Undead:
                return card.OnAwake(card.GetComponent<GravestoneCardAnimationController>());
            case CardTemple.Tech:
                return card.OnAwake(card.GetComponent<DiskCardAnimationController>());
            case CardTemple.Wizard:
                return card.OnAwake(card.GetComponent<WizardCardAnimationController>());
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
        if (type.IsSubclassOf(typeof(CardAnimationController3D)))
        {
            if (type == typeof(PaperCardAnimationController) || type == typeof(GiantCardAnimationController))
            {
                return CardTemple.Nature;
            }
            else if (type == typeof(GravestoneCardAnimationController))
            {
                return CardTemple.Undead;
            }
            else if (type == typeof(WizardCardAnimationController))
            {
                return CardTemple.Wizard;
            }
            else if (type == typeof(DiskCardAnimationController))
            {
                return CardTemple.Tech;
            }
        }
        else if (type.IsSubclassOf(typeof(RenderStatsLayer)))
        {
            if (type == typeof(PaperRenderStatsLayer))
            {
                return CardTemple.Nature;
            }
            else if (type == typeof(GravestoneRenderStatsLayer))
            {
                return CardTemple.Undead;
            }
            else if (type == typeof(CanvasRenderStatsLayer))
            {
                return CardTemple.Wizard;
            }
            else if (type == typeof(DiskRenderStatsLayer))
            {
                return CardTemple.Tech;
            }
        }
        return default;
    }
    /// <summary>
    /// Get the card prefab from resources of given card type and temple.
    /// </summary>
    /// <typeparam name="T">The card type</typeparam>
    /// <param name="temple">The card temple</param>
    /// <returns>The card component on the prefab of given type and temple</returns>
    public static T GetCardPrefab<T>(CardTemple temple = CardTemple.Nature) where T : Card => typeof(T).GetCardPrefab(temple) as T;
    public static Component GetCardPrefab(this Type type, CardTemple temple = CardTemple.Nature)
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
        __instance.SetRenderTemple(info.temple, info.HasTrait(Trait.Giant));
    }
}
