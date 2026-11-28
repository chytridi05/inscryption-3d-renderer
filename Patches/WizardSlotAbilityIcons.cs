using UnityEngine;

namespace DiskCardGame.Patches;

internal sealed class WizardSlotAbilityIcons : MonoBehaviour
{
    private const int IconsPerRow = 3;
    private readonly List<Icon> icons = new();
    private List<Ability> displayedAbilities = new();
    private PlayableCard displayedCard;
    private CardInfo displayedInfo;
    private bool displayedOpponent;
    private Vector3 origin;
    private Vector3 baseScale;

    internal void Initialize(WizardBattlePortraitSlot slot)
    {
        if (slot.abilityIconInteractable != null && slot.abilityMeshFilter != null)
        {
            icons.Add(new(slot.abilityIconInteractable, slot.abilityMeshFilter));
            origin = slot.abilityIconInteractable.transform.localPosition;
            baseScale = slot.abilityIconInteractable.transform.localScale;
        }
    }

    internal void Refresh(PlayableCard card)
    {
        if (icons.Count == 0 || card.Info == null)
        {
            return;
        }

        List<Ability> abilities = GetVisibleAbilities(card);
        if (card == displayedCard && card.Info == displayedInfo && card.OpponentCard == displayedOpponent && abilities.SequenceEqual(displayedAbilities))
        {
            return;
        }

        var visuals = abilities.Select(ability => GetVisual(ability, card))
            .Where(visual => visual.Mesh != null || visual.Texture != null).ToList();
        while (icons.Count < visuals.Count)
        {
            icons.Add(CreateIcon());
        }

        int columns = Math.Min(visuals.Count, IconsPerRow);
        for (int index = 0; index < visuals.Count; index++)
        {
            int row = index / columns;
            int inRow = Math.Min(columns, visuals.Count - row * columns);
            float spacing = 3f / columns;
            Icon icon = icons[index];
            Transform transform = icon.Interactable.transform;
            transform.localPosition = origin + new Vector3((index % columns - (inRow - 1) * 0.5f) * spacing, row * spacing, 0f);
            transform.localScale = baseScale / columns;
            var (ability, mesh, texture) = visuals[index];
            SetVisual(icon, mesh, texture);
            icon.Interactable.ClearDelegates();
            icon.Interactable.AlternateSelectStarted += _ =>
            {
                RuleBookController book = Singleton<RuleBookController>.Instance;
                if (book != null)
                {
                    book.OpenToAbilityPage(ability.ToString(), card);
                }
            };
            icon.Interactable.gameObject.SetActive(true);
        }

        for (int index = visuals.Count; index < icons.Count; index++)
        {
            icons[index].Interactable.ClearDelegates();
            icons[index].Interactable.gameObject.SetActive(false);
        }
        displayedCard = card;
        displayedInfo = card.Info;
        displayedOpponent = card.OpponentCard;
        displayedAbilities = abilities;
    }

    internal static List<Ability> GetVisibleAbilities(PlayableCard card)
    {
        List<Ability> abilities = new(card.Info.Abilities);
        abilities.AddRange(AbilitiesUtil.GetAbilitiesFromMods(card.TemporaryMods));
        abilities.RemoveAll(ability => ability == Ability.None || !card.HasAbility(ability)
            || card.Status.hiddenAbilities.Contains(ability) || AbilitiesUtil.GetInfo(ability) == null);
        return AbilitiesUtil.RemoveNonDistinctNonStacking(abilities);
    }

    private static (Ability Ability, Mesh Mesh, Texture2D Texture) GetVisual(Ability ability, PlayableCard card)
    {
        AbilityInfo info = AbilitiesUtil.GetInfo(ability);
        if (info == null)
        {
            return (ability, null, null);
        }
        if (info.mesh3D != null)
        {
            return (ability, info.mesh3D, null);
        }

        string name = ability.ToString();
        if (ability == Ability.Evolve)
        {
            name += "_" + (card.Info.evolveParams?.turnsToEvolve ?? 1);
        }
        if (card.OpponentCard && info.customFlippedIcon)
        {
            name += "_opponent";
        }
        Texture2D texture = AbilitiesUtil.LoadAbilityIcon(name) as Texture2D;
        return (ability, null, texture != null && texture.width > 0 && texture.height > 0 ? texture : null);
    }

    private Icon CreateIcon()
    {
        GenericAltInputInteractable template = icons[0].Interactable;
        GenericAltInputInteractable interactable = Instantiate(template, template.transform.parent);
        MeshFilter mesh = interactable.GetComponentInChildren<MeshFilter>(true);
        SpriteRenderer fallback = interactable.GetComponentInChildren<SpriteRenderer>(true);
        if (fallback != null)
        {
            fallback.sprite = null;
        }
        Transform shadow = mesh.transform.Find("Shadow");
        if (shadow != null)
        {
            shadow.localScale = Vector3.one;
        }
        return new Icon(interactable, mesh) { Fallback = fallback };
    }

    private static void SetVisual(Icon icon, Mesh mesh, Texture2D texture)
    {
        icon.Mesh.sharedMesh = mesh;
        icon.Mesh.gameObject.SetActive(mesh != null);
        if (texture != null)
        {
            if (icon.Fallback == null)
            {
                var fallback = new GameObject("Ability Texture");
                fallback.transform.SetParent(icon.Interactable.transform, false);
                fallback.transform.localPosition = icon.Mesh.transform.localPosition;
                fallback.transform.localRotation = Quaternion.AngleAxis(180f, Vector3.up) * icon.Mesh.transform.localRotation;
                icon.Fallback = fallback.AddComponent<SpriteRenderer>();
            }
            if (icon.Sprite == null || icon.Sprite.texture != texture)
            {
                Destroy(icon.Sprite);
                icon.Sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f), Math.Max(texture.width, texture.height) / 2f, 0, SpriteMeshType.FullRect);
                icon.Fallback.sprite = icon.Sprite;
            }
        }
        if (icon.Fallback != null)
        {
            icon.Fallback.enabled = texture != null;
        }
    }

    private void OnDestroy()
    {
        foreach (Icon icon in icons)
        {
            Destroy(icon.Sprite);
        }
    }

    private sealed class Icon(GenericAltInputInteractable interactable, MeshFilter mesh)
    {
        internal readonly GenericAltInputInteractable Interactable = interactable;
        internal readonly MeshFilter Mesh = mesh;
        internal SpriteRenderer Fallback;
        internal Sprite Sprite;
    }
}