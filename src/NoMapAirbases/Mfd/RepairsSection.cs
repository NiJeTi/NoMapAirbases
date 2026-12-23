using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace NoMapAirbases.Mfd;

internal static class RepairsSection
{
    private const string Name = "NoMapAirbases.Repairs";
    private const string Title = "REPAIRS";
    private const string CevLabel = "CEV";
    private const string BuildingsLabel = "BUILDING";

    public static void Create(MapOptions options)
    {
        var template = options.screen.displayPanel.GetComponentInChildren<MapOptions_ToggleButton>(true);
        var section = (RectTransform)template.transform.parent.parent;
        var container = section.parent;

        var clone = container.Find(Name);
        if (clone == null)
        {
            clone = Clone(section, container);
        }

        Bind(clone);
    }

    private static RectTransform Clone(RectTransform section, Transform container)
    {
        var sections = container.Cast<RectTransform>()
            .Where(s => s.GetComponentInChildren<MapOptions_ToggleButton>(true) != null)
            .ToList();
        var last = sections[^1];

        var clone = Object.Instantiate(section, container);
        clone.name = Name;
        clone.SetSiblingIndex(last.GetSiblingIndex() + 1);

        if (container.GetComponent<LayoutGroup>() == null)
        {
            var gap = Bottom(sections[^2]) - Top(last);
            var position = clone.localPosition;
            position.y = Bottom(last) - gap - clone.rect.yMax;
            clone.localPosition = position;
        }

        return clone;
    }

    private static void Bind(Transform clone)
    {
        clone.GetComponentsInChildren<TextMeshProUGUI>(true)
            .First(t => t.GetComponentInParent<MapOptions_ToggleButton>(true) == null)
            .text = Title;

        var buttons = clone.GetComponentsInChildren<MapOptions_ToggleButton>(true);
        if (buttons.Length > 2)
        {
            Spread(
                (RectTransform)buttons[0].transform,
                (RectTransform)buttons[1].transform,
                (RectTransform)buttons[^1].transform);
        }

        foreach (var button in buttons.Skip(2))
        {
            Object.DestroyImmediate(button.gameObject);
        }

        ToggleButtons.Rebind(buttons[0], CevLabel, Plugin.Settings.ShowCevs);
        ToggleButtons.Rebind(buttons[1], BuildingsLabel, Plugin.Settings.ShowBuildings);
    }

    private static void Spread(RectTransform first, RectTransform second, RectTransform last)
    {
        var left = Left(first);
        var gap = Left(second) - Right(first);
        var width = (Right(last) - left - gap) / 2f;
        var laidOut = first.parent.GetComponent<LayoutGroup>() != null;

        RectTransform[] buttons = [first, second];
        for (var i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            button.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);

            if (laidOut)
            {
                if (!button.TryGetComponent<LayoutElement>(out var element))
                {
                    element = button.gameObject.AddComponent<LayoutElement>();
                }

                element.minWidth = width;
                element.preferredWidth = width;
                continue;
            }

            var position = button.localPosition;
            position.x = left + i * (width + gap) + button.pivot.x * width;
            button.localPosition = position;
        }
    }

    private static float Left(RectTransform rect)
    {
        return rect.localPosition.x + rect.rect.xMin;
    }

    private static float Right(RectTransform rect)
    {
        return rect.localPosition.x + rect.rect.xMax;
    }

    private static float Top(RectTransform rect)
    {
        return rect.localPosition.y + rect.rect.yMax;
    }

    private static float Bottom(RectTransform rect)
    {
        return rect.localPosition.y + rect.rect.yMin;
    }
}
