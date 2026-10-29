using BepInEx;
using BepInEx.Logging;
using DiskCardGame.Patches;
using HarmonyLib;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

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
        Card[] original = cards.Select(x => UnityEngine.Object.Instantiate(x)).ToArray();
        for (int i = 0; i < cards.Length; i++)
        {
            if (i != 0)
            {
                PaperCardAnimationController clone = UnityEngine.Object.Instantiate(original[0]).GetComponent<PaperCardAnimationController>();
                clone.GetComponentInChildren<RenderStatsLayer>(includeInactive: true).enabled = false;
                foreach (Renderer renderer in clone.GetComponentsInChildren<Renderer>())
                {
                    renderer.forceRenderingOff = true;
                }
                PaperCardAnimationController anim = cards[i].gameObject.AddComponent<PaperCardAnimationController>();
                anim.enabled = false;
                if (i != 2)
                {
                    while (clone.transform.childCount > 0)
                    {
                        Transform child = clone.transform.GetChild(0);
                        child.SetParent(cards[i].transform, false);
                    }
                }
                else
                {
                    WizardCardAnimationController wizardCardAnim = cards[i].GetComponent<WizardCardAnimationController>();
                    Renderer cardRenderer = anim.cardRenderer;
                    while (wizardCardAnim.cardRenderer.transform.childCount > 0)
                    {
                        Transform child = wizardCardAnim.cardRenderer.transform.GetChild(0);
                        if (anim.cardRenderer.transform.Find(child.gameObject.name) == null)
                        {
                            child.SetParent(anim.cardRenderer.transform, false);
                        }
                        else
                        {
                            UnityEngine.Object.Destroy(child);
                        }
                    }
                }
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(clone), anim);
                UnityEngine.Object.Destroy(clone);
            }
            if (i != 2)
            {
                WizardCardAnimationController anim = cards[i].gameObject.AddComponent<WizardCardAnimationController>();
                anim.enabled = false;
                anim.cardRenderer = cards[i].GetComponent<PaperCardAnimationController>().cardRenderer;
                PaperRenderStatsLayer paperStatsLayer = anim.cardRenderer.GetComponentInChildren<PaperRenderStatsLayer>(includeInactive: true);
                CanvasRenderStatsLayer canvasStatsLayer = paperStatsLayer.gameObject.AddComponent<CanvasRenderStatsLayer>();
                canvasStatsLayer.enabled = false;
                canvasStatsLayer.bendableCardRenderer = paperStatsLayer.bendableCardRenderer;
            }
            else
            {
                WizardCardAnimationController anim = cards[i].GetComponent<WizardCardAnimationController>();
                CanvasRenderStatsLayer canvasStatsLayer = anim.cardRenderer.GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
                PaperRenderStatsLayer paperStatsLayer = canvasStatsLayer.gameObject.AddComponent<PaperRenderStatsLayer>();
                paperStatsLayer.enabled = false;
                paperStatsLayer.bendableCardRenderer = canvasStatsLayer.bendableCardRenderer;
            }
            if (i != 1)
            {
                GravestoneCardAnimationController clone = UnityEngine.Object.Instantiate(original[1]).GetComponent<GravestoneCardAnimationController>();
                clone.GetComponentInChildren<RenderStatsLayer>(includeInactive: true).enabled = false;
                foreach (Renderer renderer in clone.GetComponentsInChildren<Renderer>())
                {
                    renderer.forceRenderingOff = true;
                }
                GravestoneCardAnimationController anim = cards[i].gameObject.AddComponent<GravestoneCardAnimationController>();
                anim.enabled = false;
                while (clone.transform.childCount > 0)
                {
                    Transform child = clone.transform.GetChild(0);
                    child.SetParent(cards[i].transform, false);
                }
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(clone), anim);
                UnityEngine.Object.Destroy(clone);
            }
            if (i != 3)
            {
                DiskCardAnimationController clone = UnityEngine.Object.Instantiate(original[1]).GetComponent<DiskCardAnimationController>();
                clone.GetComponentInChildren<RenderStatsLayer>(includeInactive: true).enabled = false;
                foreach (Renderer renderer in clone.GetComponentsInChildren<Renderer>())
                {
                    renderer.forceRenderingOff = true;
                }
                DiskCardAnimationController anim = cards[i].gameObject.AddComponent<DiskCardAnimationController>();
                anim.enabled = false;
                while (clone.transform.childCount > 0)
                {
                    Transform child = clone.transform.GetChild(0);
                    child.SetParent(cards[i].transform, false);
                }
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(clone), anim);
                UnityEngine.Object.Destroy(clone);
            }
        }
        //foreach (Card card in cards)
        //{
        //    card.gameObject.SetActive(value: false);
        //    if (card.GetComponent<PaperCardAnimationController>() != null)
        //    {
        //    }

        //    CardAnimationController3D anim = card.GetComponents<CardAnimationController3D>().FirstOrDefault(static x => x.cardRenderer != null);
        //    if (anim == null)
        //    {
        //        continue;
        //    }
        //    if (!card.OnAwake(card.GetComponent<PaperCardAnimationController>()))
        //    {
        //        PaperCardAnimationController paperCardAnim = card.gameObject.AddComponent<PaperCardAnimationController>();
        //        paperCardAnim.enabled = false;
        //        paperCardAnim.cardRenderer = anim.cardRenderer;
        //    }
        //    if (!card.OnAwake(card.GetComponent<GravestoneCardAnimationController>()))
        //    {
        //        GravestoneCardAnimationController gravestoneCardAnim = card.gameObject.AddComponent<GravestoneCardAnimationController>();
        //        gravestoneCardAnim.enabled = false;
        //        gravestoneCardAnim.cardRenderer = anim.cardRenderer;
        //    }
        //    if (!card.OnAwake(card.GetComponent<DiskCardAnimationController>()))
        //    {
        //        DiskCardAnimationController diskCardAnim = card.gameObject.AddComponent<DiskCardAnimationController>();
        //        diskCardAnim.enabled = false;
        //        diskCardAnim.cardRenderer = anim.cardRenderer;
        //    }
        //    if (!card.OnAwake(card.GetComponent<WizardCardAnimationController>()))
        //    {
        //        WizardCardAnimationController wizardCardAnim = card.gameObject.AddComponent<WizardCardAnimationController>();
        //        wizardCardAnim.enabled = false;
        //        wizardCardAnim.cardRenderer = anim.cardRenderer;
        //    }
        //    card.gameObject.SetActive(value: true);
        //}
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
