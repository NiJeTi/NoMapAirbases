using NuclearOption.UIStyleSystem;
using UnityEngine;

namespace NoMapAirbases.Visuals.Crosses;

internal static class CrossIcon
{
    private const int TextureSize = 128;
    private const float LineWidth = 20f;
    private const float Margin = 2f;
    private const float IconScale = 10f;

    private static Sprite? _sprite;

    public static void Apply(UnitMapIcon icon)
    {
        icon.iconImage.sprite = _sprite ??= CreateSprite();
        Paint(icon);
    }

    public static void Paint(UnitMapIcon icon)
    {
        var hq = icon.unit.NetworkHQ;
        icon.iconImage.color = DynamicMap.GetFactionMode(hq, true) == FactionMode.Spectator
            ? hq.faction.color
            : ThemeManager.Active.ColorTheme.MapIconFriendly;
    }

    public static void Scale(UnitMapIcon icon, float mapInverseScale)
    {
        icon.iconImage.transform.localScale =
            mapInverseScale * IconScale * SceneSingleton<MapOptions>.i.iconSize * Vector3.one;
    }

    private static Sprite CreateSprite()
    {
        var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);

        const float max = TextureSize - 1f;
        const float halfWidth = LineWidth / 2f;
        const float low = Margin + halfWidth;
        const float high = max - Margin - halfWidth;

        for (var y = 0; y < TextureSize; y++)
        {
            for (var x = 0; x < TextureSize; x++)
            {
                var alpha = 0f;
                if (x >= low - halfWidth && x <= high + halfWidth && y >= low - halfWidth && y <= high + halfWidth)
                {
                    var main = Mathf.Abs(x - y) / Mathf.Sqrt(2f);
                    var anti = Mathf.Abs(x + y - max) / Mathf.Sqrt(2f);
                    alpha = Mathf.Clamp01(halfWidth - Mathf.Min(main, anti) + 0.5f);
                }

                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize), new Vector2(0.5f, 0.5f));
    }
}
