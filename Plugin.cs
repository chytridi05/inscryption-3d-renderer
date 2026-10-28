using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiskCardGame;

[BepInPlugin(GUID, NAME, VERSION)]
[BepInDependency("community.inscryption.patch")]
[BepInDependency("cyantist.inscryption.api")]
public class Plugin : BaseUnityPlugin
{
    public const string GUID = "chytridi05.inscryption.3drenderer";
    public const string NAME = "3DRenderer";
    public const string VERSION = "0.0.1";
    public static CardRenderCamera CardRenderCamera { get; private set; }
    public static CardRenderCamera CardRenderCamera_Grimora { get; private set; }
    public static CardRenderCamera CardRenderCamera_Magnificus { get; private set; }
    public static CardRenderCamera CardRenderCamera_Part3 { get; private set; }
    internal static ManualLogSource Log;
    private void Awake() 
    {
        Log = Logger;
        harmony.PatchAll(Assembly.GetExecutingAssembly());
        CardRenderCamera[] renderCameras = new[]
        {
            Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera").GetComponent<CardRenderCamera>(),
            Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Grimora").GetComponent<CardRenderCamera>(),
            Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Magnificus").GetComponent<CardRenderCamera>(),
            Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Part3").GetComponent<CardRenderCamera>()
        };
        foreach (CardRenderCamera renderCamera in renderCameras)
        {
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
        Card[] cards = new[]
        {
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<Card>(),
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Grimora").GetComponent<Card>(),
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Magnificus").GetComponent<Card>(),
            Resources.Load<GameObject>("Prefabs/Cards/PlayableCard_Part3").GetComponent<Card>(),
        };
        foreach (Card card in cards)
        {
            card.gameObject.SetActive(value: false);
            PaperCardAnimationController paperCardAnim = card.GetComponent<PaperCardAnimationController>();
            GravestoneCardAnimationController gravestoneCardAnim = card.GetComponent<GravestoneCardAnimationController>();
            DiskCardAnimationController diskCardAnim = card.GetComponent<DiskCardAnimationController>();
            WizardCardAnimationController wizardCardAnim = card.GetComponent<WizardCardAnimationController>();
            bool flag1 = paperCardAnim != null;
            bool flag2 = gravestoneCardAnim != null;
            bool flag3 = diskCardAnim != null;
            bool flag4 = wizardCardAnim != null;
            Renderer cardRenderer = flag1 ? paperCardAnim.cardRenderer : flag2 ? gravestoneCardAnim.cardRenderer : flag3 ? diskCardAnim.cardRenderer : flag4 ? wizardCardAnim.cardRenderer : null;
            if (cardRenderer == null)
            {
                continue;
            }
            Transform parent = flag2 ? cardRenderer.transform.parent : cardRenderer.transform;
            GameObject sacrificeMarker = null;
            LerpAlpha sacrificeHoveringMarker = null;
            if (!flag1)
            {
                Card original = cards[0];
                sacrificeMarker = Instantiate(original.GetComponent<PaperCardAnimationController>().sacrificeMarker, parent);
                sacrificeHoveringMarker = Instantiate(original.GetComponent<PaperCardAnimationController>().sacrificeHoveringMarker, parent);
            }
            else
            {
                sacrificeMarker = paperCardAnim.sacrificeMarker;
                sacrificeHoveringMarker = paperCardAnim.sacrificeHoveringMarker;
            }
            if (!flag1)
            {
                paperCardAnim = card.gameObject.AddComponent<PaperCardAnimationController>();
                paperCardAnim.enabled = false;
                paperCardAnim.cardRenderer = cardRenderer;
                paperCardAnim.sacrificeMarker = sacrificeMarker;
                paperCardAnim.sacrificeHoveringMarker = sacrificeHoveringMarker;
            }
            if (!flag2)
            {
                gravestoneCardAnim = card.gameObject.AddComponent<GravestoneCardAnimationController>();
                gravestoneCardAnim.enabled = false;
                gravestoneCardAnim.cardRenderer = cardRenderer;
                gravestoneCardAnim.sacrificeMarker = sacrificeMarker;
                gravestoneCardAnim.sacrificeHoveringMarker = sacrificeHoveringMarker;
            }
            if (!flag3)
            {
                diskCardAnim = card.gameObject.AddComponent<DiskCardAnimationController>();
                diskCardAnim.enabled = false;
                diskCardAnim.cardRenderer = cardRenderer;
                diskCardAnim.sacrificeMarker = sacrificeMarker;
                diskCardAnim.sacrificeHoveringMarker = sacrificeHoveringMarker;
            }
            if (!flag4)
            {
                wizardCardAnim = card.gameObject.AddComponent<WizardCardAnimationController>();
                wizardCardAnim.enabled = false;
                wizardCardAnim.cardRenderer = cardRenderer;
                wizardCardAnim.sacrificeMarker = sacrificeMarker;
                wizardCardAnim.sacrificeHoveringMarker = sacrificeHoveringMarker;
            }
            card.gameObject.SetActive(value: true);
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
        Log.LogInfo("Loaded " + NAME + VERSION);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive)
        {
            return;
        }
        if (Singleton<CardRenderCamera>.Instance != null)
        {
            CardRenderCamera_Part3 = CardRenderCamera_Magnificus = CardRenderCamera_Grimora = CardRenderCamera = Singleton<CardRenderCamera>.Instance;
            Transform parent = Singleton<CardRenderCamera>.Instance.transform.parent;
            string name = Singleton<CardRenderCamera>.Instance.gameObject.name;
            bool flag1 = name.ToLowerInvariant().Contains("grimora");
            bool flag2 = name.ToLowerInvariant().Contains("magnificus");
            bool flag3 = name.ToLowerInvariant().Contains("part3");
            if (flag1 || flag2 || flag3)
            {
                GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera"), parent);
                obj.name = "CardRenderCamera";
                obj.transform.localPosition += Vector3.right * 20f;
                CardRenderCamera = obj.GetComponent<CardRenderCamera>();
            }
            if (!flag1)
            {
                GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Grimora"), parent);
                obj.name = "CardRenderCamera_Grimora";
                obj.transform.localPosition += Vector3.right * 40f;
                CardRenderCamera_Grimora = obj.GetComponent<CardRenderCamera>();
            }
            if (!flag2)
            {
                GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Magnificus"), parent);
                obj.name = "CardRenderCamera_Magnificus";
                obj.transform.localPosition += Vector3.right * 60f;
                CardRenderCamera_Magnificus = obj.GetComponent<CardRenderCamera>();
            }
            if (!flag3)
            {
                GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Part3"), parent);
                obj.name = "CardRenderCamera_Part3";
                obj.transform.localPosition += Vector3.right * 80f;
                CardRenderCamera_Part3 = obj.GetComponent<CardRenderCamera>();
            }
        }
    }
    private static readonly Harmony harmony = new(GUID);
}
