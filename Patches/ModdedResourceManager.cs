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
        foreach (string path in new[]
        {
            "Prefabs/Cards/PlayableCard_Grimora_Giant",
            "Prefabs/Cards/PlayableCard_Magnificus_Giant",
            "Prefabs/Cards/PlayableCard_Part3_Giant"
        })
        {
            PlayableCard card = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(path).GetComponent<PlayableCard>());
            card.SetRenderTemple(card.GetTemple(), true);
            Add(path + "_Giant", card.gameObject);
        }
        SelectableCard selectableCard_Magnificus = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/SelectableCard").GetComponent<SelectableCard>());
        selectableCard_Magnificus.SetRenderTemple(CardTemple.Wizard, false);
        Add("Prefabs/Cards/SelectableCard_Magnificus", selectableCard_Magnificus.gameObject);
        if (Plugin.Config.ConstructOnAwake)
        {
            GameObject[] prefabs = new[]
            {
                Resources.Load<GameObject>("Prefabs/Cards/PlayableCard"),
                Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora"),
                Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus"),
                Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3"),
                Resources.Load<GameObject>("Prefabs/Cards/SelectableCard"),
                Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Grimora"),
                Resources.Load<GameObject>("Prefabs/Cards/SelectableCard_Part3"),
            };
            foreach (string path in new[]
            {
                "Prefabs/Cards/PlayableCard",
                "Prefabs/Cards/PlayableCard_Grimora",
                "Prefabs/Cards/PlayableCard_Magnificus",
                "Prefabs/Cards/PlayableCard_Part3"
            })
            {
                PlayableCard card = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(path)).GetComponent<PlayableCard>();
                CardAnimationController3D anim = card.GetAnim();
                card.OnDisable(card.OnAwake(card.GetComponent<PaperCardAnimationController>(), prefabs[0]));
                card.OnDisable(card.OnAwake(card.GetComponent<GravestoneCardAnimationController>(), prefabs[1]));
                card.OnDisable(card.OnAwake(card.GetComponent<DiskCardAnimationController>(), prefabs[3]));
                card.OnDisable(card.OnAwake(card.GetComponent<WizardCardAnimationController>()));
                card.Enable(anim.GetTemple());
                Add(path, card.gameObject);
            }
            foreach (string path in new[]
            {
                "Prefabs/Cards/SelectableCard",
                "Prefabs/Cards/SelectableCard_Grimora",
                "Prefabs/Cards/SelectableCard_Magnificus",
                "Prefabs/Cards/SelectableCard_Part3"
            })
            {
                SelectableCard card = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(path)).GetComponent<SelectableCard>();
                CardAnimationController3D anim = card.GetAnim();
                card.OnDisable(card.OnAwake(card.GetComponent<PaperCardAnimationController>(), prefabs[4]));
                card.OnDisable(card.OnAwake(card.GetComponent<GravestoneCardAnimationController>(), prefabs[5]));
                card.OnDisable(card.OnAwake(card.GetComponent<DiskCardAnimationController>(), prefabs[6]));
                card.OnDisable(card.OnAwake(card.GetComponent<WizardCardAnimationController>()));
                card.Enable(anim.GetTemple());
                Add(path, card.gameObject);
            }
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
            resourcesRoot = new(Plugin.GUID);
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
