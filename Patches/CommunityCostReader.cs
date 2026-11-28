using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DiskCardGame.Patches;

internal sealed class CommunityCostReader
{
    private delegate (int Blood, int Bones, int Energy, IReadOnlyList<GemType> Gems, IEnumerable<(object Definition, int Amount)> Custom)
        ReadCosts(CardInfo info, PlayableCard playableCard);

    private static readonly Lazy<CommunityCostReader> reader = new(BindAvailable);
    private readonly ReadCosts read;
    private readonly MethodInfo customTexture;
    private readonly ConditionalWeakTable<object, Dictionary<int, Texture2D>> customTextures = new();

    internal static CommunityCostReader Current => reader.Value;
    internal Func<string, Texture2D> GetTexture { get; }

    private CommunityCostReader(ReadCosts read, MethodInfo getTexture, MethodInfo customTexture)
    {
        this.read = read;
        this.customTexture = customTexture;
        GetTexture = (Func<string, Texture2D>)Delegate.CreateDelegate(typeof(Func<string, Texture2D>), getTexture);
    }

    private static CommunityCostReader BindAvailable()
    {
        MethodInfo getTexture = CommunityPatchCompatibility.FindMethod("CardCostRender", "GetTextureByName", typeof(string));
        MethodInfo readCosts = CommunityPatchCompatibility.FindMethod("CardCostRender", "GetDisplayCosts", typeof(CardInfo), typeof(PlayableCard));
        const string apiGuid = CommunityPatchCompatibility.ApiGuid;
        return Bind(readCosts, getTexture) ?? BindLegacy(getTexture,
            CommunityPatchCompatibility.FindPluginType(apiGuid, "InscryptionAPI.Card.CardExtensions"),
            CommunityPatchCompatibility.FindPluginType(apiGuid, "InscryptionAPI.CardCosts.CardCostManager"),
            CommunityPatchCompatibility.FindPluginType(apiGuid, "InscryptionAPI.CardCosts.CustomCardCost"));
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
        MethodInfo customTexture = FindCustomTexture(definition?.FieldType);
        if (amount?.FieldType != typeof(int) || customTexture == null)
            return null;

        return new CommunityCostReader((info, playableCard) =>
        {
            object result = readCosts.Invoke(null, new object[] { info, playableCard });
            var entries = ((IEnumerable)custom.GetValue(result)).Cast<object>()
                .Select(value => (definition.GetValue(value), (int)amount.GetValue(value)));
            return ((int)blood.GetValue(result), (int)bones.GetValue(result), (int)energy.GetValue(result),
                (IReadOnlyList<GemType>)gems.GetValue(result), entries);
        }, getTexture, customTexture);
    }

    internal static CommunityCostReader BindLegacy(MethodInfo getTexture, Type extensions, Type manager, Type component)
    {
        if (getTexture?.IsStatic != true || getTexture.ReturnType != typeof(Texture2D)
            || extensions == null || manager == null || component == null)
            return null;

        Type definition = manager.GetNestedType("FullCardCost");
        MethodInfo customTexture = FindCustomTexture(definition);
        FieldInfo definitionName = definition?.GetField("CostName");
        PropertyInfo componentName = component.GetProperty("CostName");
        MethodInfo allCosts = manager.GetProperty("AllCustomCosts")?.GetGetMethod();
        if (customTexture == null || definitionName?.FieldType != typeof(string) || componentName?.PropertyType != typeof(string)
            || allCosts?.IsStatic != true || allCosts.ReturnType != typeof(List<>).MakeGenericType(definition))
            return null;

        MethodInfo Method(string name, Type returns, params Type[] parameters)
        {
            MethodInfo method = CommunityPatchCompatibility.FindDeclaredMethod(extensions, name, parameters);
            return method?.IsStatic == true && method.ReturnType == returns ? method : null;
        }

        MethodInfo blood = Method("BloodCost", typeof(int), typeof(PlayableCard));
        MethodInfo bones = Method("BonesCost", typeof(int), typeof(PlayableCard));
        MethodInfo gems = Method("GemsCost", typeof(List<GemType>), typeof(PlayableCard));
        MethodInfo previewCosts = Method("GetCustomCosts", allCosts.ReturnType, typeof(CardInfo));
        MethodInfo liveCosts = Method("GetCustomCardCosts", typeof(List<>).MakeGenericType(component), typeof(Card));
        MethodInfo previewAmount = Method("GetCustomCost", typeof(int), typeof(CardInfo), definition);
        MethodInfo liveAmount = Method("GetCustomCost", typeof(int), typeof(PlayableCard), definition);
        if (blood == null || bones == null || gems == null || previewCosts == null || liveCosts == null || previewAmount == null || liveAmount == null)
            return null;

        var readBlood = (Func<PlayableCard, int>)Delegate.CreateDelegate(typeof(Func<PlayableCard, int>), blood);
        var readBones = (Func<PlayableCard, int>)Delegate.CreateDelegate(typeof(Func<PlayableCard, int>), bones);
        var readGems = (Func<PlayableCard, List<GemType>>)Delegate.CreateDelegate(typeof(Func<PlayableCard, List<GemType>>), gems);
        return new CommunityCostReader(ReadLegacy, getTexture, customTexture);

        (int, int, int, IReadOnlyList<GemType>, IEnumerable<(object, int)>) ReadLegacy(CardInfo info, PlayableCard playableCard)
        {
            bool live = playableCard != null;
            int bloodCost = live ? readBlood(playableCard) : info.BloodCost;
            int bonesCost = live ? readBones(playableCard) : info.BonesCost;
            int energyCost = live ? playableCard.EnergyCost : info.EnergyCost;
            List<GemType> gemsCost = live ? readGems(playableCard) : info.GemsCost;
            object card = live ? (object)playableCard : info;
            IEnumerable<object> definitions = ((IEnumerable)(live ? liveCosts : previewCosts).Invoke(null, new[] { card })).Cast<object>();
            if (live)
            {
                IEnumerable<object> registered = ((IEnumerable)allCosts.Invoke(null, null)).Cast<object>();
                definitions = definitions.Select(cost => registered.FirstOrDefault(candidate =>
                    (string)definitionName.GetValue(candidate) == (string)componentName.GetValue(cost)));
            }

            var custom = definitions.Where(cost => cost != null)
                .Select(cost => (cost, (int)(live ? liveAmount : previewAmount).Invoke(null, new[] { card, cost }))).ToArray();
            return (bloodCost, bonesCost, energyCost, Array.AsReadOnly(gemsCost.ToArray()), custom);
        }
    }

    private static MethodInfo FindCustomTexture(Type definition)
    {
        MethodInfo method = CommunityPatchCompatibility.FindDeclaredMethod(definition, "CostTexture", typeof(int), typeof(CardInfo), typeof(PlayableCard));
        return method?.IsStatic == false && method.ReturnType == typeof(Texture2D) ? method : null;
    }

    internal (int Blood, int Bones, int Energy, IReadOnlyList<GemType> Gems, IEnumerable<(object Definition, int Amount)> Custom)
        Read(CardInfo info, PlayableCard playableCard) => read(info, playableCard);

    internal Texture2D GetCustomTexture((object Definition, int Amount) entry, CardInfo info, PlayableCard playableCard)
    {
        var (cost, value) = entry;
        if (cost == null)
        {
            return null;
        }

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
