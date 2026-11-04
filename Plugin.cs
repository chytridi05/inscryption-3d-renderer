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
    public const string VERSION = "0.0.2";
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
            if (parent.GetComponentInChildren<WizardPortraitSlotManager>() != null)
            {
                return;
            }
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
                    portraitSlots.opponentSlots[i].gameObject.SetActive(value: false);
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
#if DEBUG
    private void Update()
    {
        if (Singleton<BoardManager>.Instance != null)
        {
            if (Input.GetKeyDown(KeyCode.Equals))
            {
                StartCoroutine(LifeManager.Instance.ShowDamageSequence(1, 1, false));
            }
            else if (Input.GetKeyDown(KeyCode.Minus))
            {
                StartCoroutine(LifeManager.Instance.ShowDamageSequence(1, 1, true));
            }
            CardSlot slot = null;
            if (Input.GetKey(KeyCode.Alpha1))
            {
                slot = Singleton<BoardManager>.Instance.playerSlots[0];
            }
            else if (Input.GetKey(KeyCode.Alpha2))
            {
                slot = Singleton<BoardManager>.Instance.playerSlots[1];
            }
            else if (Input.GetKey(KeyCode.Alpha3))
            {
                slot = Singleton<BoardManager>.Instance.playerSlots[2];
            }
            else if (Input.GetKey(KeyCode.Alpha4))
            {
                slot = Singleton<BoardManager>.Instance.playerSlots[3];
            }
            else
            {
                return;
            }
            if (Input.GetKeyDown(KeyCode.Q))
            {
                slot.Card?.Anim.SetFaceDown(!slot.Card.Anim.FaceDown);
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                slot.Card?.Anim.Validate<PaperCardAnimationController>().PlayBloodCostParticles();
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                slot.Card?.Anim.Validate<PaperCardAnimationController>().SetMarkedForFishHook(true);
            }
            else if (Input.GetKeyDown(KeyCode.Z))
            {
                slot.Card?.Anim.NegationEffect(Input.GetKey(KeyCode.LeftShift));
            }
            else if (Input.GetKeyDown(KeyCode.X))
            {
                slot.Card?.Anim.PlayAttackAnimation(Input.GetKey(KeyCode.LeftShift), slot.Card.slot.opposingSlot);
            }
            else if (Input.GetKeyDown(KeyCode.C))
            {
                slot.Card?.Anim.PlayDeathAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.V))
            {
                slot.Card?.Anim.PlaySacrificeParticles();
            }
            else if (Input.GetKeyDown(KeyCode.B))
            {
                slot.Card?.Anim.PlayTransformAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.N))
            {
                slot.Card?.Anim.PlayJumpAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.M))
            {
                slot.Card?.Anim.PlayHitAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.G))
            {
                slot.Card?.Anim.PlayGlitchOutAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.H))
            {
                slot.Card?.Anim.SetHovering(!Input.GetKey(KeyCode.LeftShift));
            }
            else if (Input.GetKeyDown(KeyCode.J))
            {
                slot.Card?.Anim.SetShielded(!Input.GetKey(KeyCode.LeftShift));
            }
            else if (Input.GetKeyDown(KeyCode.K))
            {
                slot.Card?.Anim.SetOverclocked(!Input.GetKey(KeyCode.LeftShift));
            }
            else if (Input.GetKeyDown(KeyCode.L))
            {
                slot.Card?.Anim.SetExplosive(!Input.GetKey(KeyCode.LeftShift));
            }
            else if (Input.GetKeyDown(KeyCode.Semicolon))
            {
                if (!Input.GetKey(KeyCode.LeftShift))
                {
                    slot.Card?.Anim.ShowLatchAbility();
                }
                else
                {
                    slot.Card?.Anim.ClearLatchAbility();
                }
            }
            else if (Input.GetKeyDown(KeyCode.Comma))
            {
                slot.Card?.Anim.EnterBoard(0.3f, new Vector3(1f, 4f, 3f));
            }
            else if (Input.GetKeyDown(KeyCode.Colon))
            {
                slot.Card?.Anim.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
            }
            else if (Input.GetKeyDown(KeyCode.Slash))
            {
                slot.Card?.Anim.SetMarkedForSacrifice(slot.Card.Anim.sacrificeMarker != null && !slot.Card.Anim.sacrificeMarker.activeSelf);
            }
        }
    }
    [HarmonyPrefix, HarmonyPatch(typeof(AscensionSaveData), nameof(AscensionSaveData.NewRun))]
    private static void Prefix(List<CardInfo> starterDeck)
    {
        starterDeck.AddRange(new[]
        {
            CardLoader.GetCardByName("Gravedigger"),
            CardLoader.GetCardByName("Gravedigger"),
            CardLoader.GetCardByName("Gravedigger"),
            CardLoader.GetCardByName("FrankNStein"),
            CardLoader.GetCardByName("FrankNStein"),
            CardLoader.GetCardByName("BatteryBot"),
            CardLoader.GetCardByName("BatteryBot"),
            CardLoader.GetCardByName("Shieldbot"),
            CardLoader.GetCardByName("Sniper"),
            CardLoader.GetCardByName("CloserBot"),
            CardLoader.GetCardByName("JuniorSage"),
            CardLoader.GetCardByName("OrangeMage"),
            CardLoader.GetCardByName("RubyGolem"),
            CardLoader.GetCardByName("GemFiend"),
            CardLoader.GetCardByName("BlueMage"),
        });
    }
    [HarmonyPostfix, HarmonyPatch(typeof(AscensionSaveData), nameof(AscensionSaveData.NewRun))]
    private static void Postfix(AscensionSaveData __instance)
    {
        foreach (CardInfo item in __instance.currentRun.playerDeck.Cards)
        {
            __instance.currentRun.playerDeck.ModifyCard(item, new()
            {
                bonesCostAdjustment = -item.bonesCost,
                energyCostAdjustment = -item.energyCost,
                nullifyGemsCost = true,
                abilities = new()
                {
                    Ability.DrawCopy
                }
            });
        }
    }
#endif
    private static readonly Harmony harmony = new(GUID);
}
