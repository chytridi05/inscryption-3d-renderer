using HarmonyLib;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DiskCardGame.Patches;

[HarmonyPatch(typeof(GravestoneCardDisplayer), nameof(GravestoneCardDisplayer.DisplayInfo))]
internal static class CommunityGravestoneCostPatch
{
    private static readonly ConditionalWeakTable<GravestoneCardDisplayer, SpriteRenderer> costIcons = new();

    private static bool Prepare() => CommunityCostReader.Current != null;

    private static void Postfix(GravestoneCardDisplayer __instance, CardRenderInfo renderInfo, PlayableCard playableCard, bool __runOriginal)
    {
        costIcons.TryGetValue(__instance, out SpriteRenderer icons);
        if (__instance.costText == null || __instance.costShadow == null)
        {
            return;
        }

        if (!__runOriginal || CardRenderCameraPatches.GetMainRenderLayer(renderInfo) is not GravestoneRenderStatsLayer)
        {
            if (icons != null)
            {
                CostSpriteOwner.Assign(icons, null);
            }
            if (CardRenderCameraPatches.GetAuxiliaryRenderLayer(renderInfo) is GravestoneRenderStatsLayer)
            {
                SetBoneText(__instance, string.Empty);
            }
            return;
        }

        Sprite sprite = null;
        string boneText = string.Empty;
        if (!renderInfo.hiddenCost)
        {
            sprite = CommunityCostSprite.Create(CommunityCostReader.Current, renderInfo.baseInfo, playableCard, false, out int bones);
            if (bones > 0 || sprite == null)
            {
                boneText = bones.ToString(CultureInfo.InvariantCulture);
            }
        }

        SetBoneText(__instance, boneText);
        if (sprite != null && icons == null)
        {
            costIcons.Remove(__instance);
            icons = costIcons.GetValue(__instance, CreateCostIcons);
        }
        if (icons != null)
        {
            CostSpriteOwner.Assign(icons, sprite);
        }
    }

    private static void SetBoneText(GravestoneCardDisplayer displayer, string value)
    {
        if (displayer.costText.text != value || displayer.costShadow.text != value)
        {
            displayer.costText.text = displayer.costShadow.text = value;
            displayer.costText.ForceMeshUpdate();
            displayer.costShadow.ForceMeshUpdate();
        }
    }

    private static SpriteRenderer CreateCostIcons(GravestoneCardDisplayer displayer)
    {
        Transform boneText = displayer.costText.transform;
        GameObject surface = new("Cost Icons") { layer = boneText.gameObject.layer };
        surface.transform.SetParent(boneText.parent, false);
        surface.transform.localPosition = boneText.localPosition + new Vector3(0.34f, 0f, -0.01f);
        surface.transform.localRotation = boneText.localRotation;
        surface.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
        SpriteRenderer renderer = surface.AddComponent<SpriteRenderer>();
        renderer.sortingLayerID = displayer.costText.renderer.sortingLayerID;
        renderer.sortingOrder = displayer.costText.renderer.sortingOrder + 1;
        return renderer;
    }
}
