using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace DiskCardGame.Patches;

/// <summary>
/// Extension callbacks for managing the lifetime and display settings of disk card models.
/// </summary>
[HarmonyPatch(typeof(DiskCardAnimationController))]
public static class DiskCardAnimationExtension
{
    /// <summary>
    /// The callback method when the disk card animation controller is instantiated.
    /// </summary>
    /// <param name="anim">The instantiated disk card animation controller component.</param>
    public static void OnInstantiated(this DiskCardAnimationController anim)
    {
        anim.cardRenderer.GetComponent<DiskRenderStatsLayer>().conduitParent.GetComponent<DiskCardConduitIcon>().card = anim.Card as PlayableCard;
        if (anim is GiantDiskCardAnimationController)
        {
            if (anim.GetComponent<TableAnimationKeyframeEvents>() == null)
            {
                anim.gameObject.AddComponent<TableAnimationKeyframeEvents>();
            }
        }
    }
    /// <summary>
    /// The callback method when the disk card animation controller is scheduled for destruction.
    /// </summary>
    /// <param name="anim">The disk card animation controller component being destroyed.</param>
    public static void OnDestroyed(this DiskCardAnimationController anim)
    {
    }
    /// <summary>
    /// The callback method when the disk card animation controller is enabled.
    /// </summary>
    /// <param name="anim">The enabled disk card animation controller component.</param>
    public static void OnEnabled(this DiskCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        cardRenderer.transform.localPosition = Vector3.zero;
        cardRenderer.transform.localScale = new(0.5263159f, 0.8000001f, 1f);
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
        layer.enabled = true;
        for (int i = 0; i < layer.transform.childCount; i++)
        {
            Transform child = layer.transform.GetChild(i);
            if (NAMES.Contains(child.name))
            {
                foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(includeInactive: true))
                {
                    renderer.forceRenderingOff = false;
                }
            }
        }
        anim.Card.abilityIcons = cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
        anim.Card.statIcons = cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
        anim.Card.defaultCardback = null;
        anim.GetComponent<Animator>()?.enabled = false;
        anim.GetComponent<AudioKeyframeEvents>()?.enabled = false;
        if (anim is GiantDiskCardAnimationController)
        {
            cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
            cardRenderer.transform.localScale = Vector3.Scale(cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            anim.GetComponent<TableAnimationKeyframeEvents>().enabled = true;
        }
        else
        {
            anim.GetComponent<TableAnimationKeyframeEvents>()?.enabled = false;
        }
        SelectableCard card = anim.Card as SelectableCard;
        if (card != null)
        {
            card.animationParent = anim.cardRenderer.transform;
            card.localRotationOffset = Vector3.down * 180f + Vector3.forward * 90f;
            card.dustParticles = null;
        }
    }
    /// <summary>
    /// The callback method when the disk card animation controller is disabled.
    /// </summary>
    /// <param name="anim">The disabled disk card animation controller component.</param>
    public static void OnDisabled(this DiskCardAnimationController anim)
    {
        Renderer cardRenderer = anim.cardRenderer;
        RenderStatsLayer layer = cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
        layer.enabled = false;
        for (int i = 0; i < layer.transform.childCount; i++)
        {
            Transform child = layer.transform.GetChild(i);
            if (NAMES.Contains(child.name))
            {
                foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(includeInactive: true))
                {
                    renderer.forceRenderingOff = true;
                }
            }
        }
    }
    [HarmonyTranspiler, HarmonyPatch(nameof(DiskCardAnimationController.PlayHitAnimation))]
    private static IEnumerable<CodeInstruction> PlayHitAnimation(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = instructions.ToList();
        MethodInfo method = AccessTools.Method(typeof(TableVisualEffectsManager), nameof(TableVisualEffectsManager.ThumpTable));
        CodeInstruction code = CodeInstruction.CallClosure<Action<TableVisualEffectsManager, float>>((instance, intensity) =>
        {
            if (instance != null)
            {
                instance.ThumpTable(intensity);
            }
        });
        for (int i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(method))
            {
                codes[i].opcode = code.opcode;
                codes[i].operand = code.operand;
            }
        }
        return codes;
    }
    /// <summary>
    /// The immediate child object names whose renderers are shown or hidden with the disk stats layer.
    /// </summary>
    private static readonly string[] NAMES = new[]
    {
        "Rails",
        "ScreenFront",
        "ScreenBack",
        "Bottom",
        "Top",
    };
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3 GIANT_RENDERER_SCALE = new(4.4f, 2.1f, 1f);
}

/// <summary>
/// The disk card animation controller type used for giant cards.
/// </summary>
public class GiantDiskCardAnimationController : DiskCardAnimationController
{
}