using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using HarmonyLib;
using NoMapAirbases.Repairs;
using NuclearOption.UIStyleSystem;
using UnityEngine;
using UnityEngine.UI;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class MapToolTip_RefreshAirbase
{
    private static readonly string[] AirbaseRows = ["HPAD", "REV", "HGR-M", "HGR-H"];

    private static readonly string[] CarrierRows = ["SHP"];

    private static readonly AccessTools.FieldRef<MapToolTip, List<TooltipItem>> ListToolTipsRef =
        AccessTools.FieldRefAccess<MapToolTip, List<TooltipItem>>("listToolTips");

    private static readonly MethodInfo RefreshAirbaseTooltip =
        AccessTools.Method(typeof(MapToolTip), nameof(MapToolTip.RefreshAirbaseTooltip));

    private static readonly MethodInfo RefreshCarrierTooltip =
        AccessTools.Method(typeof(MapToolTip), nameof(MapToolTip.RefreshCarrierTooltip));

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        return [RefreshAirbaseTooltip, RefreshCarrierTooltip];
    }

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(MapToolTip __instance, Airbase airbase, MethodBase __originalMethod)
    {
        if (!GameManager.IsLocalHQ(airbase.CurrentHQ))
        {
            return;
        }

        var codes = __originalMethod == RefreshAirbaseTooltip ? AirbaseRows : CarrierRows;
        var total = new int[codes.Length];
        var working = new int[codes.Length];

        foreach (var hangar in airbase.hangars)
        {
            var row = Array.IndexOf(codes, hangar.attachedUnit.definition.code);
            if (row < 0)
            {
                continue;
            }

            total[row]++;
            if (!airbase.disabled && !hangar.Disabled)
            {
                working[row]++;
            }
        }

        var items = ListToolTipsRef(__instance);
        for (var i = 0; i < codes.Length; i++)
        {
            var item = items[i];
            if (total[i] == 0)
            {
                item.gameObject.SetActive(false);
                continue;
            }

            item.gameObject.SetActive(true);
            item.value.text = $"{working[i]}/{total[i]}";
            item.SetColor(RowColor(working[i], total[i]));
        }
    }

    private static Color RowColor(int working, int total)
    {
        if (working == total)
        {
            return Color.white;
        }

        if (working == 0)
        {
            return Color.grey;
        }

        return ThemeManager.Active.ColorTheme.Warning;
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(MapToolTip), nameof(MapToolTip.RefreshGroundUnitTooltip))]
internal static class MapToolTip_RefreshGroundUnitTooltip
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

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(MapToolTip __instance, Unit unit)
    {
        var item = ListToolTipsRef(__instance)[RepairRow];
        var circle1 = Circle1Ref(__instance);
        var circle2 = Circle2Ref(__instance);

        if (!CevRepair.TryGetRepair(unit, out var building, out var repairRate))
        {
            item.gameObject.SetActive(false);
            ResetFill(circle1);
            ResetFill(circle2);
            return;
        }

        var (progress, secondsLeft) = RepairTracker.GetProgress(building, repairRate);

        item.gameObject.SetActive(true);
        item.Setup(null, Color.white, $"{building.unitName} - {secondsLeft} s", null);

        SetRing(__instance, circle1, true, progress, ThemeManager.Active.ColorTheme.AllClear);
        SetRing(__instance, circle2, false, 1f - progress, Color.grey);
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
