using Pixelplacement;
using System.Collections;
using UnityEngine;

namespace DiskCardGame.Patches;

public class CardAnimationControllerManager : ManagedBehaviour
{
    internal List<CardAnimationController> anims = new();
    internal bool patched = false;
    internal float intendedRendererYPos = 0f;
    public Card Card => GetComponent<Card>();
    public PlayableCard PlayableCard => GetComponent<PlayableCard>();
    public SelectableCard SelectableCard => GetComponent<SelectableCard>();
    public CardAnimationController Anim => anims.Single(x => x.enabled);
    public RenderStatsLayer StatsLayer
    {
        get
        {
            CardAnimationController anim = Anim;
            if (anim is PaperCardAnimationController)
            {
                return GetComponentsInChildren<PaperRenderStatsLayer>(includeInactive: true).FirstOrDefault(x => x is not CanvasRenderStatsLayer);
            }
            else if (anim is GravestoneCardAnimationController)
            {
                return GetComponentInChildren<GravestoneRenderStatsLayer>(includeInactive: true);
            }
            else if (anim is DiskCardAnimationController)
            {
                return GetComponentInChildren<DiskRenderStatsLayer>(includeInactive: true);
            }
            else if (anim is WizardCardAnimationController)
            {
                return GetComponentInChildren<CanvasRenderStatsLayer>(includeInactive: true);
            }
            return GetComponentInChildren<RenderStatsLayer>(includeInactive: true);
        }
    }
    private void Awake()
    {
        CardAnimationController anim = GetComponent<CardAnimationController>();
        if (anim == null)
        {
            return;
        }
        if (anim is CardAnimationController3D anim1)
        {
            intendedRendererYPos = anim1.cardRenderer.transform.localPosition.y;
            if (anim1 is GiantCardAnimationController || anim1 is GiantGravestoneCardAnimationController || anim1 is GiantDiskCardAnimationController || anim1 is GiantWizardCardAnimationController)
            {
                intendedRendererYPos += 0.52f;
            }
        }
        if (anim is WizardCardAnimationController)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(AddAnim<PaperCardAnimationController>()), anim);
            if (GetComponentInChildren<CanvasRenderStatsLayer>(true) == null)
            {
                RenderStatsLayer layer1 = GetComponentInChildren<PaperRenderStatsLayer>(true);
                if (layer1 != null)
                {
                    CanvasRenderStatsLayer layer2 = layer1.gameObject.AddComponent<CanvasRenderStatsLayer>();
                    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(layer1), layer2);
                    layer2.bendable = layer2.bendableCardRenderer != null;
                }
            }
        }
        anims.Add(anim);
    }
    public void SetInfo(CardInfo info)
    {
        Type type = null;
        switch (info.temple)
        {
            case CardTemple.Nature:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantCardAnimationController) : typeof(PaperCardAnimationController);
                break;
            case CardTemple.Undead:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantGravestoneCardAnimationController) : typeof(GravestoneCardAnimationController);
                break;
            case CardTemple.Tech:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantDiskCardAnimationController) : typeof(DiskCardAnimationController);
                break;
            case CardTemple.Wizard:
                type = info.HasTrait(Trait.Giant) ? typeof(GiantWizardCardAnimationController) : typeof(WizardCardAnimationController);
                break;
        }
        if (type == null)
        {
            return;
        }
        CardAnimationController anim = SetAnim(type);
    }
    public void PlayAttackAnimation(bool attackPlayer, CardSlot targetSlot, Action impactCallback)
    {
        CardAnimationController anim = Anim;
        anim.PlayAttackAnimation(attackPlayer, targetSlot, impactCallback);
        if (anim is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            AudioController.Instance.PlaySound3D("wizard_cast", MixerGroup.TableObjectsSFX, transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Medium)).spatialBlend = 0.5f;
            GameObject projectile = Instantiate(Resources.Load<GameObject>("Prefabs/FinaleMagnificus/Wizard3DProjectile"));
            projectile.transform.position = PlayableCard.Slot.transform.position + Vector3.up * 1f;
            Color color;
            GemType gemType = Card.Info.gemsCost != null || Card.Info.gemsCost.Count == 0 ? Card.Info.gemsCost.First() : (GemType)3;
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
                    OnAttackImpact();
                    projectileTargetSlot.PlayProjectileImpact(projectileDestination, gemType);
                    Tween.LocalScale(projectile.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn);
                    Destroy(projectile.gameObject, 0.2f);
                });
            }
            else /// Singleton<WizardPortraitSlotManager>.Instance == null
            {
                Tween.Position(projectile.transform, projectileDestination, 0.075f, 0f, Tween.EaseLinear, Tween.LoopType.None, null, delegate
                {
                    OnAttackImpact();
                    AudioController.Instance.PlaySound3D("wizard_projectileimpact", MixerGroup.TableObjectsSFX, projectileDestination, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
                    Singleton<CameraEffects>.Instance.Shake(0.08f, 0.25f);
                    Tween.LocalScale(projectile.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn);
                    Destroy(projectile.gameObject, 0.2f);
                });
            }
        }
    }
    public void SetFaceDown(bool faceDown, bool immediate = false)
    {
        CardAnimationController anim = Anim;
        anim.SetFaceDown(faceDown, immediate);
        foreach (CardAnimationController item in anims)
        {
            item.FaceDown = faceDown;
        }
    }
    public void EnterBoard(float tweenLength, Vector3 startPointOffset)
    {
        CardAnimationController anim = Anim;
        anim.EnterBoard(tweenLength, startPointOffset);
    }
    public void ExitBoard(float tweenLength, Vector3 destinationOffset)
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController && GetAnim<DiskCardAnimationController>() is DiskCardAnimationController anim3)
        {
            StartCoroutine(anim3.ClearLatchAbility());
        }
        anim.ExitBoard(tweenLength, destinationOffset);
    }
    public void SetCardRendererFlipped(bool flipped)
    {
        foreach (CardAnimationController item in anims)
        {
            item.SetCardRendererFlipped(flipped);
        }
    }
    public void FakeFlipFacedown(bool immediate = false)
    {
        CardAnimationController anim = Anim;
        foreach (CardAnimationController item in anims)
        {
            if (item != anim)
            {
                item.FaceDown = true;
            }
        }
        anim.FakeFlipFacedown(immediate);
    }
    public void SetMarkedForSacrifice(bool marked)
    {
        CardAnimationController anim = Anim;
        if (marked && anim.sacrificeMarker == null)
        {
            AddAnim<PaperCardAnimationController>(x =>
            {
                anim.sacrificeMarker = x.sacrificeMarker;
                anim.sacrificeHoveringMarker = x.sacrificeHoveringMarker;
            });
        }
        anim.SetMarkedForSacrifice(marked);
    }
    public void SetSacrificeHoverMarkerShown(bool shown)
    {
        CardAnimationController anim = Anim;
        if (shown && anim.sacrificeHoveringMarker == null)
        {
            AddAnim<PaperCardAnimationController>(x =>
            {
                anim.sacrificeMarker = x.sacrificeMarker;
                anim.sacrificeHoveringMarker = x.sacrificeHoveringMarker;
            });
        }
        anim.SetSacrificeHoverMarkerShown(shown);
    }
    public void DeactivateSacrificeHoverMarker()
    {
        CardAnimationController anim = Anim;
        anim.DeactivateSacrificeHoverMarker();
    }
    public void PlayRiffleSound()
    {
        CardAnimationController anim = Anim;
        if (anim is WizardCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("card", MixerGroup.CardPaperSFX, transform.position, 1f, 0f, null, null, new AudioParams.Randomization());
        }
        anim.PlayRiffleSound();
    }
    public void PlayQuickRiffleSound()
    {
        CardAnimationController anim = Anim;
        if (anim is WizardCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("cardquick", MixerGroup.CardPaperSFX, transform.position, 1f, 0f, null, null, new AudioParams.Randomization());
        }
        anim.PlayQuickRiffleSound();
    }
    public void PlaySacrificeSound()
    {
        CardAnimationController anim = Anim;
        if (anim is not PaperCardAnimationController)
        {
            AudioController.Instance.PlaySound3D("sacrifice_default", MixerGroup.TableObjectsSFX, transform.position, 1f, 0f, new AudioParams.Pitch(AudioParams.Pitch.Variation.Small));
        }
        anim.PlaySacrificeSound();
    }
    public void SetSelectedToPlay(bool selected)
    {
        CardAnimationController anim = Anim;
        anim.SetSelectedToPlay(selected);
    }
    public void SetHovering(bool hovering)
    {
        CardAnimationController anim = Anim;
        if (!Config.UsingWizard3DPortraits && anim is WizardCardAnimationController)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.SetHovering(hovering);
    }
    public virtual void SetShielded(bool shielded)
    {
        CardAnimationController anim = Anim;
        if (Config.UsingDiskShielded && anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        anim.SetShielded(shielded);
    }
    public void SetOverclocked(bool overclocked)
    {
        CardAnimationController anim = Anim;
        if (Config.UsingDiskOverclocked && anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        anim.SetOverclocked(overclocked);
    }
    public void SetExplosive(bool explosive)
    {
        CardAnimationController anim = Anim;
        if (Config.UsingDiskExplosive && anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        anim.SetExplosive(explosive);
    }
    public void SetShaking(bool shaking)
    {
        CardAnimationController anim = Anim;
        if (!Config.UsingWizard3DPortraits && anim is WizardCardAnimationController)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.SetShaking(shaking);
    }
    public void ShowLatchAbility()
    {
        CardAnimationController anim = Anim;
        if (Config.UsingDiskLatchAbility && anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        anim.ShowLatchAbility();
    }
    public IEnumerator ClearLatchAbility()
    {
        CardAnimationController anim = Anim;
        if (Config.UsingDiskLatchAbility && anim is not DiskCardAnimationController)
        {
            anim = GetAnim<DiskCardAnimationController>() ?? anim;
        }
        // Resolve the vanilla iterator before the routing prefix restores its bypass flag.
        return anim.ClearLatchAbility();
    }
    public void PlayLandOnBoardEffects()
    {
        CardAnimationController anim = Anim;
        if (Config.UsingPaperDustParticles && anim is not PaperCardAnimationController)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.PlayLandOnBoardEffects();
    }
    public void PlaySacrificeParticles()
    {
        CardAnimationController anim = Anim;
        if (Config.UsingPaperSacrificeParticles && anim is not PaperCardAnimationController)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.PlaySacrificeParticles();
    }
    public void PlayTransformAnimation()
    {
        CardAnimationController anim = Anim;
        if (anim is GravestoneCardAnimationController anim2)
        {
            // TODO: implement for gravestone card animation controllers
        }
        else if (anim is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.PlayTransformAnimation();
    }
    public void PlayJumpAnimation()
    {
        CardAnimationController anim = Anim;
        if (anim is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.PlayJumpAnimation();
    }
    public void PlayAttackInAirAnimation()
    {
        CardAnimationController anim = Anim;
        if (anim is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.PlayAttackInAirAnimation();
    }
    public void PlayHitAnimation()
    {
        CardAnimationController anim = Anim;
        if (anim is WizardCardAnimationController anim4 && anim4.WizardPortrait == null)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        anim.PlayHitAnimation();
    }
    public virtual IEnumerator FlipInAir()
    {
        CardAnimationController anim = Anim;
        if (anim is GravestoneCardAnimationController anim1)
        {
            return FlipGravestone(anim1);
        }
        else if (anim is WizardCardAnimationController anim2 && anim2.WizardPortrait == null)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        // Keep this entry point synchronous; the returned vanilla iterator still runs lazily.
        return anim.FlipInAir();

        static IEnumerator FlipGravestone(GravestoneCardAnimationController anim)
        {
            yield return new WaitForSeconds(0.95f);
            anim.LightNegationEffect();
        }
    }
    public void PlayDeathAnimation(bool playSound = true)
    {
        CardAnimationController anim = Anim;
        if (anim is not PaperCardAnimationController && GetAnim<PaperCardAnimationController>() is PaperCardAnimationController anim1)
        {
            if (anim1.fishHookMarker != null)
            {
                anim1.fishHookMarker.gameObject.SetActive(value: false);
            }
            PaperRenderStatsLayer componentInChildren = GetComponentInChildren<PaperRenderStatsLayer>();
            if (componentInChildren != null)
            {
                componentInChildren.SetBendable(bendable: false);
            }
            anim1.deathAnimationStarted = true;
        }
        anim.PlayDeathAnimation(playSound);
    }
    public void PlayPermaDeathAnimation(bool playSound = true)
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController)
        {
            // TODO: implement for non-disk card animation controllers
        }
        anim.PlayPermaDeathAnimation(playSound);
    }
    public void PlayQueuedDeathAnimation(bool playSound = true)
    {
        CardAnimationController anim = Anim;
        anim.PlayQueuedDeathAnimation(playSound);
    }
    public void NonsacrificableAttemptSacrifice()
    {
        CardAnimationController anim = Anim;
        anim.NonsacrificableAttemptSacrifice();
    }
    public void NegationEffect(bool strong)
    {
        CardAnimationController anim = Anim;
        if (anim is WizardCardAnimationController)
        {
            // TODO: implement for wizard card animation controllers
        }
        anim.NegationEffect(strong);
    }
    public void PlayAttackAnimation(bool attackPlayer, CardSlot targetSlot)
    {
        CardAnimationController anim = Anim;
        anim.PlayAttackAnimation(attackPlayer, targetSlot);
    }
    public void OnAttackImpactKeyframe(bool attackPlayer)
    {
        CardAnimationController anim = Anim;
        anim.OnAttackImpactKeyframe(attackPlayer);
    }
    public void PlayFaceDownAnimation(bool faceDown, bool immediate)
    {
        CardAnimationController anim = Anim;
        anim.PlayFaceDownAnimation(faceDown, immediate);
    }
    public void OnAttackImpact()
    {
        CardAnimationController anim = Anim;
        anim.OnAttackImpact();
    }
    public void SetRendererYPos(float yPos)
    {
        CardAnimationController anim = Anim;
        intendedRendererYPos = yPos;
        if (anim is GiantCardAnimationController || anim is GiantGravestoneCardAnimationController || anim is GiantDiskCardAnimationController || anim is GiantWizardCardAnimationController)
        {
            intendedRendererYPos += 0.52f;
        }
        foreach (CardAnimationController item in anims)
        {
            if (item is CardAnimationController3D item2)
            {
                item2.intendedRendererYPos = intendedRendererYPos;
                if (anim is GiantCardAnimationController || anim is GiantGravestoneCardAnimationController || anim is GiantDiskCardAnimationController || anim is GiantWizardCardAnimationController)
                {
                    item2.intendedRendererYPos -= 0.52f;
                }
            }
        }
    }
    public void PlayGlitchOutAnimation()
    {
        CardAnimationController anim = Anim;
        if (anim is PaperCardAnimationController)
        {
            (anim as PaperCardAnimationController).PlayGlitchOutAnimation();
        }
        else if (anim is GravestoneCardAnimationController)
        {
            (anim as GravestoneCardAnimationController).PlayGlitchOutAnimation();
        }
        else
        {
            if (anim is WizardCardAnimationController)
            {
                CustomCoroutine.WaitThenExecute(0.2f, delegate
                {
                    Transform transform = (anim as WizardCardAnimationController).WizardPortrait.transform;
                    if (transform != null)
                    {
                        Destroy(transform.gameObject);
                    }
                }, unscaledTime: true);
            }
            GlitchOutAssetEffect.GlitchModel(PlayableCard.StatsLayer.Renderer.transform);
        }
    }
    public void PlayBloodCostParticles()
    {
        CardAnimationController anim = Anim;
        if (anim is not PaperCardAnimationController)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        (anim as PaperCardAnimationController).PlayBloodCostParticles();
    }
    public void SetMarkedForFishHook(bool marked)
    {
        CardAnimationController anim = Anim;
        if (anim is not PaperCardAnimationController)
        {
            anim = AddAnim<PaperCardAnimationController>();
        }
        (anim as PaperCardAnimationController).SetMarkedForFishHook(marked);
    }
    public void SpawnHoloPortrait(GameObject prefab)
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        (anim as DiskCardAnimationController).SpawnHoloPortrait(prefab);
    }
    public void SetWeaponMesh(DiskCardWeapon weapon)
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        (anim as DiskCardAnimationController).SetWeaponMesh(weapon);
    }
    public void ShowWeaponAnim()
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        (anim as DiskCardAnimationController).ShowWeaponAnim();
    }
    public void HideWeaponAnim()
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        (anim as DiskCardAnimationController).HideWeaponAnim();
    }
    public void AimWeaponAnim(Vector3 target)
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        (anim as DiskCardAnimationController).AimWeaponAnim(target);
    }
    public void Expand(bool immediate = false)
    {
        CardAnimationController anim = Anim;
        if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).Expand(immediate);
        }
    }
    public void Contract()
    {
        CardAnimationController anim = Anim;
        if (anim is DiskCardAnimationController)
        {
            (anim as DiskCardAnimationController).Contract();
        }
    }
    public void SetHologramShown(bool shown, Material hologramMaterial = null)
    {
        CardAnimationController anim = Anim;
        if (anim is not DiskCardAnimationController)
        {
            anim = AddAnim<DiskCardAnimationController>();
        }
        (anim as DiskCardAnimationController).SetHologramShown(shown, hologramMaterial);
    }
    public T SetAnim<T>(Action<T> action = null) where T : CardAnimationController3D => SetAnim(typeof(T), x => action?.Invoke(x as T)) as T;
    public CardAnimationController SetAnim(Type type, Action<CardAnimationController> action = null)
    {
        CardAnimationController @new = AddAnim(type);
        if (@new.enabled == true)
        {
            action?.Invoke(@new);
            return @new;
        }
        CardAnimationController anim = Anim;
        foreach (CardAnimationController item in anims)
        {
            item.enabled = false;
        }
        @new.enabled = true;
        if (anim is DiskCardAnimationController anim3)
        {
            RenderStatsLayer layer = GetComponentInChildren<DiskRenderStatsLayer>(true);
            for (int i = 0; i < layer.transform.childCount; i++)
            {
                Transform child = layer.transform.GetChild(i);
                if (DISK_SPECIFIC_RENDERERS.Contains(child.name))
                {
                    foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(true))
                    {
                        renderer.forceRenderingOff = true;
                    }
                }
            }
        }
        else if (anim is WizardCardAnimationController anim4)
        {
            if (PlayableCard != null && PlayableCard.OnBoard && anim4.WizardPortrait != null)
            {
                Destroy(anim4.WizardPortrait.gameObject);
                anim4.WizardPortrait = null;
            }
        }
        @new.cardRenderer.transform.localPosition = Vector3.zero;
        @new.cardRenderer.transform.localScale = Vector3.one;
        if (@new is PaperCardAnimationController new1)
        {
            Card.abilityIcons = new1.cardRenderer.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = new1.cardRenderer.GetComponentInChildren<CardStatIcons>(true);
            Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>().enabled = true;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new1 is GiantCardAnimationController;
            if (new1 is GiantCardAnimationController)
            {
                new1.intendedRendererYPos -= 0.52f;
                new1.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new1.cardRenderer.transform.localScale = Vector3.Scale(new1.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new1.cardRenderer.transform;
                SelectableCard.localRotationOffset = Vector3.zero;
                for (int i = 0; i < transform.childCount && SelectableCard.dustParticles == null; i++)
                {
                    Transform child = transform.GetChild(i);
                    SelectableCard.dustParticles = child.GetComponent<ParticleSystem>();
                }
            }
        }
        else if (@new is GravestoneCardAnimationController new2)
        {
            new2.cardRenderer.transform.localScale = Vector3.Scale(new2.cardRenderer.transform.localScale, GRAVESTONE_RENDERER_SCALE);
            Card.abilityIcons = new2.cardRenderer.transform.parent.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = null;
            Card.defaultCardback = null;
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/GravestoneCard/GravestoneCardAnim");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>()?.enabled = false;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new2 is GiantGravestoneCardAnimationController;
            if (new2 is GiantGravestoneCardAnimationController)
            {
                new2.intendedRendererYPos -= 0.52f;
                new2.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new2.cardRenderer.transform.localScale = Vector3.Scale(new2.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new2.cardRenderer.transform.parent.parent;
                SelectableCard.localRotationOffset = Vector3.zero;
                if (!Config.UsingPaperDustParticles)
                {
                    SelectableCard.dustParticles = null;
                }
            }
        }
        else if (@new is DiskCardAnimationController new3)
        {
            new3.cardRenderer.transform.localScale = Vector3.Scale(new3.cardRenderer.transform.localScale, DISK_RENDERER_SCALE);
            RenderStatsLayer layer = new3.cardRenderer.GetComponentInChildren<DiskRenderStatsLayer>(true);
            for (int i = 0; i < layer.transform.childCount; i++)
            {
                Transform child = layer.transform.GetChild(i);
                if (DISK_SPECIFIC_RENDERERS.Contains(child.name))
                {
                    foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>(true))
                    {
                        renderer.forceRenderingOff = false;
                    }
                }
            }
            Card.abilityIcons = new3.cardRenderer.GetComponentInChildren<CardAbilityIcons>(true);
            Card.statIcons = new3.cardRenderer.GetComponentInChildren<CardStatIcons>(true);
            Card.defaultCardback = null;
            GetComponent<Animator>()?.enabled = false;
            GetComponent<AudioKeyframeEvents>()?.enabled = false;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new3 is GiantDiskCardAnimationController;
            if (new3 is GiantDiskCardAnimationController)
            {
                new3.intendedRendererYPos -= 0.52f;
                new3.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new3.cardRenderer.transform.localScale = Vector3.Scale(new3.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new3.cardRenderer.transform;
                SelectableCard.localRotationOffset = Vector3.down * 180f + Vector3.forward * 90f;
                if (!Config.UsingPaperDustParticles)
                {
                    SelectableCard.dustParticles = null;
                }
            }
        }
        else if (@new is WizardCardAnimationController new4)
        {
            Card.abilityIcons = new4.cardRenderer.GetComponentInChildren<CardAbilityIcons>(includeInactive: true);
            Card.statIcons = new4.cardRenderer.GetComponentInChildren<CardStatIcons>(includeInactive: true);
            Card.defaultCardback = Resources.Load<Texture>("Art/Cards/card_back");
            GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animation/Cards/PaperCards/Card");
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioKeyframeEvents>().enabled = true;
            GetComponent<TableAnimationKeyframeEvents>()?.enabled = new4 is GiantWizardCardAnimationController;
            if (new4 is GiantWizardCardAnimationController)
            {
                new4.intendedRendererYPos -= 0.52f;
                new4.cardRenderer.transform.localPosition += GIANT_RENDERER_POSITION;
                new4.cardRenderer.transform.localScale = Vector3.Scale(new4.cardRenderer.transform.localScale, GIANT_RENDERER_SCALE);
            }
            if (PlayableCard != null && PlayableCard.OnBoard && new4.WizardPortrait == null)
            {
                WizardBattlePortraitSlot portraitSlot = Singleton<WizardPortraitSlotManager>.Instance.GetPortraitSlotForCardSlot(PlayableCard.Slot);
                GameObject prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_" + PlayableCard.Info.name);
                if (prefab == null || portraitSlot.glitched)
                {
                    prefab = ResourceBank.Get<GameObject>("Prefabs/FinaleMagnificus/Wizard3DPortrait_Glitched");
                }
                portraitSlot.InstantiateWizardPortrait(PlayableCard, prefab);
                new4.WizardPortrait.PlaySpawnAnimation(immediate: true);
            }
            if (SelectableCard != null)
            {
                SelectableCard.animationParent = new4.cardRenderer.transform;
                SelectableCard.localRotationOffset = Vector3.zero;
                for (int i = 0; i < transform.childCount && SelectableCard.dustParticles == null; i++)
                {
                    Transform child = transform.GetChild(i);
                    SelectableCard.dustParticles = child.GetComponent<ParticleSystem>();
                }
            }
        }
        action += x =>
        {
            if (x.FaceDown != anim.FaceDown)
            {
                x.PlayFaceDownAnimation(anim.FaceDown, true);
            }
            x.FaceDown = anim.FaceDown;
        };
        action.Invoke(@new);
        return @new;
    }
    public T AddAnim<T>(Action<T> action = null) where T : CardAnimationController3D => AddAnim(typeof(T), x => action?.Invoke(x as T)) as T;
    public CardAnimationController AddAnim(Type type, Action<CardAnimationController> action = null)
    {
        CardAnimationController anim = GetAnim(type);
        if (anim != null)
        {
            action += x =>
            {
                bool flag = false;
                foreach (CardAnimationController item in anims)
                {
                    if (!item.enabled)
                    {
                        continue;
                    }
                    if (flag)
                    {
                        item.enabled = false;
                    }
                    else
                    {
                        flag = true;
                    }
                }
                if (x is CardAnimationController3D x1)
                {
                    x1.intendedRendererYPos = intendedRendererYPos;
                    if (x1 is GiantCardAnimationController || x1 is GiantGravestoneCardAnimationController || x1 is GiantDiskCardAnimationController || x1 is GiantWizardCardAnimationController)
                    {
                        x1.intendedRendererYPos -= 0.52f;
                    }
                }
                if (!flag)
                {
                    x.enabled = true;
                }
            };
            action.Invoke(anim);
            return anim;
        }
        CardAnimationController @new = gameObject.AddComponent(type) as CardAnimationController;
        if (@new is PaperCardAnimationController)
        {
            if (type != typeof(PaperCardAnimationController))
            {
                anim = AddAnim<PaperCardAnimationController>();
                if (@new is GiantCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else /// type == typeof(PaperCardAnimationController)
            {
                anim = Instantiate(Resources.Load<GameObject>(PlayableCard == null ? "Prefabs/Cards/SelectableCard" : "Prefabs/Cards/PlayableCard").GetComponent<CardAnimationController>());
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                if (GetComponent<Animator>() == null)
                {
                    gameObject.AddComponent<Animator>();
                }
                if (GetComponent<AudioKeyframeEvents>() == null)
                {
                    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim.GetComponent<AudioKeyframeEvents>()), gameObject.AddComponent<AudioKeyframeEvents>());
                }
                Destroy(anim.gameObject);
            }
        }
        else if (@new is GravestoneCardAnimationController)
        {
            if (type != typeof(GravestoneCardAnimationController))
            {
                anim = AddAnim<GravestoneCardAnimationController>();
                if (@new is GiantGravestoneCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else /// type == typeof(GravestoneCardAnimationController)
            {
                anim = Instantiate(Resources.Load<GameObject>(PlayableCard == null ? "Prefabs/Cards/SelectableCard_Grimora" : "Prefabs/Cards/PlayableCard_Grimora").GetComponent<CardAnimationController>());
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                if (GetComponent<Animator>() == null)
                {
                    gameObject.AddComponent<Animator>();
                }
                Destroy(anim.gameObject);
            }
        }
        else if (@new is DiskCardAnimationController)
        {
            if (type != typeof(DiskCardAnimationController))
            {
                anim = AddAnim<DiskCardAnimationController>();
                if (@new is GiantDiskCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else /// type == typeof(DiskCardAnimationController)
            {
                anim = Instantiate(Resources.Load<GameObject>(PlayableCard == null ? "Prefabs/Cards/SelectableCard_Part3" : "Prefabs/Cards/PlayableCard_Part3").GetComponent<CardAnimationController>());
                while (anim.transform.childCount > 0)
                {
                    Transform child = anim.transform.GetChild(0);
                    child.SetParent(transform, false);
                }
                Destroy(anim.gameObject);
                GetComponentInChildren<DiskRenderStatsLayer>(true).conduitParent.GetComponent<DiskCardConduitIcon>().card = PlayableCard;
            }
        }
        else if (@new is WizardCardAnimationController)
        {
            if (type != typeof(WizardCardAnimationController))
            {
                anim = AddAnim<WizardCardAnimationController>();
                if (@new is GiantWizardCardAnimationController)
                {
                    if (GetComponent<TableAnimationKeyframeEvents>() == null)
                    {
                        gameObject.AddComponent<TableAnimationKeyframeEvents>();
                    }
                }
            }
            else /// type == typeof(WizardCardAnimationController)
            {
                anim = AddAnim<PaperCardAnimationController>();
                if (GetComponentInChildren<CanvasRenderStatsLayer>(true) == null)
                {
                    RenderStatsLayer layer1 = GetComponentInChildren<PaperRenderStatsLayer>(true);
                    if (layer1 != null)
                    {
                        CanvasRenderStatsLayer layer2 = layer1.gameObject.AddComponent<CanvasRenderStatsLayer>();
                        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(layer1), layer2);
                        layer2.bendable = layer2.bendableCardRenderer != null;
                    }
                }
            }
        }
        if (anim != null)
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(anim), @new);
        }
        action += x =>
        {
            bool flag = false;
            foreach (CardAnimationController item in anims)
            {
                if (!item.enabled)
                {
                    continue;
                }
                if (flag)
                {
                    item.enabled = false;
                }
                else
                {
                    flag = true;
                }
            }
            if (x is CardAnimationController3D x1)
            {
                x1.intendedRendererYPos = intendedRendererYPos;
                if (x1 is GiantCardAnimationController || x1 is GiantGravestoneCardAnimationController || x1 is GiantDiskCardAnimationController || x1 is GiantWizardCardAnimationController)
                {
                    x1.intendedRendererYPos -= 0.52f;
                }
            }
            x.enabled = !flag;
            anims.Add(x);
        };
        action.Invoke(@new);
        return @new;
    }
    public T GetAnim<T>() where T : CardAnimationController3D => GetAnim(typeof(T)) as T;
    public CardAnimationController GetAnim(Type type)
    {
        return anims.SingleOrDefault(x => x.GetType() == type);
    }
    private static readonly Vector3 GIANT_RENDERER_POSITION = new(-1.67f, -0.52f, 0f);
    private static readonly Vector3 GIANT_RENDERER_SCALE = new(4.4f, 2.1f, 1f);
    private static readonly Vector3 GRAVESTONE_RENDERER_SCALE = new(0.635f, 0.6350002f, 0.2000001f);
    private static readonly Vector3 DISK_RENDERER_SCALE = new(0.5263159f, 0.8000001f, 1f);
    private static readonly string[] DISK_SPECIFIC_RENDERERS = new[]
    {
        "Rails",
        "ScreenFront",
        "ScreenBack",
        "Bottom",
        "Top",
    };
}

