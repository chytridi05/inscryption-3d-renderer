using BepInEx;
using BepInEx.Logging;
using DiskCardGame.Patches;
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
    internal static new class Config
    {
        internal static bool ConstructOnAwake;
    }
    private void Awake() 
    {
        Log = Logger;
        Config.ConstructOnAwake = base.Config.Bind("Card", "Construct On Awake", false, "Toggle whether to construct objects on awake or on switch temple").Value;
        harmony.PatchAll(Assembly.GetExecutingAssembly());
        ModdedResourceManager.OnAwake();
        SceneManager.sceneLoaded += OnSceneLoaded;
        Log.LogInfo("Loaded " + NAME + VERSION);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive)
        {
            return;
        }
        CardRenderCamera_Part3 = CardRenderCamera_Magnificus = CardRenderCamera_Grimora = CardRenderCamera = Singleton<CardRenderCamera>.Instance;
        if (Singleton<CardRenderCamera>.Instance != null)
        {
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
        if (Singleton<TurnManager>.Instance != null && Singleton<BoardManager>.Instance != null)
        {
            Transform parent = Singleton<TurnManager>.Instance.transform.parent;
            WizardPortraitSlotManager portraitSlots = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/3DPortraitSlots").GetComponent<WizardPortraitSlotManager>(), parent);
            // TODO: duplicate portrait slots to 5 in resource manager
            for (int i = 0; i < portraitSlots.playerSlots.Count; i++)
            {
                if (i < Singleton<BoardManager>.Instance.playerSlots.Count)
                {
                    // TODO: set portrait slot transform properly
                    portraitSlots.playerSlots[i].cardSlot = Singleton<BoardManager>.Instance.playerSlots[i];
                }
                else
                {
                    portraitSlots.playerSlots[i].gameObject.SetActive(value: false);
                }
            }
            // TODO: same for opponent slots
        }
    }
    private static readonly Harmony harmony = new(GUID);
}
