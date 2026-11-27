using System.Globalization;
using UnityEngine;

namespace DiskCardGame.Patches;

internal static class CommunityCostSprite
{
    private const int CellWidth = 64;
    private const int CellHeight = 28;
    private const int RowsPerColumn = 4;
    private const int IconGap = 1;

    internal static Sprite Create(CommunityCostReader reader, CardInfo info, PlayableCard playableCard, bool includeBones, out int bones)
    {
        var costs = reader.Read(info, playableCard);
        bones = costs.Bones;
        List<Texture2D[]> rows = new();
        var gems = new[] { (GemType.Orange, "o"), (GemType.Green, "g"), (GemType.Blue, "b") };
        if (costs.Gems.Count <= 3)
        {
            AddRow(rows, from gem in gems
                         from color in costs.Gems
                         where color == gem.Item1
                         select reader.GetTexture("mox_cost_" + gem.Item2));
        }
        else
        {
            foreach ((GemType color, string suffix) in gems)
            {
                int count = costs.Gems.Count(gem => gem == color);
                if (count > 0)
                {
                    AddRow(rows, CountedIcon(reader, "mox_cost_" + suffix, count));
                }
            }
        }

        AddVanillaCost(rows, reader, "energy_cost_", costs.Energy, 6);
        if (includeBones)
        {
            AddVanillaCost(rows, reader, "bone_cost_", costs.Bones, 15);
        }
        AddVanillaCost(rows, reader, "blood_cost_", costs.Blood, 13);
        foreach (object entry in costs.Custom)
        {
            AddRow(rows, new[] { reader.GetCustomTexture(entry, info, playableCard) });
        }

        return rows.Count == 0 ? null : Compose(rows);
    }

    private static void AddVanillaCost(List<Texture2D[]> rows, CommunityCostReader reader, string prefix, int count, int maxSprite)
    {
        if (count > 0)
        {
            AddRow(rows, count <= maxSprite ? new[] { reader.GetTexture(prefix + count) } : CountedIcon(reader, prefix + "1", count));
        }
    }

    private static IEnumerable<Texture2D> CountedIcon(CommunityCostReader reader, string icon, int count)
    {
        yield return reader.GetTexture(icon);
        if (count > 1)
        {
            yield return reader.GetTexture("Display_x_small");
            foreach (char digit in count.ToString(CultureInfo.InvariantCulture))
            {
                yield return reader.GetTexture($"Display_{digit}_small");
            }
        }
    }

    private static void AddRow(List<Texture2D[]> rows, IEnumerable<Texture2D> icons)
    {
        Texture2D[] textures = icons.Where(texture => texture != null).ToArray();
        if (textures.Length > 0)
        {
            rows.Add(textures);
        }
    }

    private static Sprite Compose(List<Texture2D[]> rows)
    {
        int columns = (rows.Count + RowsPerColumn - 1) / RowsPerColumn;
        int width = CellWidth * columns;
        int height = CellHeight * Math.Min(rows.Count, RowsPerColumn);
        Color32[] pixels = new Color32[width * height];
        for (int index = 0; index < rows.Count; index++)
        {
            int x = width - CellWidth * (index / RowsPerColumn + 1);
            int y = height - CellHeight * (index % RowsPerColumn + 1);
            DrawRow(rows[index], pixels, width, x, y);
        }

        Texture2D texture = new(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        try
        {
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Vector2 pivot = new(1f - CellWidth / (2f * width), 1f - CellHeight / (2f * height));
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), pivot, 100f * columns, 0, SpriteMeshType.FullRect);
        }
        catch
        {
            UnityEngine.Object.Destroy(texture);
            throw;
        }
    }

    private static void DrawRow(Texture2D[] icons, Color32[] pixels, int stride, int cellX, int cellY)
    {
        int contentWidth = icons.Sum(icon => icon.width) + IconGap * (icons.Length - 1);
        int contentHeight = icons.Max(icon => icon.height);
        float scale = Mathf.Min(1f, Mathf.Min((float)CellWidth / contentWidth, (float)CellHeight / contentHeight));
        int xOrigin = cellX + (CellWidth - Mathf.RoundToInt(contentWidth * scale)) / 2;
        int offset = 0;
        foreach (Texture2D icon in icons)
        {
            int xStart = xOrigin + Mathf.RoundToInt(offset * scale);
            int width = xOrigin + Mathf.RoundToInt((offset + icon.width) * scale) - xStart;
            int height = Mathf.RoundToInt(icon.height * scale);
            offset += icon.width + IconGap;
            if (width == 0 || height == 0)
            {
                continue;
            }

            int yStart = cellY + (CellHeight - height) / 2;
            Color32[] source = ReadPixels(icon);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[(yStart + y) * stride + xStart + x] = source[y * icon.height / height * icon.width + x * icon.width / width];
                }
            }
        }
    }

    private static Color32[] ReadPixels(Texture2D icon)
    {
        if (icon.isReadable)
        {
            return icon.GetPixels32();
        }

        RenderTexture previous = RenderTexture.active;
        RenderTexture target = RenderTexture.GetTemporary(icon.width, icon.height, 0, RenderTextureFormat.ARGB32);
        Texture2D copy = null;
        try
        {
            Graphics.Blit(icon, target);
            RenderTexture.active = target;
            copy = new Texture2D(icon.width, icon.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0f, 0f, icon.width, icon.height), 0, 0, false);
            return copy.GetPixels32();
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.Destroy(copy);
        }
    }
}
