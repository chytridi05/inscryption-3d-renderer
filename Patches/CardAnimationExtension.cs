using Pixelplacement;
using UnityEngine;

namespace DiskCardGame.Patches;

public static class CardAnimationExtension
{
    public static void PlayBloodCostParticles(this CardAnimationController anim)
    {
        if (anim is PaperCardAnimationController paperCardAnim)
        {
            paperCardAnim.PlayBloodCostParticles();
            return;
        }
        GameObject bloodCostParticles = anim.cardRenderer.transform.Find("BloodCostParticles")?.gameObject;
        if (bloodCostParticles == null)
        {
            GameObject original = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<PaperCardAnimationController>().bloodCostParticles.gameObject;
            bloodCostParticles = UnityEngine.Object.Instantiate(original, anim.cardRenderer.transform, false);
            bloodCostParticles.name = "BloodCostParticles";
        }
        bloodCostParticles.gameObject.SetActive(value: false);
        bloodCostParticles.gameObject.SetActive(value: true);
    }
    public static void SetMarkedForFishHook(this CardAnimationController anim, bool marked)
    {
        if (anim is PaperCardAnimationController paperCardAnim)
        {
            paperCardAnim.SetMarkedForFishHook(marked);
            return;
        }
        Renderer fishHookMarker = anim.cardRenderer.transform.Find("FishHookMarker")?.GetComponent<Renderer>();
        if (fishHookMarker == null)
        {
            GameObject original = Resources.Load<GameObject>("Prefabs/Cards/PlayableCard").GetComponent<PaperCardAnimationController>().fishHookMarker.gameObject;
            fishHookMarker = UnityEngine.Object.Instantiate(original, anim.cardRenderer.transform, false).GetComponent<Renderer>();
            fishHookMarker.gameObject.name = "FishHookMarker";
        }
        Color c = fishHookMarker.material.color;
        if (marked)
        {
            fishHookMarker.gameObject.SetActive(value: true);
            fishHookMarker.material.color = new Color(c.r, c.g, c.b, 0f);
            Tween.ShaderColor(fishHookMarker.material, "_Color", new Color(c.r, c.g, c.b, 1f), 0.25f, 0f, Tween.EaseInOut, Tween.LoopType.None, null, delegate
            {
                Tween.ShaderColor(fishHookMarker.material, "_Color", new Color(c.r, c.g, c.b, 0.5f), 1f, 0f, Tween.EaseInOut, Tween.LoopType.PingPong);
            });
        }
        else
        {
            Tween.Cancel(fishHookMarker.material.GetInstanceID());
            Tween.ShaderColor(fishHookMarker.material, "_Color", new Color(c.r, c.g, c.b, 0f), 0.25f, 0f, Tween.EaseInOut, Tween.LoopType.None, null, delegate
            {
                fishHookMarker.gameObject.SetActive(value: false);
            });
        }
    }
}
