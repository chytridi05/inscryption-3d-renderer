using HarmonyLib;
using Pixelplacement;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for initializing 3d card animation controllers and synchronizing their intended renderer Y positions.
/// </summary>
[HarmonyPatch(typeof(CardAnimationController))]
public static class CardAnimationControllerPatches
{
    [HarmonyPrefix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.Awake))]
    private static bool Awake(CardAnimationController3D __instance)
    {
        if (__instance.GetComponent<CardAnimationControllerManager>() == null)
        {
            __instance.gameObject.AddComponent<CardAnimationControllerManager>();
        }
        return __instance.cardRenderer != null;
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot), typeof(Action) })]
    private static void PlayAttackAnimation(CardAnimationController __instance, bool attackPlayer, CardSlot targetSlot, Action impactCallback)
    {
        if (__instance is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            AudioController.Instance.PlaySound3D("wizard_cast", MixerGroup.TableObjectsSFX, __instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.5f;
            GameObject projectile = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/Wizard3DProjectile"));
            projectile.transform.position = __instance.PlayableCard.Slot.transform.position + Vector3.up * 1f;
            Color color;
            GemType gemType = __instance.Card.Info.gemsCost != null || __instance.Card.Info.gemsCost.Count == 0 ? __instance.Card.Info.gemsCost.First() : (GemType)3;
            switch (gemType)
            {
                default:
                    color = GameColors.Instance.lightGray;
                    break;
                case GemType.Green:
                    color = GameColors.Instance.limeGreen;
                    break;
                case GemType.Orange:
                    color = GameColors.Instance.gold;
                    break;
                case GemType.Blue:
                    color = GameColors.Instance.brightBlue;
                    break;
            }
            projectile.GetComponent<Renderer>().material.color = color;
            Vector3 projectileDestination = targetSlot.transform.position + Vector3.up * 1f;
            if (Singleton<WizardPortraitSlotManager>.Instance != null)
            {
                WizardBattlePortraitSlot projectileTargetSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(targetSlot);
                if (attackPlayer || projectileTargetSlot.WizardPortrait == null)
                {
                    projectileDestination = projectileTargetSlot.transform.position + Vector3.up * 5f * projectileTargetSlot.transform.TransformVector(Vector3.up).magnitude;
                }
                else
                {
                    projectileDestination = projectileTargetSlot.WizardPortrait.ProjectileImpactPoint;
                }
                Tween.Position(projectile.transform, projectileDestination, 0.075f, 0f, Tween.EaseLinear, Tween.LoopType.None, null, delegate
                {
                    __instance.OnAttackImpact();
                    projectileTargetSlot.PlayProjectileImpact(projectileDestination, gemType);
                    Tween.LocalScale(projectile.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn);
                    UnityEngine.Object.Destroy(projectile.gameObject, 0.2f);
                });
            }
            else /// Singleton<WizardPortraitSlotManager>.Instance == null
            {
                Tween.Position(projectile.transform, projectileDestination, 0.075f, 0f, Tween.EaseLinear, Tween.LoopType.None, null, delegate
                {
                    __instance.OnAttackImpact();
                    AudioController.Instance.PlaySound3D("wizard_projectileimpact", MixerGroup.TableObjectsSFX, projectileDestination, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
                    Singleton<CameraEffects>.Instance.Shake(0.08f, 0.25f);
                    Tween.LocalScale(projectile.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn);
                    UnityEngine.Object.Destroy(projectile.gameObject, 0.2f);
                });
            }
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetFaceDown))]
    private static void SetFaceDown(CardAnimationController __instance, bool faceDown, bool immediate = false)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        foreach (CardAnimationController item in manager.anims)
        {
            item.FaceDown = faceDown;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.EnterBoard))]
    private static void EnterBoard(CardAnimationController __instance, float tweenLength, Vector3 startPointOffset)
    {
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController.ExitBoard))]
    private static void ExitBoard(ref CardAnimationController __instance, float tweenLength, Vector3 destinationOffset)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is not DiskCardAnimationController && manager.GetAnim<DiskCardAnimationController>() is DiskCardAnimationController anim3)
        {
            __instance.StartCoroutine(anim3.ClearLatchAbility());
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetCardRendererFlipped))]
    private static void SetCardRendererFlipped(CardAnimationController __instance, bool flipped)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        foreach (CardAnimationController item in manager.anims)
        {
            item.SetCardRendererFlipped(flipped);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.FakeFlipFacedown))]
    private static void FakeFlipFacedown(CardAnimationController __instance, bool immediate = false)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        foreach (CardAnimationController item in manager.anims)
        {
            item.FaceDown = true;
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController.SetMarkedForSacrifice))]
    private static void SetMarkedForSacrifice(CardAnimationController __instance, bool marked)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (marked && __instance.sacrificeMarker == null)
        {
            manager.AddAnim<PaperCardAnimationController>(x =>
            {
                __instance.sacrificeMarker = x.sacrificeMarker;
                __instance.sacrificeHoveringMarker = x.sacrificeHoveringMarker;
            });
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController.SetSacrificeHoverMarkerShown))]
    private static void SetSacrificeHoverMarkerShown(CardAnimationController __instance, bool shown)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (shown && __instance.sacrificeHoveringMarker == null)
        {
            manager.AddAnim<PaperCardAnimationController>(x =>
            {
                __instance.sacrificeMarker = x.sacrificeMarker;
                __instance.sacrificeHoveringMarker = x.sacrificeHoveringMarker;
            });
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.DeactivateSacrificeHoverMarker))]
    private static void DeactivateSacrificeHoverMarker(CardAnimationController __instance)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayRiffleSound))]
    private static void PlayRiffleSound(CardAnimationController __instance)
    {
        if (__instance is WizardCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("card", MixerGroup.CardPaperSFX, __instance.transform.position, 1f, 0f, null, null, new AudioParams.Randomization());
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayQuickRiffleSound))]
    private static void PlayQuickRiffleSound(CardAnimationController __instance)
    {
        if (__instance is WizardCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("cardquick", MixerGroup.CardPaperSFX, __instance.transform.position, 1f, 0f, null, null, new AudioParams.Randomization());
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlaySacrificeSound))]
    private static void PlaySacrificeSound(CardAnimationController __instance)
    {
        if (__instance is not PaperCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("sacrifice_default", MixerGroup.TableObjectsSFX, __instance.transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetSelectedToPlay))]
    private static void SetSelectedToPlay(CardAnimationController __instance, bool selected)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetHovering))]
    private static void SetHovering(CardAnimationController __instance, bool hovering)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (!Config.UsingWizard3DPortraits && __instance is WizardCardAnimationController)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.SetHovering(hovering);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetShielded))]
    private static void SetShielded(CardAnimationController __instance, bool shielded)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (Config.UsingDiskShielded && __instance is not DiskCardAnimationController)
        {
            __instance = manager.AddAnim<DiskCardAnimationController>();
            __instance.SetShielded(shielded);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetOverclocked))]
    private static void SetOverclocked(CardAnimationController __instance, bool overclocked)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (Config.UsingDiskOverclocked && __instance is not DiskCardAnimationController)
        {
            __instance = manager.AddAnim<DiskCardAnimationController>();
            __instance.SetOverclocked(overclocked);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetExplosive))]
    private static void SetExplosive(CardAnimationController __instance, bool explosive)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (Config.UsingDiskExplosive && __instance is not DiskCardAnimationController)
        {
            __instance = manager.AddAnim<DiskCardAnimationController>();
            __instance.SetExplosive(explosive);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetShaking))]
    private static void SetShaking(CardAnimationController __instance, bool shaking)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (!Config.UsingWizard3DPortraits && __instance is WizardCardAnimationController)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.SetShaking(shaking);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ShowLatchAbility))]
    private static void ShowLatchAbility(CardAnimationController __instance)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (Config.UsingDiskLatchAbility && __instance is not DiskCardAnimationController)
        {
            __instance = manager.AddAnim<DiskCardAnimationController>();
            __instance.ShowLatchAbility();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ClearLatchAbility))]
    private static IEnumerator ClearLatchAbility(CardAnimationController __instance)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            yield break;
        }
        if (Config.UsingDiskLatchAbility && __instance is not DiskCardAnimationController)
        {
            __instance = manager.AddAnim<DiskCardAnimationController>();
            yield return __instance.ClearLatchAbility();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayLandOnBoardEffects))]
    private static void PlayLandOnBoardEffects(CardAnimationController __instance)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (Config.UsingPaperDustParticles && __instance is not PaperCardAnimationController)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.PlayLandOnBoardEffects();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlaySacrificeParticles))]
    private static void PlaySacrificeParticles(CardAnimationController __instance)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (Config.UsingPaperSacrificeParticles && __instance is not PaperCardAnimationController)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.PlaySacrificeParticles();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayTransformAnimation))]
    private static void PlayTransformAnimation(CardAnimationController __instance)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is GravestoneCardAnimationController anim2)
        {
            // TODO: implement for gravestone card animation controllers
        }
        else if (__instance is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.PlayTransformAnimation();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayJumpAnimation))]
    private static void PlayJumpAnimation(CardAnimationController __instance)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.PlayJumpAnimation();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayAttackInAirAnimation))]
    private static void PlayAttackInAirAnimation(CardAnimationController __instance)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.PlayAttackInAirAnimation();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayHitAnimation))]
    private static void PlayHitAnimation(CardAnimationController __instance)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.FlipInAir))]
    private static IEnumerator FlipInAir(IEnumerator original, CardAnimationController __instance)
    {
        yield return original;
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            yield break;
        }
        if (__instance is GravestoneCardAnimationController)
        {
            yield return new WaitForSeconds(0.95f);
            __instance.LightNegationEffect();
        }
        else if (__instance is WizardCardAnimationController anim && anim.WizardPortrait == null)
        {
            __instance = manager.AddAnim<PaperCardAnimationController>();
            __instance.FlipInAir();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayDeathAnimation))]
    private static void PlayDeathAnimation(CardAnimationController __instance, bool playSound = true)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is not PaperCardAnimationController && manager.GetAnim<PaperCardAnimationController>() is PaperCardAnimationController anim)
        {
            if (anim.fishHookMarker != null)
            {
                anim.fishHookMarker.gameObject.SetActive(value: false);
            }
            RenderStatsLayer componentInChildren = __instance.GetComponentInChildren<PaperRenderStatsLayer>();
            if (componentInChildren != null && componentInChildren is PaperRenderStatsLayer)
            {
                (componentInChildren as PaperRenderStatsLayer).SetBendable(bendable: false);
            }
            anim.deathAnimationStarted = true;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayPermaDeathAnimation))]
    private static void PlayPermaDeathAnimation(CardAnimationController __instance, bool playSound = true)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is not DiskCardAnimationController)
        {
            // TODO: implement for non-disk card animation controllers
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayQueuedDeathAnimation))]
    private static void PlayQueuedDeathAnimation(CardAnimationController __instance, bool playSound = true)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.NonsacrificableAttemptSacrifice))]
    private static void NonsacrificableAttemptSacrifice(CardAnimationController __instance)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.NegationEffect))]
    private static void NegationEffect(CardAnimationController __instance, bool strong)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is WizardCardAnimationController)
        {
            // TODO: implement for wizard card animation controllers
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot) })]
    private static void PlayAttackAnimation(CardAnimationController __instance, bool attackPlayer, CardSlot targetSlot)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.OnAttackImpactKeyframe))]
    private static void OnAttackImpactKeyframe(CardAnimationController __instance, bool attackPlayer)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayFaceDownAnimation))]
    private static void PlayFaceDownAnimation(CardAnimationController __instance, bool faceDown, bool immediate)
    {
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.OnAttackImpact))]
    private static void OnAttackImpact(CardAnimationController __instance)
    {
    }
    [HarmonyPostfix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.SetRendererYPos))]
    private static void SetRendererYPos(CardAnimationController3D __instance, float yPos)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager == null)
        {
            return;
        }
        if (__instance is GiantCardAnimationController || __instance is GiantGravestoneCardAnimationController || __instance is GiantDiskCardAnimationController || __instance is GiantWizardCardAnimationController)
        {
            yPos += 0.52f;
        }
        foreach (CardAnimationController item in manager.anims)
        {
            if (item is CardAnimationController3D item2 && item2 != __instance)
            {
                item2.intendedRendererYPos = yPos;
                if (item2 is GiantCardAnimationController || item2 is GiantGravestoneCardAnimationController || item2 is GiantDiskCardAnimationController || item2 is GiantWizardCardAnimationController)
                {
                    item2.intendedRendererYPos -= 0.52f;
                }
            }
        }
        manager.intendedRendererYPos = yPos;
    }
    /// <summary>
    /// Extension methods for using temple-specific card animation effects across card models.
    /// </summary>
    [HarmonyPatch]
    public static class ExtendedPatches
    {
        [HarmonyTargetMethods]
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(BountyHunter), nameof(BountyHunter.Awake));
            yield return AccessTools.Method(typeof(DiskTalkingCard), nameof(DiskTalkingCard.SetWeaponMesh));
            yield return AccessTools.Method(typeof(FishHookGrab), nameof(FishHookGrab.SetHookTargetSlot));
            yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeStartSniperAbility));
            yield return AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.VisualizeAimSniperAbility));
            yield return AccessTools.Method(typeof(PlayerHand), nameof(PlayerHand.OnCardSelected));
            yield return AccessTools.Method(typeof(Sentry), nameof(Sentry.Awake));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Latch), nameof(Latch.OnPreDeathAnimation)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.ShowCardBlocked)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Sentry), nameof(Sentry.FireAtOpposingSlot)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
        }
        private static IEnumerable<MethodBase> ReplacementMethods()
        {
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
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> codes = instructions.ToList();
            CodeInstruction code = CodeInstruction.CallClosure<Action<CardAnimationController>>(instance =>
            {
                CardAnimationControllerManager manager = instance.GetComponent<CardAnimationControllerManager>();
                if (manager == null)
                {
                    return;
                }
            });
            for (int i = 0; i < codes.Count; i++)
            {
                if ((codes[i].opcode == OpCodes.Call || codes[i].opcode == OpCodes.Callvirt) && codes[i].operand is MethodInfo original)
                {
                    MethodInfo method = ReplacementMethods().FirstOrDefault(x => x.Name == original.Name) as MethodInfo;
                    if (method == null)
                    {
                        continue;
                    }
                    Type[] types = new[] { original.DeclaringType }.Concat(original.GetParameters().Select(p => p.ParameterType)).ToArray();
                    ParameterExpression[] parameters = types.Select((t, i) => Expression.Parameter(t, "arg" + i)).ToArray();
                    codes[i].operand = (CodeInstruction)AccessTools.Method(typeof(Transpilers), nameof(Transpilers.EmitDelegate)).MakeGenericMethod(Expression.GetActionType(types)).Invoke(null, new[]
                    {
                        Expression.Lambda(Expression.GetActionType(types), Expression.Call(
                            AccessTools.Method(typeof(ExtendedPatches), nameof(Dispatch)),
                            Expression.Constant(original),
                            Expression.Constant(method),
                            Expression.Convert(parameters[0], typeof(CardAnimationController)),
                            Expression.NewArrayInit(typeof(object), parameters.Skip(1).Select(p => Expression.Convert(p, typeof(object))))
                        ), parameters).Compile()
                    });
                }
            }
            return codes;
        }
        private static void Dispatch(MethodInfo original, MethodInfo replacement, CardAnimationController instance, object[] args)
        {
            CardAnimationControllerManager manager = instance.GetComponent<CardAnimationControllerManager>();
            if (manager == null)
            {
                original.Invoke(instance, args);
            }
            else
            {
                replacement.Invoke(manager, args);
            }
        }
    }
    /// the following patch is not yet confirmed
    [HarmonyTranspiler, HarmonyPatch(typeof(DiskDriveModSequencer), nameof(DiskDriveModSequencer.ModifyCardSequence), MethodType.Enumerator), HarmonyPatch(typeof(ModifySideDeckSequencer), nameof(ModifySideDeckSequencer.CreateAndInsertCard), MethodType.Enumerator), HarmonyPatch(typeof(PhotographerSnapshotManager), nameof(PhotographerSnapshotManager.ApplySlotState), MethodType.Enumerator)]
    private static IEnumerable<CodeInstruction> ExpandAndContractPatch(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method1 = AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.Expand));
        MethodInfo method2 = AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.Contract));
        CodeInstruction code1 = CodeInstruction.CallClosure<Action<DiskCardAnimationController, bool>>((instance, immediate) =>
        {
            if (instance != null)
            {
                instance.Expand(immediate);
            }
        });
        CodeInstruction code2 = CodeInstruction.CallClosure<Action<DiskCardAnimationController>>((instance) =>
        {
            if (instance != null)
            {
                instance.Contract();
            }
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method1))
            {
                codes[i].opcode = code1.opcode;
                codes[i].operand = code1.operand;
            }
            else if (codes[i].Calls(method2))
            {
                codes[i].opcode = code2.opcode;
                codes[i].operand = code2.operand;
            }
        }
        return codes;
    }
}

