using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

internal static class CardModelSelection
{
    private const string CardsPath = "Prefabs/Cards/";
    private const string GiantPrefab = "PlayableCard_Giant";

    private static readonly Dictionary<CardTemple, (Type Anim, Type GiantAnim, string PlayablePrefab, string SelectablePrefab)> models = new()
    {
        [CardTemple.Nature] = (typeof(PaperCardAnimationController), typeof(GiantCardAnimationController), "PlayableCard", "SelectableCard"),
        [CardTemple.Undead] = (typeof(GravestoneCardAnimationController), typeof(GiantGravestoneCardAnimationController), "PlayableCard_Grimora", "SelectableCard_Grimora"),
        [CardTemple.Tech] = (typeof(DiskCardAnimationController), typeof(GiantDiskCardAnimationController), "PlayableCard_Part3", "SelectableCard_Part3"),
        [CardTemple.Wizard] = (typeof(WizardCardAnimationController), typeof(GiantWizardCardAnimationController), "PlayableCard_Magnificus", "SelectableCard")
    };

    internal static bool TryResolve(CardInfo info, bool playable, out Type animType, out string prefabPath)
    {
        animType = null;
        prefabPath = null;
        if (info == null || !models.TryGetValue(info.temple, out var model))
        {
            return false;
        }

        bool giant = playable && info.HasTrait(Trait.Giant);
        animType = giant ? model.GiantAnim : model.Anim;
        string prefab = playable ? model.PlayablePrefab : model.SelectablePrefab;
        prefabPath = CardsPath + (giant && info.temple == CardTemple.Nature ? GiantPrefab : prefab);
        return true;
    }

    internal static bool IsKnownController(Type type)
    {
        return models.Values.Any(model => model.Anim == type || model.GiantAnim == type);
    }

    internal static GameObject GetBranchPrefab(Type animType, bool playable)
    {
        var model = models.Values.FirstOrDefault(candidate => candidate.Anim == animType);
        return model.Anim == null ? null : Resources.Load<GameObject>(CardsPath + (playable ? model.PlayablePrefab : model.SelectablePrefab));
    }

    private static GameObject SelectPrefab(GameObject original, CardInfo info, bool playable)
    {
        if (!TryResolve(info, playable, out _, out string path))
        {
            return original;
        }

        GameObject source = original;
        if (source == null && playable && info.HasTrait(Trait.Giant))
        {
            source = Singleton<CardSpawner>.Instance.PlayableCardPrefab;
        }
        if (source == null || !source.TryGetComponent(out CardAnimationController3D anim) || !IsKnownController(anim.GetType()))
        {
            return original;
        }

        bool knownPrefab = models.Values.Any(model => source == Resources.Load<GameObject>(CardsPath + (playable ? model.PlayablePrefab : model.SelectablePrefab)));
        if (!knownPrefab && (!playable || source != Resources.Load<GameObject>(CardsPath + GiantPrefab)))
        {
            return original;
        }

        GameObject selected = Resources.Load<GameObject>(path);
        return selected != null ? selected : original;
    }

    internal static IEnumerable<CodeInstruction> SelectAtInstantiation(IEnumerable<CodeInstruction> instructions, Func<CodeInstruction, bool> loadsPrefab, bool playable, int expected, MethodBase originalMethod)
    {
        List<CodeInstruction> code = instructions.ToList();
        MethodInfo instantiate = AccessTools.GetDeclaredMethods(typeof(UnityEngine.Object))
            .Single(method => method.Name == nameof(UnityEngine.Object.Instantiate) && method.IsGenericMethodDefinition && method.GetParameters().Length == 1)
            .MakeGenericMethod(typeof(GameObject));
        int[] sites = Enumerable.Range(1, Math.Max(0, code.Count - 1))
            .Where(index => loadsPrefab(code[index - 1]) && code[index].Calls(instantiate)).ToArray();
        if (sites.Length != expected)
        {
            Debug.LogWarning($"3DRenderer: expected {expected} prefab loads in {originalMethod.Name}, found {sites.Length}.");
            return code;
        }

        foreach (int index in sites.Reverse())
        {
            code.InsertRange(index, new[]
            {
                new CodeInstruction(playable ? OpCodes.Ldarg_0 : OpCodes.Ldarg_1).MoveLabelsFrom(code[index]),
                new CodeInstruction(playable ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0),
                CodeInstruction.Call(typeof(CardModelSelection), nameof(SelectPrefab))
            });
        }
        return code;
    }
}
