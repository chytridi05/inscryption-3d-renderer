using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DiskCardGame.Patches;

internal sealed class CommunityCostReader
{
    private static readonly Lazy<CommunityCostReader> reader = new(() => Bind(
        CommunityPatchCompatibility.FindMethod("CardCostRender", "GetDisplayCosts", typeof(CardInfo), typeof(PlayableCard)),
        CommunityPatchCompatibility.FindMethod("CardCostRender", "GetTextureByName", typeof(string))));

    private readonly MethodInfo readCosts;
    private readonly PropertyInfo blood;
    private readonly PropertyInfo bones;
    private readonly PropertyInfo energy;
    private readonly PropertyInfo gems;
    private readonly PropertyInfo custom;
    private readonly FieldInfo definition;
    private readonly FieldInfo amount;
    private readonly MethodInfo customTexture;
    private readonly ConditionalWeakTable<object, Dictionary<int, Texture2D>> customTextures = new();

    internal static CommunityCostReader Current => reader.Value;
    internal Func<string, Texture2D> GetTexture { get; }

    private CommunityCostReader(MethodInfo readCosts, MethodInfo getTexture, PropertyInfo blood, PropertyInfo bones,
        PropertyInfo energy, PropertyInfo gems, PropertyInfo custom, FieldInfo definition, FieldInfo amount, MethodInfo customTexture)
    {
        this.readCosts = readCosts;
        this.blood = blood;
        this.bones = bones;
        this.energy = energy;
        this.gems = gems;
        this.custom = custom;
        this.definition = definition;
        this.amount = amount;
        this.customTexture = customTexture;
        GetTexture = (Func<string, Texture2D>)Delegate.CreateDelegate(typeof(Func<string, Texture2D>), getTexture);
    }

    internal static CommunityCostReader Bind(MethodInfo readCosts, MethodInfo getTexture)
    {
        if (readCosts?.IsStatic != true || getTexture?.IsStatic != true || getTexture.ReturnType != typeof(Texture2D))
            return null;

        Type result = readCosts.ReturnType;
        PropertyInfo blood = result.GetProperty("BloodCost");
        PropertyInfo bones = result.GetProperty("BonesCost");
        PropertyInfo energy = result.GetProperty("EnergyCost");
        PropertyInfo gems = result.GetProperty("GemsCost");
        PropertyInfo custom = result.GetProperty("CustomCosts");
        Type list = custom?.PropertyType;
        if (blood?.PropertyType != typeof(int) || bones?.PropertyType != typeof(int) || energy?.PropertyType != typeof(int)
            || gems?.PropertyType != typeof(IReadOnlyList<GemType>) || list?.IsGenericType != true
            || list.GetGenericTypeDefinition() != typeof(IReadOnlyList<>))
        {
            return null;
        }

        Type entry = list.GetGenericArguments()[0];
        FieldInfo definition = entry.GetField("Item1");
        FieldInfo amount = entry.GetField("Item2");
        MethodInfo customTexture = definition?.FieldType.GetMethod("CostTexture", new[] { typeof(int), typeof(CardInfo), typeof(PlayableCard) });
        if (amount?.FieldType != typeof(int) || customTexture?.ReturnType != typeof(Texture2D))
            return null;

        return new CommunityCostReader(readCosts, getTexture, blood, bones, energy, gems, custom, definition, amount, customTexture);
    }

    internal (int Blood, int Bones, int Energy, IReadOnlyList<GemType> Gems, IEnumerable Custom) Read(CardInfo info, PlayableCard playableCard)
    {
        object result = readCosts.Invoke(null, new object[] { info, playableCard });
        return ((int)blood.GetValue(result), (int)bones.GetValue(result), (int)energy.GetValue(result),
            (IReadOnlyList<GemType>)gems.GetValue(result), (IEnumerable)custom.GetValue(result));
    }

    internal Texture2D GetCustomTexture(object entry, CardInfo info, PlayableCard playableCard)
    {
        object cost = definition.GetValue(entry);
        if (cost == null)
        {
            return null;
        }

        int value = (int)amount.GetValue(entry);
        Dictionary<int, Texture2D> textures = customTextures.GetOrCreateValue(cost);
        if (textures.TryGetValue(value, out Texture2D texture) && texture != null)
        {
            return texture;
        }

        // Like the Community Patch 3D displays, reuse the registered texture for each cost amount.
        texture = (Texture2D)customTexture.Invoke(cost, new object[] { value, info, playableCard });
        if (texture != null)
        {
            textures[value] = texture;
        }
        else
        {
            textures.Remove(value);
        }
        return texture;
    }
}
