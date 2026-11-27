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
    public const string VERSION = "0.3.0";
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
        Config.UsingWizard3DPortraits = base.Config.Bind("Renderer", "Using Wizard 3D Portraits", true, "Use Wizard portraits and slot stats on both sides of non-Magnificus boards.").Value;
        AppDomain.CurrentDomain.AssemblyResolve += ResolveEmitAssembly;
        try
        {
            harmony.PatchAll(typeof(Plugin).Assembly);
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveEmitAssembly;
        }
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
        return args.RequestingAssembly == typeof(Plugin).Assembly && new AssemblyName(args.Name).Name == "System.Reflection.Emit.ILGeneration" && typeof(object).Assembly.GetName().Name == "mscorlib" ? typeof(object).Assembly : null;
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
            if (Singleton<BoardManager3D>.Instance is not MagnificusBoardManager)
            {
                foreach (Renderer border in portraitSlots.slotBorderRenderers)
                {
                    border.forceRenderingOff = true;
                }
                foreach (WizardBattlePortraitSlot slot in portraitSlots.playerSlots.Concat(portraitSlots.opponentSlots))
                {
                    foreach (Renderer edge in slot.glowEdgeRenderers)
                    {
                        edge.forceRenderingOff = true;
                    }
                }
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
    // Key       | Action                             | With Left Shift
    // ----------+------------------------------------+-----------------------------
    // Equals    | Add 1 scale damage to the opponent |
    // Minus     | Add 1 scale damage to the player   |
    // Q         | Flip the card                      |
    // Y         | Play light negation                | Play strong negation
    // F         | Attack the opposing slot           | Play a direct attack
    // G         | Play the death animation           |
    // P         | Play sacrifice particles           |
    // E         | Play the transformation animation  |
    // N         | Play the jump animation            |
    // I         | Play the hit animation             |
    // H         | Start hovering                     | Stop hovering
    // J         | Enable the shield                  | Disable the shield
    // O         | Enable overclock                   | Disable overclock
    // L         | Enable the explosive effect        | Disable the explosive effect
    // Semicolon | Show the latch effect              | Clear the latch effect
    // Comma     | Play the board entry animation     |
    // Period    | Play the board exit animation      |
    // Slash     | Toggle the sacrifice marker        |
    private void Update()
    {
        BoardManager3D boardManager = Singleton<BoardManager3D>.Instance;
        if (Singleton<BoardManager3D>.Instance != null)
        {
            LifeManager lifeManager = LifeManager.Instance;
            if (lifeManager != null)
            {
                if (Input.GetKeyDown(KeyCode.Equals))
                {
                    StartCoroutine(lifeManager.ShowDamageSequence(1, 1, false));
                }
                else if (Input.GetKeyDown(KeyCode.Minus))
                {
                    StartCoroutine(lifeManager.ShowDamageSequence(1, 1, true));
                }
            }
            if (!Input.anyKeyDown)
            {
                return;
            }
            int slotIndex;
            if (Input.GetKey(KeyCode.Alpha1))
            {
                slotIndex = 0;
            }
            else if (Input.GetKey(KeyCode.Alpha2))
            {
                slotIndex = 1;
            }
            else if (Input.GetKey(KeyCode.Alpha3))
            {
                slotIndex = 2;
            }
            else if (Input.GetKey(KeyCode.Alpha4))
            {
                slotIndex = 3;
            }
            else if (Input.GetKey(KeyCode.Alpha5))
            {
                slotIndex = 4;
            }
            else if (Input.GetKey(KeyCode.Alpha6))
            {
                slotIndex = 5;
            }
            else if (Input.GetKey(KeyCode.Alpha7))
            {
                slotIndex = 6;
            }
            else if (Input.GetKey(KeyCode.Alpha8))
            {
                slotIndex = 7;
            }
            else if (Input.GetKey(KeyCode.Alpha9))
            {
                slotIndex = 8;
            }
            else
            {
                slotIndex = -1;
            }
            if (slotIndex >= boardManager.playerSlots.Count)
            {
                return;
            }
            CardSlot slot = slotIndex >= 0 ? boardManager.playerSlots[slotIndex] : GetHoveredDebugSlot(boardManager);
            PlayableCard card = GetDebugSlotCard(slot);
            if (card == null)
            {
                return;
            }
            CardAnimationController anim = card.Anim;
            bool alternate = Input.GetKey(KeyCode.LeftShift);
            if (Input.GetKeyDown(KeyCode.Q))
            {
                anim.SetFaceDown(!anim.FaceDown);
            }
            else if (Input.GetKeyDown(KeyCode.Y))
            {
                anim.NegationEffect(alternate);
            }
            else if (Input.GetKeyDown(KeyCode.F))
            {
                anim.PlayAttackAnimation(alternate, card.Slot.opposingSlot);
            }
            else if (Input.GetKeyDown(KeyCode.G))
            {
                anim.PlayDeathAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.P))
            {
                anim.PlaySacrificeParticles();
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                anim.PlayTransformAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.N))
            {
                anim.PlayJumpAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.I))
            {
                anim.PlayHitAnimation();
            }
            else if (Input.GetKeyDown(KeyCode.H))
            {
                anim.SetHovering(!alternate);
            }
            else if (Input.GetKeyDown(KeyCode.J))
            {
                anim.SetShielded(!alternate);
            }
            else if (Input.GetKeyDown(KeyCode.O))
            {
                anim.SetOverclocked(!alternate);
            }
            else if (Input.GetKeyDown(KeyCode.L))
            {
                anim.SetExplosive(!alternate);
            }
            else if (Input.GetKeyDown(KeyCode.Semicolon))
            {
                if (alternate)
                {
                    StartCoroutine(anim.ClearLatchAbility());
                }
                else
                {
                    anim.ShowLatchAbility();
                }
            }
            else if (Input.GetKeyDown(KeyCode.Comma))
            {
                anim.EnterBoard(0.3f, new Vector3(1f, 4f, 3f));
            }
            else if (Input.GetKeyDown(KeyCode.Period))
            {
                anim.ExitBoard(0.3f, new Vector3(-1f, -1f, 6f));
            }
            else if (Input.GetKeyDown(KeyCode.Slash))
            {
                anim.SetMarkedForSacrifice(anim.sacrificeMarker != null && !anim.sacrificeMarker.activeSelf);
            }
        }
    }
    private static CardSlot GetHoveredDebugSlot(BoardManager3D boardManager)
    {
        InteractionCursor cursor = Singleton<InteractionCursor>.Instance;
        GamepadInputHandler gamepad = Singleton<GamepadInputHandler>.Instance;
        Camera camera = Camera.main;
        if (cursor == null || !cursor.isActiveAndEnabled || cursor.InteractionDisabled || (gamepad != null && gamepad.GamepadMode) || camera == null)
        {
            return null;
        }
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        float closestDistance = camera.farClipPlane;
        CardSlot closestSlot = null;
        if (Physics.Raycast(ray, out RaycastHit hit, closestDistance))
        {
            closestDistance = hit.distance;
            PlayableCard card = hit.transform.GetComponentInParent<PlayableCard>();
            closestSlot = card != null ? GetDebugSlotCard(card.Slot) == card ? card.Slot : null : hit.transform.GetComponentInParent<CardSlot>();
        }
        PlayerHand hand = Singleton<PlayerHand>.Instance;
        if (hand != null)
        {
            foreach (PlayableCard card in hand.CardsInHand)
            {
                if (TryPickDebugCardBox(ray, card, ref closestDistance))
                {
                    closestSlot = null;
                }
            }
        }
        TurnManager turnManager = Singleton<TurnManager>.Instance;
        if (turnManager != null && turnManager.Opponent != null)
        {
            foreach (PlayableCard card in turnManager.Opponent.queuedCards)
            {
                if (card != null && !card.OnBoard && TryPickDebugCardBox(ray, card, ref closestDistance))
                {
                    closestSlot = null;
                }
            }
        }
        WizardPortraitSlotManager portraitManager = Singleton<WizardPortraitSlotManager>.Instance;
        foreach (CardSlot slot in boardManager.AllSlots)
        {
            if (slot == null || !slot.gameObject.activeInHierarchy)
            {
                continue;
            }
            if (TryPickDebugBox(ray, slot.GetComponent<BoxCollider>(), ref closestDistance))
            {
                closestSlot = slot;
            }
            WizardBattlePortraitSlot portraitSlot = portraitManager != null ? portraitManager.GetPortraitSlotForCardSlot(slot) : null;
            if (portraitSlot != null && TryPickDebugRenderers(ray, portraitSlot.queueCard, ref closestDistance))
            {
                closestSlot = null;
            }
            PlayableCard card = GetDebugSlotCard(slot);
            if (card == null)
            {
                continue;
            }
            if (TryPickDebugCardBox(ray, card, ref closestDistance))
            {
                closestSlot = slot;
            }
            if (Patches.WizardBattlePortraitSlotPatches.HasPortraitFor(portraitSlot, card) && TryPickDebugRenderers(ray, portraitSlot.WizardPortrait, ref closestDistance))
            {
                closestSlot = slot;
            }
        }
        return closestSlot != null && boardManager.AllSlots.Contains(closestSlot) ? closestSlot : null;
    }
    private static PlayableCard GetDebugSlotCard(CardSlot slot)
    {
        PlayableCard card = slot != null ? slot.Card : null;
        return card != null && card.gameObject.activeInHierarchy && !card.Dead && card.OnBoard && card.Slot == slot ? card : null;
    }
    private static bool TryPickDebugCardBox(Ray ray, Card card, ref float closestDistance)
    {
        return card != null && card.gameObject.activeInHierarchy && TryPickDebugBox(ray, card.GetComponent<BoxCollider>(), ref closestDistance);
    }
    private static bool TryPickDebugRenderers(Ray ray, Component component, ref float closestDistance)
    {
        if (component == null || !component.gameObject.activeInHierarchy)
        {
            return false;
        }
        bool hit = false;
        foreach (Renderer renderer in component.GetComponentsInChildren<Renderer>())
        {
            if (renderer is MeshRenderer or SkinnedMeshRenderer && renderer.enabled && !renderer.forceRenderingOff && renderer.bounds.IntersectRay(ray, out float distance) && distance >= 0f && distance < closestDistance)
            {
                closestDistance = distance;
                hit = true;
            }
        }
        return hit;
    }
    private static bool TryPickDebugBox(Ray ray, BoxCollider box, ref float closestDistance)
    {
        if (box == null)
        {
            return false;
        }
        Transform transform = box.transform;
        Ray localRay = new(transform.InverseTransformPoint(ray.origin), transform.InverseTransformVector(ray.direction));
        if (!new Bounds(box.center, box.size).IntersectRay(localRay, out float localDistance))
        {
            return false;
        }
        Vector3 point = transform.TransformPoint(localRay.GetPoint(localDistance));
        float distance = Vector3.Dot(point - ray.origin, ray.direction);
        if (distance < 0f || distance >= closestDistance)
        {
            return false;
        }
        closestDistance = distance;
        return true;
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
