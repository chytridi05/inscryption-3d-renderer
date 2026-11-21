global using static DiskCardGame.Plugin;

using BepInEx;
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
    public static CardRenderCamera[] CardRenderCameras { get; private set; }
    private readonly Dictionary<Scene, List<RenderTexture>> snapshotTexturesByScene = new();
    public static new class Config
    {
        public static bool UsingPaperMergeAbilities;
        public static bool UsingPaperTotemAbilities;
        public static bool UsingPaperDustParticles;
        public static bool UsingPaperSacrificeParticles;
        public static bool UsingDiskShielded;
        public static bool UsingDiskOverclocked;
        public static bool UsingDiskExplosive;
        public static bool UsingDiskLatchAbility;
        public static bool UsingWizard3DPortraits;
    }
    private void Awake() 
    {
        Config.UsingPaperMergeAbilities = base.Config.Bind("Renderer", "Using Paper Merge Abilities", true, "Toggle whether to use paper renderer for merge abilities.").Value;
        Config.UsingPaperTotemAbilities = base.Config.Bind("Renderer", "Using Paper Totem Abilities", true, "Toggle whether to use paper renderer for totem abilities.").Value;
        Config.UsingPaperDustParticles = base.Config.Bind("Renderer", "Using Paper Dust Particles", true, "Toggle whether to use paper renderer for dust particles.").Value;
        Config.UsingPaperSacrificeParticles = base.Config.Bind("Renderer", "Using Paper Sacrifice Particles", true, "Toggle whether to use paper renderer for sacrifice particles.").Value;
        Config.UsingDiskShielded = base.Config.Bind("Renderer", "Using Disk Shielded", true, "Toggle whether to use disk renderer for shielded.").Value;
        Config.UsingDiskOverclocked = base.Config.Bind("Renderer", "Using Disk Overclocked", true, "Toggle whether to use disk renderer for overclocked.").Value;
        Config.UsingDiskExplosive = base.Config.Bind("Renderer", "Using Disk Explosive", true, "Toggle whether to use disk renderer for explosive.").Value;
        Config.UsingDiskLatchAbility = base.Config.Bind("Renderer", "Using Disk Latch Ability", true, "Toggle whether to use disk renderer for latch ability.").Value;
        Config.UsingWizard3DPortraits = base.Config.Bind("Renderer", "Using Wizard 3D Portraits", true, "Toggle whether to render wizard 3d portraits on board.").Value;
        ApplyPatches();
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        Logger.LogInfo("Loaded " + NAME + " " + VERSION);
    }
    private static void ApplyPatches()
    {
        AppDomain.CurrentDomain.AssemblyResolve += ResolveEmitAssembly;
        try
        {
            harmony.PatchAll(typeof(Plugin).Assembly);
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveEmitAssembly;
        }
    }
    private static Assembly ResolveEmitAssembly(object sender, ResolveEventArgs args)
    {
        Assembly runtimeAssembly = typeof(object).Assembly;
        return args.RequestingAssembly == typeof(Plugin).Assembly && new AssemblyName(args.Name).Name == "System.Reflection.Emit.ILGeneration" && runtimeAssembly.GetName().Name == "mscorlib" ? runtimeAssembly : null;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive)
        {
            return;
        }
        CardRenderCameras = Enumerable.Repeat(Singleton<CardRenderCamera>.Instance, 4).ToArray();
        if (Singleton<CardRenderCamera>.Instance != null)
        {
            List<RenderTexture> textures = new();
            snapshotTexturesByScene.Add(scene, textures);
            Transform parent = Singleton<CardRenderCamera>.Instance.transform.parent;
            string name = Singleton<CardRenderCamera>.Instance.gameObject.name;
            bool flag1 = name.ToLowerInvariant().Contains("grimora");
            bool flag2 = name.ToLowerInvariant().Contains("part3");
            bool flag3 = name.ToLowerInvariant().Contains("magnificus");
            if (flag1 || flag2 || flag3)
            {
                CardRenderCameras[0] = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera").GetComponent<CardRenderCamera>(), parent);
            }
            if (!flag1)
            {
                CardRenderCameras[1] = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Grimora").GetComponent<CardRenderCamera>(), parent);
            }
            if (!flag2)
            {
                CardRenderCameras[2] = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Part3").GetComponent<CardRenderCamera>(), parent);
            }
            if (!flag3)
            {
                CardRenderCameras[3] = Instantiate(Resources.Load<GameObject>("Prefabs/Cards/CardRenderCamera_Magnificus").GetComponent<CardRenderCamera>(), parent);
            }
            for (int i = 0; i < 4; i++)
            {
                CardRenderCamera renderCamera = CardRenderCameras[i];
                renderCamera.transform.localPosition += Vector3.up * 20f * i;
                CardDisplayer displayer = renderCamera.cardDisplayer;
                if (i == 0)
                {
                    displayer.gemCostTextures = CardRenderCameras[3].cardDisplayer.gemCostTextures;
                }
                else if (i == 3)
                {
                    CardAbilityIcons abilityIcons1 = displayer.GetComponentInChildren<CardAbilityIcons>(true);
                    CardAbilityIcons abilityIcons2 = Instantiate(CardRenderCameras[0].cardDisplayer.GetComponentInChildren<CardAbilityIcons>(true), displayer.transform);
                    foreach (GameObject item in abilityIcons2.defaultIconGroups)
                    {
                        item.transform.SetParent(null);
                        Destroy(item);
                    }
                    abilityIcons1.mergeIcons = abilityIcons2.mergeIcons;
                    abilityIcons1.totemIcons = abilityIcons2.totemIcons;
                    abilityIcons1.emissiveTotemIcons = abilityIcons2.emissiveTotemIcons;
                    abilityIcons1.boonIcon = abilityIcons2.boonIcon;
                    abilityIcons1.emissiveIconMat = abilityIcons2.emissiveIconMat;
                    abilityIcons1.totemIconMat = abilityIcons2.totemIconMat;
                    while (abilityIcons2.transform.childCount > 0)
                    {
                        Transform child = abilityIcons2.transform.GetChild(0);
                        child.SetParent(abilityIcons1.transform, true);
                        foreach (AbilityIconInteractable item in child.GetComponentsInChildren<AbilityIconInteractable>(true))
                        {
                            item.OriginalLocalPosition = item.transform.localPosition;
                        }
                    }
                    Destroy(abilityIcons2.gameObject);
                    displayer.costTextures = CardRenderCameras[0].cardDisplayer.costTextures;
                    displayer.boneCostTextures = CardRenderCameras[0].cardDisplayer.boneCostTextures;
                }
                RenderTexture renderTexture = new(renderCamera.snapshotRenderTexture);
                RenderTexture emissionRenderTexture = new(renderCamera.snapshotEmissionRenderTexture);
                textures.Add(renderTexture);
                textures.Add(emissionRenderTexture);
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
            Logger.LogDebug("Instantiated card render cameras");
        }
        if (Config.UsingWizard3DPortraits && Singleton<BoardManager3D>.Instance != null)
        {
            Transform parent = Singleton<BoardManager3D>.Instance.transform.root;
            if (parent.GetComponentInChildren<WizardPortraitSlotManager>() != null)
            {
                return;
            }
            WizardPortraitSlotManager portraitSlots = Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/3DPortraitSlots").GetComponent<WizardPortraitSlotManager>(), parent);
            for (int i = 0; i < Singleton<BoardManager3D>.Instance.playerSlots.Count; i++)
            {
                while (i >= portraitSlots.playerSlots.Count)
                {
                    WizardBattlePortraitSlot slot = Instantiate(portraitSlots.playerSlots[0], portraitSlots.playerSlots[0].transform.parent);
                    portraitSlots.playerSlots.Add(slot);
                    portraitSlots.slotBorderRenderers.Add(slot.transform.Find("Border").GetComponent<Renderer>());
                }
                portraitSlots.playerSlots[i].cardSlot = Singleton<BoardManager3D>.Instance.playerSlots[i];
                Transform renderer1 = portraitSlots.slotBorderRenderers.Single(x => x.transform.IsChildOf(portraitSlots.playerSlots[i].transform)).transform;
                Transform renderer2 = Singleton<BoardManager3D>.Instance.playerSlots[i].transform.Find("Quad").GetComponent<Renderer>().transform;
                portraitSlots.playerSlots[i].transform.localScale *= renderer2.TransformVector(Vector3.right).magnitude / renderer1.TransformVector(Vector3.right).magnitude;
                portraitSlots.playerSlots[i].transform.position += renderer2.position - renderer1.position;
            }
            for (int i = 0; i < Singleton<BoardManager3D>.Instance.opponentSlots.Count; i++)
            {
                while (i >= portraitSlots.opponentSlots.Count)
                {
                    WizardBattlePortraitSlot slot = Instantiate(portraitSlots.opponentSlots[0], portraitSlots.opponentSlots[0].transform.parent);
                    portraitSlots.opponentSlots.Add(slot);
                    portraitSlots.slotBorderRenderers.Add(slot.transform.Find("Border").GetComponent<Renderer>());
                }
                portraitSlots.opponentSlots[i].cardSlot = Singleton<BoardManager3D>.Instance.opponentSlots[i];
                Transform renderer1 = portraitSlots.slotBorderRenderers.Single(x => x.transform.IsChildOf(portraitSlots.opponentSlots[i].transform)).transform;
                Transform renderer2 = Singleton<BoardManager3D>.Instance.opponentSlots[i].transform.Find("Quad").GetComponent<Renderer>().transform;
                portraitSlots.opponentSlots[i].transform.localScale *= renderer2.TransformVector(Vector3.right).magnitude / renderer1.TransformVector(Vector3.right).magnitude;
                portraitSlots.opponentSlots[i].transform.position += renderer2.position - renderer1.position;
            }
            for (int i = 0; i < Singleton<BoardManager3D>.Instance.playerSlots.Count; i++)
            {
                portraitSlots.playerSlots[i].numberMeshes.AddRange(new[]
                {
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_11"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_14"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_9"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_4"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_16"),
                });
            }
            for (int i = 0; i < Singleton<BoardManager3D>.Instance.opponentSlots.Count; i++)
            {
                portraitSlots.opponentSlots[i].numberMeshes.AddRange(new[]
                {
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_11"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_14"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_9"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_4"),
                    Resources.Load<Mesh>("Art/Assets3D/AbilityIcons3d/Font_16"),
                });
            }
            Logger.LogDebug("Instantiated wizard portrait slot manager");
        }
    }
    private void OnSceneUnloaded(Scene scene)
    {
        if (snapshotTexturesByScene.TryGetValue(scene, out List<RenderTexture> snapshotTextures))
        {
            foreach (RenderTexture texture in snapshotTextures)
            {
                texture.Release();
                Destroy(texture);
            }
            snapshotTexturesByScene.Remove(scene);
        }
    }
#if DEBUG
    // TODO: provide a complete hotkey list for debugging card animations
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
                //slot.Card?.Validate<PaperCardAnimationController>().PlayBloodCostParticles();
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                //slot.Card?.Validate<PaperCardAnimationController>().SetMarkedForFishHook(true);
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
                //slot.Card?.Anim.PlayGlitchOutAnimation();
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
    [HarmonyPostfix, HarmonyPatch(typeof(AscensionSaveData), nameof(AscensionSaveData.NewRun))]
    private static void NewRun(AscensionSaveData __instance)
    {
        foreach (CardInfo card in __instance.currentRun.playerDeck.Cards.ToArray())
        {
            __instance.currentRun.playerDeck.RemoveCard(card);
        }
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Stoat"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Bullfrog"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Wolf"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Gravedigger"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Gravedigger"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("FrankNStein"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Shieldbot"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("Sniper"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("CloserBot"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("JuniorSage"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("OrangeMage"));
        __instance.currentRun.playerDeck.AddCard(CardLoader.GetCardByName("BlueMage"));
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
