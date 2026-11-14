using HarmonyLib;
using Steamworks;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using static UnityEngine.UIElements.StyleVariableResolver;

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
            // TODO: complete replacement methods here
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
                    CodeInstruction code = (CodeInstruction)AccessTools.Method(typeof(Transpilers), nameof(Transpilers.EmitDelegate)).MakeGenericMethod(Expression.GetActionType(types)).Invoke(null, new[]
                    {
                        Expression.Lambda(Expression.GetActionType(types), Expression.Call(
                            AccessTools.Method(typeof(ExtendedPatches), nameof(Dispatch)),
                            Expression.Constant(original),
                            Expression.Constant(method),
                            Expression.Convert(parameters[0], typeof(CardAnimationController)),
                            Expression.NewArrayInit(typeof(object), parameters.Skip(1).Select(p => Expression.Convert(p, typeof(object))))
                        ), parameters).Compile()
                    });
                    codes[i].opcode = code.opcode;
                    codes[i].operand = code.operand;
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

