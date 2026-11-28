using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch]
internal static class CommunityAbilityIconsPatch
{
    private static readonly string[] layoutMethods =
    {
        "AddQuadrupleIconSlotToCard", "AddQuintupleIconSlotToCard", "AddSextupleIconSlotToCard",
        "AddSeptupleIconSlotToCard", "AddOctupleIconSlotToCard"
    };

    private static Action<CardAbilityIcons, Transform>[] layouts;

    private static bool Prepare()
    {
        MethodInfo[] methods = FindLegacyLayouts();
        if (methods == null)
        {
            return false;
        }

        layouts = methods.Select(method => (Action<CardAbilityIcons, Transform>)method.CreateDelegate(typeof(Action<CardAbilityIcons, Transform>))).ToArray();
        return true;
    }

    private static MethodInfo TargetMethod() => CommunityPatchCompatibility.FindMethod("RenderAdditionalSigils", "AddExtraAbilityIcons", typeof(CardAbilityIcons));

    private static MethodInfo[] FindLegacyLayouts()
    {
        Type owner = CommunityPatchCompatibility.FindType("RenderAdditionalSigils");
        MethodInfo template = CommunityPatchCompatibility.FindDeclaredMethod(owner, "NewIconGroup", typeof(CardAbilityIcons), typeof(Transform), typeof(int));
        MethodInfo addSlots = CommunityPatchCompatibility.FindDeclaredMethod(owner, "AddIconSlotsToCard", typeof(Transform));
        MethodInfo update = TargetMethod();
        if (template?.IsStatic != true || template.ReturnType != typeof(GameObject)
            || addSlots?.IsStatic != true || addSlots.ReturnType != typeof(void)
            || update?.IsStatic != true || update.ReturnType != typeof(void))
        {
            return null;
        }

        MethodInfo find = AccessTools.DeclaredMethod(typeof(Transform), nameof(Transform.Find), new[] { typeof(string) });
        MethodInfo gameObject = AccessTools.PropertyGetter(typeof(Component), nameof(Component.gameObject));
        FieldInfo groups = AccessTools.Field(typeof(CardAbilityIcons), nameof(CardAbilityIcons.defaultIconGroups));
        List<CodeInstruction> templateCode = PatchProcessor.GetOriginalInstructions(template);
        List<CodeInstruction> slotsCode = PatchProcessor.GetOriginalInstructions(addSlots);
        if (Enumerable.Range(0, Math.Max(0, templateCode.Count - 1)).Count(i => templateCode[i].Calls(find) && templateCode[i + 1].Calls(gameObject)) != 1
            || slotsCode.Count(instruction => instruction.Calls(find)) != layoutMethods.Length || slotsCode.Any(instruction => instruction.LoadsField(groups))
            || !PatchProcessor.GetOriginalInstructions(update).Any(instruction => instruction.Calls(addSlots)))
        {
            return null;
        }

        MethodInfo[] methods = layoutMethods.Select(name => CommunityPatchCompatibility.FindDeclaredMethod(owner, name, typeof(CardAbilityIcons), typeof(Transform))).ToArray();
        return methods.All(method => method?.IsStatic == true && method.ReturnType == typeof(void)
            && slotsCode.Count(instruction => instruction.Calls(method)) == 1
            && PatchProcessor.GetOriginalInstructions(method).Count(instruction => instruction.Calls(template)) == 1) ? methods : null;
    }

    internal static MethodInfo FindLegacyTemplateMethod() => FindLegacyLayouts() == null ? null
        : CommunityPatchCompatibility.FindMethod("RenderAdditionalSigils", "NewIconGroup", typeof(CardAbilityIcons), typeof(Transform), typeof(int));

    private static bool Prefix(CardAbilityIcons __0)
    {
        if (SaveManager.SaveFile is { } save && (save.IsPart1 || save.IsPart3) && __0 != null)
        {
            ExtendGroups(__0, layouts);
        }

        return false;
    }

    private static void ExtendGroups(CardAbilityIcons controller, Action<CardAbilityIcons, Transform>[] addSlots)
    {
        List<GameObject> groups = controller.defaultIconGroups;
        if (groups == null || groups.Count < 3)
        {
            return;
        }

        Transform parent = controller.transform;
        // Vanilla selects each layout by the ability count's position in the list.
        for (int count = groups.Count + 1; count <= 8; count++)
        {
            Transform existing = parent.Find($"DefaultIcons_{count}Abilities");
            if (existing != null)
            {
                if (groups.Contains(existing.gameObject) || existing.GetComponentsInChildren<AbilityIconInteractable>(true).Length != count)
                {
                    break;
                }

                groups.Add(existing.gameObject);
                continue;
            }

            GameObject template = groups[count - 2];
            if (template == null || template.transform.parent != parent || template.transform.childCount != count - 1
                || template.transform.Cast<Transform>().Any(icon => icon.GetComponentsInChildren<AbilityIconInteractable>(true).Length != 1))
            {
                break;
            }

            addSlots[count - 4](controller, parent);
        }
    }
}

[HarmonyPatch]
internal static class CommunityAbilityIconTemplatePatch
{
    private static bool Prepare() => TargetMethod() != null;

    private static MethodInfo TargetMethod() => CommunityAbilityIconsPatch.FindLegacyTemplateMethod();

    private static bool Prefix(CardAbilityIcons __0, Transform __1, int __2, ref GameObject __result)
    {
        __result = UnityEngine.Object.Instantiate(__0.defaultIconGroups[__2 - 2], __1);
        __result.name = $"DefaultIcons_{__2}Abilities";
        __0.defaultIconGroups.Add(__result);
        return false;
    }
}
