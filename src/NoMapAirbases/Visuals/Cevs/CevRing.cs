using UnityEngine;
using UnityEngine.UI;

namespace NoMapAirbases.Visuals.Cevs;

internal static class CevRing
{
    private const string Name = "CevRing";

    private const float SizeFactor = 1.8f;

    private const int TextureSize = 128;

    private const float LineWidth = 10f;

    private static Sprite? _sprite;

    public static void Apply(UnitMapIcon icon)
    {
        var transform = icon.iconImage.transform.Find(Name);
        var ring = transform != null ? transform.GetComponent<Image>() : Create(icon);
        ring.color = icon.iconImage.color;
        ring.enabled = Plugin.Settings.ShowCevs.Value && Factions.IsShown(icon.unit);
    }

    private static Image Create(UnitMapIcon icon)
    {
        var ring = new GameObject(Name).AddComponent<Image>();
        ring.transform.SetParent(icon.iconImage.transform, false);
        ring.rectTransform.sizeDelta = SizeFactor * icon.iconImage.rectTransform.rect.size;
        ring.sprite = _sprite ??= CreateSprite();
        ring.raycastTarget = false;
        return ring;
    }

    private static Sprite CreateSprite()
    {
        var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
        var center = new Vector2((TextureSize - 1) / 2f, (TextureSize - 1) / 2f);
        
        const float outer = TextureSize / 2f;
        const float inner = outer - LineWidth;
        
        for (var y = 0; y < TextureSize; y++)
        {
            for (var x = 0; x < TextureSize; x++)
            {
                var distance = Vector2.Distance(new Vector2(x, y), center);
                var alpha = Mathf.Clamp01(outer - distance) * Mathf.Clamp01(distance - inner);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize), new Vector2(0.5f, 0.5f));
    }
}
