using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using HarmonyLib;
using NuclearOption.UIStyleSystem;
using UnityEngine;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class MapToolTip_RefreshAirbase
{
    private static readonly string[] AirbaseRows = ["HPAD", "REV", "HGR-M", "HGR-H"];

    private static readonly string[] CarrierRows = ["SHP"];

    private static readonly MethodInfo RefreshAirbaseTooltip =
        AccessTools.Method(typeof(MapToolTip), nameof(MapToolTip.RefreshAirbaseTooltip));

    private static readonly MethodInfo RefreshCarrierTooltip =
        AccessTools.Method(typeof(MapToolTip), nameof(MapToolTip.RefreshCarrierTooltip));

    private static readonly AccessTools.FieldRef<MapToolTip, List<TooltipItem>> ListToolTipsRef =
        AccessTools.FieldRefAccess<MapToolTip, List<TooltipItem>>("listToolTips");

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
