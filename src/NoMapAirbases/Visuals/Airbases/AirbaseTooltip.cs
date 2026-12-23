using HarmonyLib;
using NuclearOption.UIStyleSystem;
using UnityEngine;

namespace NoMapAirbases.Visuals.Airbases;

internal static class AirbaseTooltip
{
    private static readonly string[] AirbaseRows = ["HPAD", "REV", "HGR-M", "HGR-H"];

    private static readonly string[] CarrierRows = ["SHP"];

    private static readonly AccessTools.FieldRef<MapToolTip, List<TooltipItem>> ListToolTipsRef =
        AccessTools.FieldRefAccess<MapToolTip, List<TooltipItem>>("listToolTips");

    public static void ApplyAirbase(MapToolTip toolTip, Airbase airbase)
    {
        Apply(toolTip, airbase, AirbaseRows);
    }

    public static void ApplyCarrier(MapToolTip toolTip, Airbase airbase)
    {
        Apply(toolTip, airbase, CarrierRows);
    }

    private static void Apply(MapToolTip toolTip, Airbase airbase, string[] codes)
    {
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

        var items = ListToolTipsRef(toolTip);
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
