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
[HarmonyPatch]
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
                CardRenderCamera = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera").GetComponent<CardRenderCamera>(), parent);
            }
            if (!flag1)
            {
                CardRenderCamera_Grimora = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Grimora").GetComponent<CardRenderCamera>(), parent);
            }
            if (!flag2)
            {
                CardRenderCamera_Magnificus = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Magnificus").GetComponent<CardRenderCamera>(), parent);
            }
            if (!flag3)
            {
                CardRenderCamera_Part3 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Part3").GetComponent<CardRenderCamera>(), parent);
            }
        }
        if (Singleton<TurnManager>.Instance != null && Singleton<BoardManager>.Instance != null)
        {
            Transform parent = Singleton<TurnManager>.Instance.transform.parent;
            WizardPortraitSlotManager portraitSlots = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/3DPortraitSlots").GetComponent<WizardPortraitSlotManager>(), parent);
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
    [HarmonyPostfix, HarmonyPatch(typeof(AscensionSaveData), nameof(AscensionSaveData.NewRun))]
    private static void NewRun(AscensionSaveData __instance)
    {
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Gravedigger"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Gravedigger"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Draugr"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Zombie"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("FrankNStein"));
    }
    private static readonly Harmony harmony = new(GUID);
}
