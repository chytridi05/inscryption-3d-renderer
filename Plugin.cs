using BepInEx;
using BepInEx.Logging;
using DiskCardGame.Patches;
using HarmonyLib;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiskCardGame;

[BepInPlugin(GUID, NAME, VERSION)]
[BepInDependency("community.inscryption.patch", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("cyantist.inscryption.api", BepInDependency.DependencyFlags.SoftDependency)]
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
    }
    private void Awake() 
    {
        Log = Logger;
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
                CardRenderCamera = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera").GetComponent<CardRenderCamera>(), parent, true);
            }
            if (!flag1)
            {
                CardRenderCamera_Grimora = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Grimora").GetComponent<CardRenderCamera>(), parent, true);
            }
            if (!flag2)
            {
                CardRenderCamera_Magnificus = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Magnificus").GetComponent<CardRenderCamera>(), parent, true);
            }
            if (!flag3)
            {
                CardRenderCamera_Part3 = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Part3").GetComponent<CardRenderCamera>(), parent, true);
            }
        }
        if (Singleton<TurnManager>.Instance != null && Singleton<BoardManager>.Instance != null)
        {
            Transform parent = Singleton<TurnManager>.Instance.transform.parent;
            WizardPortraitSlotManager portraitSlots = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/3DPortraitSlots").GetComponent<WizardPortraitSlotManager>(), parent);
            for (int i = 0; i < portraitSlots.playerSlots.Count; i++)
            {
                if (i >= Singleton<BoardManager>.Instance.playerSlots.Count)
                {
                    portraitSlots.playerSlots[i].gameObject.SetActive(value: false);
                    continue;
                }
                portraitSlots.playerSlots[i].cardSlot = Singleton<BoardManager>.Instance.playerSlots[i];
                Transform renderer1 = portraitSlots.slotBorderRenderers.First(renderer => renderer.transform.parent == portraitSlots.playerSlots[i].transform).transform;
                Transform renderer2 = Singleton<BoardManager>.Instance.playerSlots[i].transform.Find("Quad").GetComponent<Renderer>().transform;
                portraitSlots.playerSlots[i].transform.localScale *= renderer2.TransformVector(Vector3.right).magnitude / renderer1.TransformVector(Vector3.right).magnitude;
                portraitSlots.playerSlots[i].transform.position += renderer2.position - renderer1.position;
            }
            for (int i = 0; i < portraitSlots.opponentSlots.Count; i++)
            {
                if (i >= Singleton<BoardManager>.Instance.opponentSlots.Count)
                {
                    portraitSlots.playerSlots[i].gameObject.SetActive(value: false);
                    continue;
                }
                portraitSlots.opponentSlots[i].cardSlot = Singleton<BoardManager>.Instance.opponentSlots[i];
                Transform renderer1 = portraitSlots.slotBorderRenderers.First(renderer => renderer.transform.parent == portraitSlots.opponentSlots[i].transform).transform;
                Transform renderer2 = Singleton<BoardManager>.Instance.opponentSlots[i].GetComponentInChildren<Renderer>(includeInactive: true).transform;
                portraitSlots.opponentSlots[i].transform.localScale *= renderer2.TransformVector(Vector3.right).magnitude / renderer1.TransformVector(Vector3.right).magnitude;
                portraitSlots.opponentSlots[i].transform.position += renderer2.position - renderer1.position;
            }
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(AscensionSaveData), nameof(AscensionSaveData.NewRun))]
    private static void Debug(AscensionSaveData __instance)
    {
        foreach (string name in new[]
        {
            "Gravedigger",
            "Gravedigger",
            "Gravedigger",
            "FrankNStein",
            "FrankNStein",
            "BatteryBot",
            "BatteryBot",
            "Shieldbot",
            "Sniper",
            "CloserBot",
            "JuniorSage",
            "OrangeMage",
            "RubyGolem",
            "GemFiend",
            "BlueMage",
        })
        {
            CardInfo card = CardLoader.GetCardByName(name);
            card.cost = 0;
            card.bonesCost = 0;
            card.energyCost = 0;
            card.gemsCost = new();
            __instance.currentRun.playerDeck.AddCard(card);
        }
    }
    private static readonly Harmony harmony = new(GUID);
}
