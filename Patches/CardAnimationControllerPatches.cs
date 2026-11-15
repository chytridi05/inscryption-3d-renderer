using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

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
    [HarmonyPatch]
    public static class MainPatches
    {
        [HarmonyTargetMethods]
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot), typeof(Action) });
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetFaceDown));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.EnterBoard));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.ExitBoard));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetCardRendererFlipped));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.FakeFlipFacedown));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetMarkedForSacrifice));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetSacrificeHoverMarkerShown));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.DeactivateSacrificeHoverMarker));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayRiffleSound));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayQuickRiffleSound));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlaySacrificeSound));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetSelectedToPlay));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetHovering));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetShielded));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetOverclocked));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetExplosive));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.SetShaking));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.ShowLatchAbility));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.ClearLatchAbility));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayLandOnBoardEffects));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlaySacrificeParticles));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayTransformAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayJumpAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayAttackInAirAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayHitAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.FlipInAir));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayDeathAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayPermaDeathAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayQueuedDeathAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.NonsacrificableAttemptSacrifice));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.NegationEffect));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot) });
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.OnAttackImpactKeyframe));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.PlayFaceDownAnimation));
            yield return AccessTools.Method(typeof(CardAnimationController), nameof(CardAnimationController.OnAttackImpact));
            yield return AccessTools.Method(typeof(CardAnimationController3D), nameof(CardAnimationController3D.SetRendererYPos));
            yield return AccessTools.Method(typeof(CardAnimationController3D), nameof(CardAnimationController3D.NegationEffect));
            yield return AccessTools.Method(typeof(CardAnimationController3D), nameof(CardAnimationController3D.PlayFaceDownAnimation));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.SpawnHoloPortrait));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.SetWeaponMesh));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.ShowWeaponAnim));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.HideWeaponAnim));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.AimWeaponAnim));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.Expand));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.Contract));
            yield return AccessTools.Method(typeof(DiskCardAnimationController), nameof(DiskCardAnimationController.SetHologramShown));
            // TODO: complete target methods here
        }
        private static IEnumerable<MethodBase> ReplacementMethods()
        {
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot), typeof(Action) });
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetFaceDown));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.EnterBoard));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.ExitBoard));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetCardRendererFlipped));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.FakeFlipFacedown));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetMarkedForSacrifice));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetSacrificeHoverMarkerShown));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.DeactivateSacrificeHoverMarker));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayRiffleSound));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayQuickRiffleSound));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlaySacrificeSound));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetSelectedToPlay));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetHovering));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetShielded));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetOverclocked));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetExplosive));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.SetShaking));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.ShowLatchAbility));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.ClearLatchAbility));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayLandOnBoardEffects));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlaySacrificeParticles));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayTransformAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayJumpAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayAttackInAirAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayHitAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.FlipInAir));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayDeathAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayPermaDeathAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayQueuedDeathAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.NonsacrificableAttemptSacrifice));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.NegationEffect));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayAttackAnimation), new[] { typeof(bool), typeof(CardSlot) });
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.OnAttackImpactKeyframe));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.PlayFaceDownAnimation));
            yield return AccessTools.Method(typeof(CardAnimationControllerManager), nameof(CardAnimationControllerManager.OnAttackImpact));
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
            MethodInfo method = AccessTools.Method(typeof(CardAnimationControllerManager), original.Name, original.GetParameters().Select(p => p.ParameterType).ToArray());
            if (method == null)
            {
                throw new MissingMethodException(typeof(CardAnimationControllerManager).FullName, original.Name);
            }
            manager.patched = true;
            __result = (T)method.Invoke(manager, __args);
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
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(DiskDriveModSequencer), nameof(DiskDriveModSequencer.ModifyCardSequence)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Latch), nameof(Latch.OnPreDeathAnimation)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ModifySideDeckSequencer), nameof(ModifySideDeckSequencer.CreateAndInsertCard)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Part3CombatPhaseManager), nameof(Part3CombatPhaseManager.ShowCardBlocked)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PhotographerSnapshotManager), nameof(PhotographerSnapshotManager.ApplySlotState)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Sentry), nameof(Sentry.FireAtOpposingSlot)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Tutorial1BattleSequencer), nameof(Tutorial1BattleSequencer.WaitForViewChange)));
        }
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo method = AccessTools.Method(typeof(ExtendedPatches), nameof(Resolve));
            foreach (CodeInstruction code in instructions)
            {
                if (code.opcode == OpCodes.Isinst && code.operand is Type type && (type == typeof(PaperCardAnimationController) || type == typeof(DiskCardAnimationController)))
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

