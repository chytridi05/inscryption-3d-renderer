using HarmonyLib;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Patches for initializing 3d card animation controllers and synchronizing their intended renderer Y positions.
/// </summary>
[HarmonyPatch(typeof(CardAnimationController))]
internal static class CardAnimationControllerPatches
{
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot), typeof(Action) })]
    private static void PlayAttackAnimation(CardAnimationController __instance, bool attackPlayer, CardSlot targetSlot)
    {
        if (__instance is WizardCardAnimationController anim && !WizardBattlePortraitPatches.CanAnimate(anim.WizardPortrait))
        {
            GameObject projectilePrefab = Resources.Load<GameObject>("Prefabs/FinaleMagnificus/Wizard3DProjectile");
            if (targetSlot == null || projectilePrefab == null)
            {
                anim.OnAttackImpact();
                return;
            }
            GameObject source = new("WizardProjectileSource");
            source.SetActive(false);
            source.transform.SetParent(anim.transform);
            source.transform.position = anim.cardRenderer.bounds.center;
            WizardBattle3DPortrait projectile = source.AddComponent<WizardBattle3DPortrait>();
            List<GemType> gemsCost = anim.Card.Info.gemsCost;
            projectile.gemType = gemsCost != null && gemsCost.Count > 0 ? gemsCost[0] : (GemType)3;
            projectile.projectilePrefab = projectilePrefab;
            projectile.projectileSpawnPoint = source.transform;
            projectile.PlayAttackAnimation(anim.OnAttackImpact, attackPlayer, targetSlot);
            projectile.OnFireProjectileKeyframe();
            UnityEngine.Object.Destroy(source, 1f);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetFaceDown))]
    private static void SetFaceDown(CardAnimationController __instance, bool faceDown, bool immediate = false)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.GetComponent<CardAnimationControllerManager>()?.faceDown = faceDown;
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController.ExitBoard))]
    private static void ExitBoard(CardAnimationController __instance, float tweenLength, Vector3 destinationOffset)
    {
        if (__instance is CardAnimationController3D and not DiskCardAnimationController)
        {
            __instance.StartCoroutine(__instance.ClearLatchAbility());
        }
    }
    [HarmonyPrefix, HarmonyPatch(typeof(GravestoneCardAnimationController), nameof(GravestoneCardAnimationController.SetCardRendererFlipped))]
    private static bool GravestoneSetCardRendererFlipped(GravestoneCardAnimationController __instance)
    {
        return __instance.armAnim != null && __instance.damageMarks != null;
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetCardRendererFlipped)), HarmonyPatch(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.SetCardRendererFlipped)), HarmonyPatch(typeof(GravestoneCardAnimationController), nameof(GravestoneCardAnimationController.SetCardRendererFlipped))]
    private static void SetCardRendererFlipped(CardAnimationController __instance, bool flipped)
    {
        if (__instance is CardAnimationController3D && __instance.enabled)
        {
            __instance.GetComponent<CardAnimationControllerManager>()?.flipped = flipped;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.FakeFlipFacedown))]
    private static void FakeFlipFacedown(CardAnimationController __instance, bool immediate = false)
    {
        if (__instance is CardAnimationController3D)
        {
            __instance.GetComponent<CardAnimationControllerManager>()?.faceDown = true;
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController.SetMarkedForSacrifice))]
    private static void SetMarkedForSacrifice(CardAnimationController __instance, bool marked)
    {
        if (__instance is CardAnimationController3D && __instance.sacrificeMarker == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<PaperCardAnimationController>(true, x =>
            {
                __instance.sacrificeMarker = x.sacrificeMarker;
            });
        }
    }
    [HarmonyPrefix, HarmonyPatch(nameof(CardAnimationController.SetSacrificeHoverMarkerShown))]
    private static void SetSacrificeHoverMarkerShown(CardAnimationController __instance, bool shown)
    {
        if (__instance is CardAnimationController3D && __instance.sacrificeHoveringMarker == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<PaperCardAnimationController>(true, x =>
            {
                __instance.sacrificeHoveringMarker = x.sacrificeHoveringMarker;
            });
        }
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
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetHovering))]
    private static void SetHovering(CardAnimationController __instance, bool hovering)
    {
        if (__instance is not WizardCardAnimationController anim || anim.WizardPortrait != null)
        {
            return;
        }
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        manager?.AddAnim<PaperCardAnimationController>(true)?.SetHovering(hovering);
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetShielded))]
    private static void SetShielded(CardAnimationController __instance, bool shielded)
    {
        if (Config.UsingDiskShielded && __instance is CardAnimationController3D and not DiskCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<DiskCardAnimationController>(true)?.SetShielded(shielded);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetOverclocked))]
    private static void SetOverclocked(CardAnimationController __instance, bool overclocked)
    {
        if (Config.UsingDiskOverclocked && __instance is CardAnimationController3D and not DiskCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<DiskCardAnimationController>(true)?.SetOverclocked(overclocked);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.SetExplosive))]
    private static void SetExplosive(CardAnimationController __instance, bool explosive)
    {
        if (Config.UsingDiskExplosive && __instance is CardAnimationController3D and not DiskCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            var disk = manager?.AddAnim<DiskCardAnimationController>(true);
            if (disk == null || disk.fuseParent == null)
                return;

            // The fuse is a child of the hidden disk shell's Top mesh.
            if (explosive)
            {
                foreach (var renderer in disk.fuseParent.GetComponentsInChildren<Renderer>(true))
                    renderer.forceRenderingOff = false;
            }
            disk.SetExplosive(explosive);
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ShowLatchAbility))]
    private static void ShowLatchAbility(CardAnimationController __instance)
    {
        if (Config.UsingDiskLatchAbility && __instance is CardAnimationController3D and not DiskCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<DiskCardAnimationController>(true)?.ShowLatchAbility();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.ClearLatchAbility))]
    private static IEnumerator ClearLatchAbility(IEnumerator original, CardAnimationController __instance)
    {
        yield return original;
        if (Config.UsingDiskLatchAbility && __instance is CardAnimationController3D and not DiskCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            yield return manager?.GetAnim<DiskCardAnimationController>(true)?.ClearLatchAbility();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayLandOnBoardEffects))]
    private static void PlayLandOnBoardEffects(CardAnimationController __instance)
    {
        if (Config.UsingPaperDustParticles && __instance is CardAnimationController3D and not PaperCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<PaperCardAnimationController>(true)?.PlayLandOnBoardEffects();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlaySacrificeParticles))]
    private static void PlaySacrificeParticles(CardAnimationController __instance)
    {
        if (Config.UsingPaperSacrificeParticles && __instance is CardAnimationController3D and not PaperCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<PaperCardAnimationController>(true)?.PlaySacrificeParticles();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayTransformAnimation))]
    private static void PlayTransformAnimation(CardAnimationController __instance)
    {
        if (__instance is GravestoneCardAnimationController)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            // TODO: implement for gravestone card animation controllers
        }
        else if (__instance is WizardCardAnimationController anim && anim.WizardPortrait == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<PaperCardAnimationController>(true)?.PlayTransformAnimation();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayJumpAnimation))]
    private static void PlayJumpAnimation(CardAnimationController __instance)
    {
        if (__instance is WizardCardAnimationController anim && anim.WizardPortrait == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<PaperCardAnimationController>(true)?.PlayJumpAnimation();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayAttackInAirAnimation))]
    private static void PlayAttackInAirAnimation(CardAnimationController __instance)
    {
        if (__instance is WizardCardAnimationController anim && anim.WizardPortrait == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            manager?.AddAnim<PaperCardAnimationController>(true)?.PlayAttackInAirAnimation();
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.FlipInAir))]
    private static IEnumerator FlipInAir(IEnumerator original, CardAnimationController __instance)
    {
        yield return original;
        if (__instance is GravestoneCardAnimationController)
        {
            yield return new WaitForSeconds(0.95f);
            __instance.LightNegationEffect();
        }
        else if (__instance is WizardCardAnimationController anim && anim.WizardPortrait == null)
        {
            CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
            yield return manager?.AddAnim<PaperCardAnimationController>(true)?.FlipInAir();
        }
    }
    [HarmonyPostfix, HarmonyPatch(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.PlayDeathAnimation)), HarmonyPatch(typeof(GravestoneCardAnimationController), nameof(GravestoneCardAnimationController.PlayDeathAnimation)), HarmonyPatch(typeof(WizardCardAnimationController), nameof(WizardCardAnimationController.PlayDeathAnimation))]
    private static void PlayDeathAnimation(CardAnimationController __instance, bool playSound = true)
    {
        CardAnimationControllerManager manager = __instance.GetComponent<CardAnimationControllerManager>();
        if (manager?.GetAnim<PaperCardAnimationController>(true) is PaperCardAnimationController anim)
        {
            if (anim.fishHookMarker != null)
            {
                anim.fishHookMarker.gameObject.SetActive(false);
            }
            PaperRenderStatsLayer componentInChildren = __instance.GetComponentsInChildren<PaperRenderStatsLayer>(true).FirstOrDefault(x => x is not CanvasRenderStatsLayer);
            if (componentInChildren != null)
            {
                componentInChildren.SetBendable(false);
            }
            anim.deathAnimationStarted = true;
        }
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(PaperCardAnimationController), nameof(PaperCardAnimationController.PlayDeathAnimation))]
    private static IEnumerable<CodeInstruction> PlayDeathAnimation(IEnumerable<CodeInstruction> instructions)
    {
        static bool IsPaperStatsLayer(PaperRenderStatsLayer layer) => layer is not CanvasRenderStatsLayer;
        MethodInfo method = AccessTools.Method(typeof(Component), nameof(Component.GetComponentInChildren), Type.EmptyTypes, new[] { typeof(RenderStatsLayer) });
        foreach (CodeInstruction item in instructions)
        {
            if (item.Calls(method))
            {
                yield return new CodeInstruction(OpCodes.Ldc_I4_1).MoveLabelsFrom(item).MoveBlocksFrom(item);
                yield return new CodeInstruction(item.opcode, AccessTools.Method(typeof(Component), nameof(Component.GetComponentsInChildren), new[] { typeof(bool) }, new[] { typeof(PaperRenderStatsLayer) }));
                yield return new CodeInstruction(OpCodes.Ldnull);
                yield return new CodeInstruction(OpCodes.Ldftn, new Func<PaperRenderStatsLayer, bool>(IsPaperStatsLayer).Method);
                yield return new CodeInstruction(OpCodes.Newobj, AccessTools.Constructor(typeof(Func<PaperRenderStatsLayer, bool>), new[] { typeof(object), typeof(IntPtr) }));
                yield return new CodeInstruction(OpCodes.Call, ((Func<IEnumerable<PaperRenderStatsLayer>, Func<PaperRenderStatsLayer, bool>, PaperRenderStatsLayer>)Enumerable.FirstOrDefault<PaperRenderStatsLayer>).Method);
                continue;
            }
            yield return item;
        }
    }
    [HarmonyPostfix, HarmonyPatch(nameof(CardAnimationController.PlayPermaDeathAnimation))]
    private static void PlayPermaDeathAnimation(CardAnimationController __instance, bool playSound = true)
    {
        if (__instance is PaperCardAnimationController or GravestoneCardAnimationController
            || __instance is WizardCardAnimationController wizard && wizard.WizardPortrait == null)
        {
            AnimationClip clip = Resources.Load<AnimationClip>("Animation/Cards/DiskCards/diskcard_permadie");
            if (clip != null && __instance.isActiveAndEnabled)
            {
                __instance.StartCoroutine(PlayPermaDeathWindup(__instance, clip, playSound));
                return;
            }
        }
        if (__instance is not DiskCardAnimationController)
        {
            __instance.PlayDeathAnimation(playSound);
        }
    }
    private static IEnumerator PlayPermaDeathWindup(CardAnimationController controller, AnimationClip clip, bool playSound)
    {
        const float holdStart = 50f / 60f;
        const float holdEnd = 64f / 60f;
        Transform card = controller.transform;
        Vector3 origin = card.localPosition;
        // Sample only the Disk root motion, isolated from the active model and its Animator.
        GameObject sample = new("DiskPermadeathMotion");
        sample.transform.SetParent(card, false);
        float started = Time.time;
        while (true)
        {
            float elapsed = Time.time - started;
            clip.SampleAnimation(sample, Mathf.Min(elapsed, holdStart));
            card.localPosition = origin + card.localRotation * Vector3.Scale(card.localScale, sample.transform.localPosition);
            if (elapsed >= holdStart)
            {
                break;
            }
            yield return null;
        }
        UnityEngine.Object.Destroy(sample);
        float remaining = holdEnd - (Time.time - started);
        if (remaining > 0f)
        {
            yield return new WaitForSeconds(remaining);
        }
        controller.PlayDeathAnimation(playSound);
    }
    [HarmonyPrefix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.Awake))]
    private static bool Awake(CardAnimationController3D __instance)
    {
        return __instance != null && __instance.cardRenderer != null;
    }
    [HarmonyPostfix, HarmonyPatch(typeof(CardAnimationController3D), nameof(CardAnimationController3D.NegationEffect))]
    private static void NegationEffect(CardAnimationController __instance, bool strong)
    {
        if (__instance is WizardCardAnimationController)
        {
            // TODO: implement for wizard card animation controllers
        }
    }
    [HarmonyPrefix, HarmonyPatch(typeof(WizardCardAnimationController), nameof(WizardCardAnimationController.PlayHitAnimation))]
    private static bool WizardPlayHitAnimation(WizardCardAnimationController __instance)
    {
        if (WizardBattlePortraitPatches.CanAnimate(__instance.WizardPortrait))
        {
            return true;
        }
        if (__instance.PlayableCard != null && !__instance.PlayableCard.Dead && __instance.Anim != null && __instance.Anim.isActiveAndEnabled)
        {
            __instance.Anim.SetTrigger("take_hit");
        }
        return false;
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.PlayHitAnimation)), HarmonyPriority(Priority.Low)]
    private static IEnumerable<CodeInstruction> DiskPlayHitAnimation(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        List<CodeInstruction> list = instructions.ToList();
        for (int i = 0; i < list.Count; i++)
        {
            if ((list[i].opcode != OpCodes.Call && list[i].opcode != OpCodes.Callvirt) || !(list[i].operand is MethodInfo info) || info.IsStatic || info.DeclaringType == null || !typeof(TableVisualEffectsManager).IsAssignableFrom(info.DeclaringType))
            {
                yield return list[i];
                continue;
            }
            if (i > 0 && (list[i - 1].opcode == OpCodes.Constrained || list[i - 1].opcode == OpCodes.Tailcall || list[i - 1].opcode == OpCodes.Readonly || list[i - 1].opcode == OpCodes.Volatile || list[i - 1].opcode == OpCodes.Unaligned))
            {
                yield return list[i];
                continue;
            }
            if (list[i].blocks.Count > 0)
            {
                yield return list[i];
                continue;
            }
            ParameterInfo[] parameters = info.GetParameters();
            Type returnType = info.ReturnType;
            if (info.ContainsGenericParameters || parameters.Any(p => p.ParameterType.IsByRef || p.ParameterType.IsPointer || p.ParameterType.ContainsGenericParameters) || returnType.IsByRef || returnType.IsPointer || returnType.ContainsGenericParameters)
            {
                yield return list[i];
                continue;
            }
            Label invoke = generator.DefineLabel();
            Label end = generator.DefineLabel();
            LocalBuilder[] locals = parameters.Select(p => generator.DeclareLocal(p.ParameterType)).ToArray();
            yield return new CodeInstruction(OpCodes.Nop)
            {
                labels = list[i].labels
            };
            for (int j = locals.Length - 1; j >= 0; j--)
            {
                yield return new CodeInstruction(OpCodes.Stloc, locals[j]);
            }
            yield return new CodeInstruction(OpCodes.Dup);
            yield return new CodeInstruction(OpCodes.Brtrue, invoke);
            yield return new CodeInstruction(OpCodes.Pop);
            if (returnType != typeof(void))
            {
                if (returnType.IsValueType)
                {
                    LocalBuilder result = generator.DeclareLocal(returnType);
                    yield return new CodeInstruction(OpCodes.Ldloca, result);
                    yield return new CodeInstruction(OpCodes.Initobj, returnType);
                    yield return new CodeInstruction(OpCodes.Ldloc, result);
                }
                else
                {
                    yield return new CodeInstruction(OpCodes.Ldnull);
                }
            }
            yield return new CodeInstruction(OpCodes.Br, end);
            yield return new CodeInstruction(OpCodes.Nop)
            {
                labels = { invoke }
            };
            for (int j = 0; j < locals.Length; j++)
            {
                yield return new CodeInstruction(OpCodes.Ldloc, locals[j]);
            }
            yield return new CodeInstruction(list[i])
            {
                labels = new()
            };
            yield return new CodeInstruction(OpCodes.Nop)
            {
                labels = { end }
            };
        }
    }
    [HarmonyTranspiler, HarmonyPatch(typeof(GravestoneCardAnimationController), nameof(GravestoneCardAnimationController.PlayDeathAnimation)), HarmonyPatch(typeof(GravestoneCardAnimationController), "<PlayDeathAnimation>b__10_0")]
    private static IEnumerable<CodeInstruction> GravestonePlayDeathAnimation(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo method1 = AccessTools.PropertyGetter(typeof(CardAnimationController), nameof(CardAnimationController.PlayableCard));
        MethodInfo method2 = AccessTools.PropertyGetter(typeof(UnityEngine.Random), "value");
        foreach (CodeInstruction item in instructions)
        {
            yield return item;
            if (item.Calls(method1))
            {
                item.operand = AccessTools.PropertyGetter(typeof(CardAnimationController), nameof(CardAnimationController.Card));
            }
            else if (item.Calls(method2))
            {
                yield return new CodeInstruction(OpCodes.Pop);
                yield return new CodeInstruction(OpCodes.Ldc_R4, 1f);
            }
        }
    }
}