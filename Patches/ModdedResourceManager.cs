using HarmonyLib;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(Resources))]
internal static class ModdedResourceManager
{
    public static void OnAwake()
    {
        foreach (string path in new[]
        {
            "Prefabs/Cards/CardRenderCamera",
            "Prefabs/Cards/CardRenderCamera_Grimora",
            "Prefabs/Cards/CardRenderCamera_Magnificus",
            "Prefabs/Cards/CardRenderCamera_Part3"
        })
        {
            CardRenderCamera renderCamera = Resources.Load<GameObject>(path).GetComponent<CardRenderCamera>();
            RenderTexture renderTexture = new(renderCamera.snapshotRenderTexture);
            RenderTexture emissionRenderTexture = new(renderCamera.snapshotEmissionRenderTexture);
            foreach (Camera camera in renderCamera.GetComponentsInChildren<Camera>())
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
        WizardPortraitSlotManager portraitSlots = Resources.Load<GameObject>("Prefabs/FinaleMagnificus/3DPortraitSlots").GetComponent<WizardPortraitSlotManager>();
        WizardBattlePortraitSlot portraitSlot1 = UnityEngine.Object.Instantiate(portraitSlots.playerSlots[0], portraitSlots.playerSlots[0].transform.parent);
        WizardBattlePortraitSlot portraitSlot2 = UnityEngine.Object.Instantiate(portraitSlots.opponentSlots[0], portraitSlots.opponentSlots[0].transform.parent);
        portraitSlot1.gameObject.name = "3DPortraitSlot (4)";
        portraitSlot2.gameObject.name = "3DPortraitSlot (4)";
        portraitSlot1.transform.localPosition = new Vector3(20f, 0f, 0f);
        portraitSlot2.transform.localPosition = new Vector3(20f, 0f, 0f);
        PlayableCard card1 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora").GetComponent<PlayableCard>());
        PlayableCard card2 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus").GetComponent<PlayableCard>());
        PlayableCard card3 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3").GetComponent<PlayableCard>());
        card1.GetAnim().DestroyRenderer();
        card2.GetAnim().DestroyRenderer();
        card3.GetAnim().DestroyRenderer();
        card1.AddRenderer<GiantGravestoneCardAnimationController>(x => x.OnEnabled());
        card2.AddRenderer<GiantWizardCardAnimationController>(x => x.OnEnabled());
        card3.AddRenderer<GiantDiskCardAnimationController>(x => x.OnEnabled());
        SelectableCard card4 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/SelectableCard").GetComponent<SelectableCard>());
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(card4.GetAnim()), card4.gameObject.AddComponent<WizardCardAnimationController>());
        UnityEngine.Object.Destroy(card4.GetAnim());
        Add("Prefabs/Cards/PlayableCard_Grimora_Giant", card1.gameObject);
        Add("Prefabs/Cards/PlayableCard_Magnificus_Giant", card2.gameObject);
        Add("Prefabs/Cards/PlayableCard_Part3_Giant", card3.gameObject);
        Add("Prefabs/Cards/SelectableCard_Magnificus", card4.gameObject);
        if (Plugin.Config.ConstructOnAwake)
        {
            // maybe we should remove the configuration
        }
    }
    internal static void Add(string path, GameObject resource)
    {
        if (resources.ContainsKey(path))
        {
            return;
        }
        if (resourcesRoot == null)
        {
            resourcesRoot = new(Plugin.GUID + "_Prefabs");
            UnityEngine.Object.DontDestroyOnLoad(resourcesRoot);
        }
        resource.transform.SetParent(resourcesRoot.transform);
        resources.Add(path, resource);
    }
    private static GameObject resourcesRoot;
    private static Dictionary<string, GameObject> resources = new();
    [HarmonyPostfix, HarmonyPatch(nameof(Resources.Load), new[] { typeof(string), typeof(Type) })]
    private static void Load(string path, ref UnityEngine.Object __result)
    {
        if (resources.ContainsKey(path))
        {
            __result = resources[path];
        }
    }
}
