using HarmonyLib;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.ExceptionServices;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for initializing 3d card animation controllers and synchronizing their intended renderer Y positions.
/// </summary>
[HarmonyPatch(typeof(CardAnimationController))]
internal static class CardAnimationControllerPatches
{
    [HarmonyPostfix, HarmonyPatch("PlayAttackAnimation", new[] { typeof(bool), typeof(CardSlot), typeof(Action) })]
    private static void PlayAttackAnimation(CardAnimationController __instance)
    {
        if (__instance is WizardCardAnimationController anim && anim.WizardPortrait.anim == __instance.GetComponent<Animator>())
        {
            anim.WizardPortrait.OnFireProjectileKeyframe();
        }
    }
    [HarmonyPostfix, HarmonyPatch("SetFaceDown")]
    private static void SetFaceDown(CardAnimationController __instance, bool faceDown, bool immediate = false)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.FaceDown = faceDown;
    }
    [HarmonyPrefix, HarmonyPatch("ExitBoard")]
    private static void ExitBoard(CardAnimationController __instance, float tweenLength, Vector3 destinationOffset)
    {
        if (__instance is DiskCardAnimationController)
        {
            return;
        }
        __instance.StartCoroutine(__instance.ClearLatchAbility());
    }
    [HarmonyPostfix, HarmonyPatch("SetCardRendererFlipped")]
    private static void SetCardRendererFlipped(CardAnimationController __instance, bool flipped)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.SetCardRendererFlipped(flipped);
    }
    [HarmonyPostfix, HarmonyPatch("FakeFlipFacedown")]
    private static void FakeFlipFacedown(CardAnimationController __instance, bool immediate = false)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.FaceDown = true;
    }
    [HarmonyPrefix, HarmonyPatch("SetMarkedForSacrifice")]
    private static void SetMarkedForSacrifice(CardAnimationController __instance, bool marked)
    {
        if (!marked || __instance.sacrificeMarker != null)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true, x =>
        {
            __instance.sacrificeMarker = x.sacrificeMarker;
        });
    }
    [HarmonyPrefix, HarmonyPatch("SetSacrificeHoverMarkerShown")]
    private static void SetSacrificeHoverMarkerShown(CardAnimationController __instance, bool shown)
    {
        if (!shown || __instance.sacrificeHoveringMarker != null)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true, x =>
        {
            __instance.sacrificeHoveringMarker = x.sacrificeHoveringMarker;
        });
    }
    [HarmonyPostfix, HarmonyPatch("PlayRiffleSound")]
    private static void PlayRiffleSound(CardAnimationController __instance)
    {
        if (__instance is WizardCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("card", MixerGroup.CardPaperSFX, __instance.transform.position, 1f, 0f, null, null, new AudioParams.Randomization());
        }
    }
    [HarmonyPostfix, HarmonyPatch("PlayQuickRiffleSound")]
    private static void PlayQuickRiffleSound(CardAnimationController __instance)
    {
        if (__instance is WizardCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("cardquick", MixerGroup.CardPaperSFX, __instance.transform.position, 1f, 0f, null, null, new AudioParams.Randomization());
        }
    }
    [HarmonyPostfix, HarmonyPatch("PlaySacrificeSound")]
    private static void PlaySacrificeSound(CardAnimationController __instance)
    {
        if (__instance is not PaperCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("sacrifice_default", MixerGroup.TableObjectsSFX, __instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
        }
    }
    [HarmonyPostfix, HarmonyPatch("SetHovering")]
    private static void SetHovering(CardAnimationController __instance, bool hovering)
    {
        if (__instance is not WizardCardAnimationController anim || anim.WizardPortrait != null)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true).SetHovering(hovering);
    }
    [HarmonyPostfix, HarmonyPatch("SetShielded")]
    private static void SetShielded(CardAnimationController __instance, bool shielded)
    {
        if (!Config.UsingDiskShielded || __instance is DiskCardAnimationController)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<DiskCardAnimationController>(true).SetShielded(shielded);
    }
    [HarmonyPostfix, HarmonyPatch("SetOverclocked")]
    private static void SetOverclocked(CardAnimationController __instance, bool overclocked)
    {
        if (!Config.UsingDiskOverclocked || __instance is DiskCardAnimationController)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<DiskCardAnimationController>(true).SetOverclocked(overclocked);
    }
    [HarmonyPostfix, HarmonyPatch("SetExplosive")]
    private static void SetExplosive(CardAnimationController __instance, bool explosive)
    {
        if (!Config.UsingDiskExplosive || __instance is DiskCardAnimationController)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<DiskCardAnimationController>(true).SetExplosive(explosive);
    }
    [HarmonyPostfix, HarmonyPatch("ShowLatchAbility")]
    private static void ShowLatchAbility(CardAnimationController __instance)
    {
        if (!Config.UsingDiskLatchAbility || __instance is DiskCardAnimationController)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<DiskCardAnimationController>(true).ShowLatchAbility();
    }
    [HarmonyPostfix, HarmonyPatch("ClearLatchAbility")]
    private static IEnumerator ClearLatchAbility(IEnumerator original, CardAnimationController __instance)
    {
        yield return original;
        if (!Config.UsingDiskLatchAbility || __instance is DiskCardAnimationController)
        {
            yield break;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        yield return manager.GetAnim<DiskCardAnimationController>(true)?.ClearLatchAbility();
    }
    [HarmonyPostfix, HarmonyPatch("PlayLandOnBoardEffects")]
    private static void PlayLandOnBoardEffects(CardAnimationController __instance)
    {
        if (!Config.UsingPaperDustParticles || __instance is PaperCardAnimationController)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true).PlayLandOnBoardEffects();
    }
    [HarmonyPostfix, HarmonyPatch("PlaySacrificeParticles")]
    private static void PlaySacrificeParticles(CardAnimationController __instance)
    {
        if (!Config.UsingPaperSacrificeParticles || __instance is PaperCardAnimationController)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true).PlaySacrificeParticles();
    }
    [HarmonyPostfix, HarmonyPatch("PlayTransformAnimation")]
    private static void PlayTransformAnimation(CardAnimationController __instance)
    {
        if (__instance is GravestoneCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
            // TODO: implement for gravestone card animation controllers
        }
        else if (__instance is WizardCardAnimationController anim && anim.WizardPortrait == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
            manager.AddAnim<PaperCardAnimationController>(true).PlayTransformAnimation();
        }
    }
    [HarmonyPostfix, HarmonyPatch("PlayJumpAnimation")]
    private static void PlayJumpAnimation(CardAnimationController __instance)
    {
        if (__instance is not WizardCardAnimationController anim || anim.WizardPortrait != null)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true).PlayJumpAnimation();
    }
    [HarmonyPostfix, HarmonyPatch("PlayAttackInAirAnimation")]
    private static void PlayAttackInAirAnimation(CardAnimationController __instance)
    {
        if (__instance is not WizardCardAnimationController anim || anim.WizardPortrait != null)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true).PlayAttackInAirAnimation();
    }
    [HarmonyPostfix, HarmonyPatch("PlayHitAnimation")]
    private static void PlayHitAnimation(CardAnimationController __instance)
    {
        if (__instance is not WizardCardAnimationController anim || anim.WizardPortrait != null)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        manager.AddAnim<PaperCardAnimationController>(true).PlayHitAnimation();
    }
    [HarmonyPostfix, HarmonyPatch("FlipInAir")]
    private static IEnumerator FlipInAir(IEnumerator original, CardAnimationController __instance)
    {
        yield return original;
        if (__instance is WizardCardAnimationController)
        {
            yield return new WaitForSeconds(0.95f);
            __instance.LightNegationEffect();
        }
        else if (__instance is WizardCardAnimationController anim && anim.WizardPortrait == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
            yield return manager.AddAnim<PaperCardAnimationController>(true).FlipInAir();
        }
    }
    [HarmonyPostfix, HarmonyPatch("PlayDeathAnimation")]
    private static void PlayDeathAnimation(CardAnimationController __instance, bool playSound = true)
    {
        if (__instance is PaperCardAnimationController)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>() ?? __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        if (manager.GetAnim<PaperCardAnimationController>() is PaperCardAnimationController anim)
        {
            if (anim.fishHookMarker != null)
            {
                anim.fishHookMarker.gameObject.SetActive(value: false);
            }
            PaperRenderStatsLayer componentInChildren = __instance.GetComponentInChildren<PaperRenderStatsLayer>();
            if (componentInChildren != null)
            {
                componentInChildren.SetBendable(bendable: false);
            }
            anim.deathAnimationStarted = true;
        }
    }
    [HarmonyPostfix, HarmonyPatch("PlayPermaDeathAnimation")]
    private static void PlayPermaDeathAnimation(CardAnimationController __instance, bool playSound = true)
    {
        if (__instance is DiskCardAnimationController)
        {
            return;
        }
        __instance.PlayDeathAnimation(playSound);
        // TODO: implement for non-disk card animation controllers
    }
    [HarmonyPostfix, HarmonyPatch("NegationEffect")]
    private static void NegationEffect(CardAnimationController __instance, bool playSound = true)
    {
        if (__instance is not WizardCardAnimationController)
        {
            return;
        }
        // TODO: implement for wizard card animation controllers
    }
    [HarmonyPrefix, HarmonyPatch(typeof(WizardCardAnimationController), "PlayAttackAnimation"), HarmonyPatch(typeof(WizardCardAnimationController), "PlayHitAnimation")]
    private static void PlayAttackAnimation(WizardCardAnimationController __instance)
    {
        if (__instance.WizardPortrait == null)
        {
            GameObject obj = new("Wizard3DPortrait");
            obj.SetActive(false);
            __instance.WizardPortrait = obj.AddComponent<WizardBattle3DPortrait>();
            __instance.WizardPortrait.gemType = __instance.Card.Info.gemsCost != null && __instance.Card.Info.gemsCost.Count != 0 ? __instance.Card.Info.gemsCost.First() : (GemType)3;
            __instance.WizardPortrait.anim = __instance.GetComponent<Animator>();
            __instance.WizardPortrait.projectilePrefab = Resources.Load<GameObject>("Prefabs/FinaleMagnificus/Wizard3DProjectile");
            __instance.WizardPortrait.projectileSpawnPoint = new GameObject("SpawnPoint").transform;
            // TODO: assign proper value to transform.localPosition
            __instance.WizardPortrait.projectileSpawnPoint.SetParent(obj.transform);
            __instance.WizardPortrait.projectileImpactPoint = new GameObject("ImpactPoint").transform;
            // TODO: assign proper value to transform.localPosition
            __instance.WizardPortrait.projectileImpactPoint.SetParent(obj.transform);
            if (__instance.PlayableCard != null && __instance.PlayableCard.OnBoard)
            {
                WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(__instance.PlayableCard.Slot);
                portraitSlot.WizardPortrait = __instance.WizardPortrait;
            }
            obj.transform.SetParent(__instance.transform);
        }
    }
    [HarmonyPrefix, HarmonyPatch(typeof(CardAnimationController3D), "Awake")]
    private static bool Awake(CardAnimationController3D __instance)
    {
        if (__instance.GetComponent<CardAnimationControllerManager>() == null) // TODO: do lazy initialization and remove this line finally
        {
            __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        }
        return __instance != null && __instance.cardRenderer != null;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(DiskCardAnimationController), "PlayHitAnimation")]
    private static IEnumerable<CodeInstruction> PlayHitAnimation(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo method = AccessTools.Method(typeof(TableVisualEffectsManager), nameof(TableVisualEffectsManager.ThumpTable));
        CodeInstruction code1 = CodeInstruction.CallClosure<Action<TableVisualEffectsManager, float>>((instance, intensity) =>
        {
            if (instance != null)
            {
                instance.ThumpTable(intensity);
            }
        });
        foreach (CodeInstruction code in instructions)
        {
            if (code.Calls(method))
            {
                code.opcode = code1.opcode;
                code.operand = code1.operand;
            }
            yield return code;
        }
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(GravestoneCardAnimationController), "PlayDeathAnimation"), HarmonyPatch(typeof(GravestoneCardAnimationController), "<PlayDeathAnimation>b__10_0")]
    private static IEnumerable<CodeInstruction> PlayDeathAnimation(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo method1 = AccessTools.PropertyGetter(typeof(CardAnimationController), nameof(CardAnimationController.PlayableCard));
        MethodInfo method2 = AccessTools.PropertyGetter(typeof(CardAnimationController), nameof(CardAnimationController.Card));
        MethodInfo method3 = AccessTools.PropertyGetter(typeof(UnityEngine.Random), nameof(UnityEngine.Random.value));
        CodeInstruction code1 = CodeInstruction.CallClosure<Func<float>>(() =>
        {
            return 1f;
        });
        foreach (CodeInstruction code in instructions)
        {
            if (code.Calls(method1))
            {
                code.operand = method2;
            }
            else if (code.Calls(method3))
            {
                code.opcode = code1.opcode;
                code.operand = code1.operand;
            }
            yield return code;
        }
    }
    [HarmonyPatch]
    private static class MainPatches
    {
        private static readonly Dictionary<MethodBase, MethodInfo> replacements = new();

        [HarmonyTargetMethods]
        private static IEnumerable<MethodBase> TargetMethods()
        {
            Type[] types = new[]
            {
                typeof(CardAnimationController),
                typeof(CardAnimationController3D),
                typeof(PaperCardAnimationController),
                typeof(GravestoneCardAnimationController),
                typeof(DiskCardAnimationController),
                typeof(WizardCardAnimationController),
                typeof(GiantCardAnimationController),
                typeof(GiantGravestoneCardAnimationController),
                typeof(GiantDiskCardAnimationController),
                typeof(GiantWizardCardAnimationController),
            };
            HashSet<MethodBase> targets = new();
            foreach (MethodInfo replacement in ReplacementMethods())
            {
                Type[] parameters = replacement.GetParameters().Select(p => p.ParameterType).ToArray();
                foreach (Type type in types)
                {
                    MethodInfo original = AccessTools.DeclaredMethod(type, replacement.Name, parameters);
                    if (original == null || !targets.Add(original))
                    {
                        continue;
                    }
                    if (original.ReturnType != replacement.ReturnType)
                    {
                        throw new InvalidOperationException($"Return type mismatch for {original.DeclaringType.FullName}.{original.Name}");
                    }
                    replacements[original] = replacement;
                    yield return original;
                }
            }
        }
        private static IEnumerable<MethodBase> ReplacementMethods()
        {
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot), typeof(Action) });
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetFaceDown));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.EnterBoard));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.ExitBoard));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetCardRendererFlipped));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.FakeFlipFacedown));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetMarkedForSacrifice));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetSacrificeHoverMarkerShown));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.DeactivateSacrificeHoverMarker));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayRiffleSound));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayQuickRiffleSound));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlaySacrificeSound));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetSelectedToPlay));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetHovering));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetShielded));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetOverclocked));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetExplosive));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetShaking));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.ShowLatchAbility));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.ClearLatchAbility));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayLandOnBoardEffects));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlaySacrificeParticles));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayTransformAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayJumpAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayAttackInAirAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayHitAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.FlipInAir));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayDeathAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayPermaDeathAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayQueuedDeathAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.NonsacrificableAttemptSacrifice));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.NegationEffect));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot) });
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.OnAttackImpactKeyframe));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayFaceDownAnimation));
            //yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.OnAttackImpact));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetRendererYPos));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayGlitchOutAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayBloodCostParticles));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetMarkedForFishHook));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SpawnHoloPortrait));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetWeaponMesh));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.ShowWeaponAnim));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.HideWeaponAnim));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.AimWeaponAnim));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.Expand));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.Contract));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetHologramShown));
        }
        [HarmonyPrefix]
        private static MethodInfo Prefix(MethodBase original)
        {
            Type type = ((MethodInfo)original).ReturnType;
            if (type == typeof(void))
            {
                return AccessTools.Method(typeof(MainPatches), nameof(RoutePrefix), new[] { typeof(CardAnimationController), typeof(object[]), typeof(MethodBase), typeof(bool?).MakeByRefType() });
            }
            return AccessTools.FirstMethod(typeof(MainPatches), method => method.Name == nameof(RoutePrefix) && method.IsGenericMethodDefinition).MakeGenericMethod(type);
        }
        private static bool RoutePrefix<T>(CardAnimationController __instance, object[] __args, MethodBase __originalMethod, out bool? __state, out T __result)
        {
            __state = null;
            __result = default;
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            if (manager == null)
            {
                return true;
            }
            __state = manager.patched;
            if (manager.patched)
            {
                manager.patched = false;
                return true;
            }
            MethodInfo original = (MethodInfo)__originalMethod;
            if (IsBaseImplementation(__instance, original))
            {
                return true;
            }
            MethodInfo method = replacements[original];
            manager.patched = true;
            try
            {
                __result = (T)method.Invoke(manager, __args);
            }
            catch (TargetInvocationException exception) when (exception.InnerException != null)
            {
                ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            }
            return false;
        }
        private static bool RoutePrefix(CardAnimationController __instance, object[] __args, MethodBase __originalMethod, out bool? __state) => RoutePrefix<object>(__instance, __args, __originalMethod, out __state, out _);
        [HarmonyFinalizer]
        private static void Finalizer(CardAnimationController __instance, bool? __state)
        {
            if (!__state.HasValue)
            {
                return;
            }
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            if (manager != null)
            {
                manager.patched = __state.Value;
            }
        }
        private static bool IsBaseImplementation(CardAnimationController instance, MethodInfo original)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            if (!original.IsVirtual)
            {
                return false;
            }
            MethodInfo @base = original.GetBaseDefinition();
            for (Type type = instance.GetType(); type != null; type = type.BaseType)
            {
                MethodInfo method = type.GetMethods(flags).FirstOrDefault(method => method.IsVirtual && method.GetBaseDefinition().Equals(@base));
                if (method != null)
                {
                    return !method.Equals(original);
                }
            }
            return false;
        }
    }
    [HarmonyPatch]
    private static class ExtendedPatches
    {
        [HarmonyTargetMethods]
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(BountyHunter), nameof(BountyHunter.Awake));
            yield return AccessTools.Method(typeof(ChessboardEnemyBattleSequencer), nameof(ChessboardEnemyBattleSequencer.GlitchOutCard));
            yield return AccessTools.Method(typeof(DiskTalkingCard), nameof(DiskTalkingCard.SetWeaponMesh));
            yield return AccessTools.Method(typeof(FishHookGrab), nameof(FishHookGrab.SetHookTargetSlot));
            yield return AccessTools.Method(typeof(HologramPortrait), nameof(HologramPortrait.ApplyAppearance));
            yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeStartSniperAbility));
            yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeAimSniperAbility));
            yield return AccessTools.Method(typeof(PlayerHand), nameof(PlayerHand.OnCardSelected));
            yield return AccessTools.Method(typeof(Sentry), nameof(Sentry.Awake));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(DiskDriveModSequencer), nameof(DiskDriveModSequencer.ModifyCardSequence)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Latch), nameof(Latch.OnPreDeathAnimation)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(LeshyGoodbyeBattleSequencer), nameof(LeshyGoodbyeBattleSequencer.EndSceneSequence)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ModifySideDeckSequencer), nameof(ModifySideDeckSequencer.CreateAndInsertCard)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.ShowCardBlocked)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PhotographerSnapshotManager), nameof(PhotographerSnapshotManager.ApplySlotState)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Sentry), nameof(Sentry.FireAtOpposingSlot)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
            foreach (Type type in typeof(TelegrapherBossOpponent).GetNestedTypes(AccessTools.all).Append(typeof(TelegrapherBossOpponent)))
            {
                foreach (MethodInfo method in AccessTools.GetDeclaredMethods(type))
                {
                    if (method.Name.StartsWith($"<{nameof(TelegrapherBossOpponent.SendCardSequence)}>", StringComparison.Ordinal) && PatchProcessor.GetOriginalInstructions(method).Any(code => code.Is(OpCodes.Isinst, typeof(DiskCardAnimationController))))
                    {
                        yield return method;
                    }
                }
            }
        }
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo method = AccessTools.Method(typeof(ExtendedPatches), nameof(Resolve));
            foreach (CodeInstruction code in instructions)
            {
                if (code.opcode == OpCodes.Isinst && code.operand is Type type && (type == typeof(PaperCardAnimationController) || type == typeof(DiskCardAnimationController) || type == typeof(GravestoneCardAnimationController)))
                {
                    code.opcode = OpCodes.Call;
                    code.operand = method.MakeGenericMethod(type);
                }
                yield return code;
            }
        }
        private static T Resolve<T>(CardAnimationController instance) where T : CardAnimationController3D
        {
            if (instance == null)
            {
                return null;
            }
            if (instance is T anim)
            {
                return anim;
            }
            return instance.GetComponent<CardAnimationControllerManager>()?.AddAnim<T>();
        }
    }
}



