using System.Collections;
using Pixelplacement;
using UnityEngine;

namespace DiskCardGame.Patches;

internal sealed class MagePortraitMotion : MonoBehaviour
{
    private const float ReleaseTime = 7f / 60f;
    private Transform pivot;
    private AnimationClip attack;
    private AnimationClip hit;
    private Coroutine motion;
    private int pendingImpacts;

    internal static void Attach(WizardBattle3DPortrait portrait)
    {
        if (portrait.anim == null || portrait.anim.runtimeAnimatorController == null)
            return;
        string handPath = portrait.anim.runtimeAnimatorController.name switch
        {
            "PriestAnim" => "priest_root/priest_hip/priest_spinelow/priest_spinelow1/priest_spinemid/priest_spineupper/priest_clavicle_l/priest_clavicleshoulder_l/priest_shoulder_l/priest_elbow_l/priest_arm_l/Gem",
            "MageAnim" => "000/Bip01/Bip01Pelvis/Bip01Spine/Bip01Spine1/Bip01Neck/Bip01RClavicle/Bip01RUpperArm/Bip01RForearm/Bip01RHand",
            _ => null
        };
        if (handPath == null)
            return;

        Transform model = portrait.anim.transform;
        Transform hand = model.Find(handPath);
        if (hand == null)
            return;

        var driver = portrait.gameObject.AddComponent<MagePortraitMotion>();
        portrait.projectileSpawnPoint = hand;
        driver.attack = Resources.Load<AnimationClip>("Animation/WizardBattle/basic_attack");
        driver.hit = Resources.Load<AnimationClip>("Animation/WizardBattle/basic_hit");
        driver.pivot = new GameObject("MageCombatMotion").transform;
        driver.pivot.SetParent(model.parent, false);
        model.SetParent(driver.pivot, false);
    }

    internal Action TrackImpact(WizardCardAnimationController card, Action callback)
    {
        WizardBattle3DPortrait owner = card.WizardPortrait;
        pendingImpacts++;
        card.DoingAttackAnimation = true;
        bool landed = false;
        return () =>
        {
            if (landed)
                return;
            landed = true;
            pendingImpacts--;
            if (pendingImpacts == 0 && card != null && card.WizardPortrait == owner)
                card.DoingAttackAnimation = false;
            callback?.Invoke();
        };
    }

    internal void Attack(WizardBattle3DPortrait portrait, Action impact, WizardBattlePortraitSlot slot, Vector3 destination)
    {
        Play(attack);
        Transform hand = portrait.projectileSpawnPoint;
        Vector3 lastPosition = hand.position;
        GemType gem = portrait.gemType;
        GameObject prefab = portrait.projectilePrefab;
        // The release belongs to this shot even if a hit or another attack interrupts its pose.
        CustomCoroutine.WaitThenExecute(ReleaseTime, () =>
        {
            Vector3 origin = hand != null ? hand.position : lastPosition;
            AudioController.Instance.PlaySound3D("wizard_cast", MixerGroup.TableObjectsSFX, origin, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.5f;
            GameObject projectile = Instantiate(prefab, origin, Quaternion.identity);
            projectile.GetComponent<Renderer>().material.color = gem == GemType.Orange ? GameColors.Instance.gold : GameColors.Instance.brightBlue;
            Tween.Position(projectile.transform, destination, 0.075f, 0f, Tween.EaseLinear, Tween.LoopType.None, null, () =>
            {
                impact?.Invoke();
                WizardBattlePortraitPatches.PlayProjectileImpact(slot, destination, gem);
                Tween.LocalScale(projectile.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn);
                Destroy(projectile, 0.2f);
            });
        });
    }

    internal void Hit() => Play(hit);

    private void Play(AnimationClip clip)
    {
        ResetPose();
        if (clip != null)
            motion = StartCoroutine(SamplePose(clip));
    }

    private IEnumerator SamplePose(AnimationClip clip)
    {
        for (float time = 0f; time < clip.length; time += Time.deltaTime)
        {
            clip.SampleAnimation(pivot.gameObject, time);
            yield return null;
        }
        pivot.localPosition = Vector3.zero;
        pivot.localRotation = Quaternion.identity;
        motion = null;
    }

    internal void ResetPose()
    {
        if (motion != null)
            StopCoroutine(motion);
        motion = null;
        if (pivot != null)
        {
            pivot.localPosition = Vector3.zero;
            pivot.localRotation = Quaternion.identity;
        }
    }

    private void OnDisable() => ResetPose();
}
