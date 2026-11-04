using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Prepare and register additional resource templates used by the 3d card models.
/// </summary>
[HarmonyPatch(typeof(Resources))]
internal static class ModdedResourceManager
{
    /// <summary>
    /// Prepare card render cameras, wizard portrait slots and additional card prefabs.
    /// </summary>
    internal static void OnAwake()
    {
        if (resourcesRoot == null)
        {
            resourcesRoot = new(Plugin.GUID + "_Prefabs");
            resourcesRoot.SetActive(value: false);
            UnityEngine.Object.DontDestroyOnLoad(resourcesRoot);
        }
        string[] paths = new[]
        {
            "Prefabs/Cards/CardRenderCamera",
            "Prefabs/Cards/CardRenderCamera_Grimora",
            "Prefabs/Cards/CardRenderCamera_Magnificus",
            "Prefabs/Cards/CardRenderCamera_Part3"
        };
        for (int i = 0; i < paths.Length; i++)
        {
            CardRenderCamera renderCamera = Resources.Load<GameObject>(paths[i]).GetComponent<CardRenderCamera>();
            renderCamera.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            renderCamera.transform.localPosition += Vector3.up * 20f * (i + 1);
            RenderTexture renderTexture = new(renderCamera.snapshotRenderTexture);
            RenderTexture emissionRenderTexture = new(renderCamera.snapshotEmissionRenderTexture);
            foreach (Camera camera in renderCamera.GetComponentsInChildren<Camera>(includeInactive: true))
            {
                if (camera.targetTexture == renderCamera.snapshotRenderTexture)
                {
                    camera.targetTexture = renderTexture;
                }
                else if (camera.targetTexture == renderCamera.snapshotEmissionRenderTexture)
                {
                    camera.targetTexture = emissionRenderTexture;
                }
            }
            renderCamera.snapshotRenderTexture = renderTexture;
            renderCamera.snapshotEmissionRenderTexture = emissionRenderTexture;
        }
        WizardPortraitSlotManager portraitSlots1 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/3DPortraitSlots").GetComponent<WizardPortraitSlotManager>(), resourcesRoot.transform);
        WizardPortraitSlotManager portraitSlots2 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/3DPortraitSlots").GetComponent<WizardPortraitSlotManager>(), resourcesRoot.transform);
        portraitSlots1.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        portraitSlots1.slotBorderRenderers.AddRange(portraitSlots2.slotBorderRenderers);
        Transform parent = portraitSlots1.playerSlots[0].transform.parent;
        for (int i = 0; i < portraitSlots2.playerSlots.Count; i++)
        {
            portraitSlots1.playerSlots.Add(portraitSlots2.playerSlots[i]);
            portraitSlots2.playerSlots[i].transform.SetParent(parent);
            portraitSlots2.playerSlots[i].transform.localPosition += new Vector3(32f, 0f, 0f);
        }
        parent = portraitSlots1.opponentSlots[0].transform.parent;
        for (int i = 0; i < portraitSlots2.opponentSlots.Count; i++)
        {
            portraitSlots1.opponentSlots.Add(portraitSlots2.opponentSlots[i]);
            portraitSlots2.opponentSlots[i].transform.SetParent(parent);
            portraitSlots2.opponentSlots[i].transform.localPosition += new Vector3(32f, 0f, 0f);
        }
        UnityEngine.Object.Destroy(portraitSlots2.gameObject);
        PlayableCard card1 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora").GetComponent<PlayableCard>(), resourcesRoot.transform);
        PlayableCard card2 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus").GetComponent<PlayableCard>(), resourcesRoot.transform);
        PlayableCard card3 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3").GetComponent<PlayableCard>(), resourcesRoot.transform);
        SelectableCard card4 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/SelectableCard").GetComponent<SelectableCard>(), resourcesRoot.transform);
        card1.GetAnim().cardRenderer.transform.localPosition = GIANT_RENDERER_POSITION;
        card2.GetAnim().cardRenderer.transform.localPosition = GIANT_RENDERER_POSITION;
        card3.GetAnim().cardRenderer.transform.localPosition = GIANT_RENDERER_POSITION;
        card1.GetAnim().cardRenderer.transform.localScale = Vector3.Scale(card1.GetAnim().cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
        card2.GetAnim().cardRenderer.transform.localScale = Vector3.Scale(card2.GetAnim().cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
        card3.GetAnim().cardRenderer.transform.localScale = Vector3.Scale(card3.GetAnim().cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card1.GetAnim()), card1.gameObject.AddComponent<GiantGravestoneCardAnimationController>());
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card2.GetAnim()), card2.gameObject.AddComponent<GiantWizardCardAnimationController>());
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card3.GetAnim()), card3.gameObject.AddComponent<GiantDiskCardAnimationController>());
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card4.GetAnim()), card4.gameObject.AddComponent<WizardCardAnimationController>());
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card4.GetStatsLayer()), card4.GetStatsLayer().gameObject.AddComponent<CanvasRenderStatsLayer>());
        card1.GetComponent<GiantGravestoneCardAnimationController>().OnInstantiated();
        card2.GetComponent<GiantWizardCardAnimationController>().OnInstantiated();
        card3.GetComponent<GiantDiskCardAnimationController>().OnInstantiated();
        UnityEngine.Object.Destroy(card1.GetAnim());
        UnityEngine.Object.Destroy(card2.GetAnim());
        UnityEngine.Object.Destroy(card3.GetAnim());
        UnityEngine.Object.Destroy(card4.GetAnim());
        UnityEngine.Object.Destroy(card4.GetStatsLayer());
        Add("Prefabs/Cards/PlayableCard_Grimora_Giant", card1.gameObject);
        Add("Prefabs/Cards/PlayableCard_Magnificus_Giant", card2.gameObject);
        Add("Prefabs/Cards/PlayableCard_Part3_Giant", card3.gameObject);
        Add("Prefabs/Cards/SelectableCard_Magnificus", card4.gameObject);
    }
    /// <summary>
    /// Add a GameObject resource under the given path if the path is not already registered.
    /// </summary>
    /// <param name="path">The resource path to register.</param>
    /// <param name="resource">The resource template to parent under the persistent resources root.</param>
    public static void Add(string path, GameObject resource)
    {
        if (resources.ContainsKey(path))
        {
            return;
        }
        resource.transform.SetParent(resourcesRoot.transform);
        resources.Add(path, resource);
    }
    /// <summary>
    /// The inactive, persistent parent of additional resource templates.
    /// </summary>
    private static GameObject resourcesRoot;
    /// <summary>
    /// The additional resource templates registered by their resource paths.
    /// </summary>
    private static Dictionary<string, GameObject> resources = new();
    [HarmonyPostfix, HarmonyPatch(nameof(Resources.Load), new[] { typeof(string), typeof(Type) })]
    private static void Load(string path, ref UnityEngine.Object __result)
    {
        if (resources.ContainsKey(path))
        {
            __result = resources[path];
        }
    }
    /// <summary>
    /// The local position applied to the generated giant card renderers.
    /// </summary>
    private static readonly Vector3 GIANT_RENDERER_POSITION = new Vector3(-1.67f, -0.52f, 0f);
    /// <summary>
    /// The per-axis scale multiplier applied to the generated giant card renderers.
    /// </summary>
    private static readonly Vector3 GIANT_RENDERER_SCALE = new Vector3(4.4f, 2.1f, 1f);
}
