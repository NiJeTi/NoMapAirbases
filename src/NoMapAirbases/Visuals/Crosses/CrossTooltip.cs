using HarmonyLib;
using NoMapAirbases.Repairs;
using NuclearOption.UIStyleSystem;
using UnityEngine;
using UnityEngine.UI;

namespace NoMapAirbases.Visuals.Crosses;

internal static class CrossTooltip
{
    private const int RepairRow = 3;

    private const float RingSize = 50f;

    private static readonly AccessTools.FieldRef<MapToolTip, List<TooltipItem>> ListToolTipsRef =
        AccessTools.FieldRefAccess<MapToolTip, List<TooltipItem>>("listToolTips");

    private static readonly AccessTools.FieldRef<MapToolTip, Image> Circle1Ref =
        AccessTools.FieldRefAccess<MapToolTip, Image>("circle1");

    private static readonly AccessTools.FieldRef<MapToolTip, Image> Circle2Ref =
        AccessTools.FieldRefAccess<MapToolTip, Image>("circle2");

    private static readonly AccessTools.FieldRef<MapToolTip, Sprite> CircleThickRef =
        AccessTools.FieldRefAccess<MapToolTip, Sprite>("circleThick");

    public static void Apply(MapToolTip toolTip, Building building)
    {
        var items = ListToolTipsRef(toolTip);
        for (var i = 0; i < RepairRow; i++)
        {
            items[i].gameObject.SetActive(false);
        }

        if (!RepairTracker.IsTicking(building) || !RepairLinks.TryGetRate(building, out var repairRate))
        {
            Reset(toolTip);
            Circle1Ref(toolTip).enabled = false;
            Circle2Ref(toolTip).enabled = false;
            return;
        }

        var (progress, secondsLeft) = RepairTracker.GetProgress(building, repairRate);

        var item = items[RepairRow];
        item.gameObject.SetActive(true);
        item.Setup(null, Color.white, $"{building.unitName} - {secondsLeft} s", null);

        SetRing(toolTip, Circle1Ref(toolTip), true, progress, ThemeManager.Active.ColorTheme.AllClear);
        SetRing(toolTip, Circle2Ref(toolTip), false, 1f - progress, Color.grey);
    }

    public static void Reset(MapToolTip toolTip)
    {
        ListToolTipsRef(toolTip)[RepairRow].gameObject.SetActive(false);
        ResetFill(Circle1Ref(toolTip));
        ResetFill(Circle2Ref(toolTip));
    }

    private static void SetRing(MapToolTip toolTip, Image circle, bool clockwise, float fill, Color color)
    {
        circle.transform.localScale = Vector3.one;
        circle.rectTransform.sizeDelta = RingSize * Vector2.one;
        circle.sprite = CircleThickRef(toolTip);
        circle.enabled = true;
        circle.fillClockwise = clockwise;
        circle.fillAmount = fill;
        circle.color = color;
    }

    private static void ResetFill(Image circle)
    {
        circle.fillClockwise = true;
        circle.fillAmount = 1f;
    }
}
