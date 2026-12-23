using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using HarmonyLib;
using NoMapAirbases.Visuals.Airbases;
using NoMapAirbases.Visuals.Crosses;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class MapToolTip_RefreshAirbase
{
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

        if (__originalMethod == RefreshAirbaseTooltip)
        {
            AirbaseTooltip.ApplyAirbase(__instance, airbase);
        }
        else
        {
            AirbaseTooltip.ApplyCarrier(__instance, airbase);
        }
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(MapToolTip), nameof(MapToolTip.RefreshGroundUnitTooltip))]
internal static class MapToolTip_RefreshGroundUnitTooltip
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(MapToolTip __instance, Unit unit)
    {
        if (unit is Building building && CrossMarkers.IsCross(building))
        {
            CrossTooltip.Apply(__instance, building);
            return;
        }

        CrossTooltip.Reset(__instance);
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(MapToolTip), nameof(MapToolTip.RefreshFactoryTooltip))]
internal static class MapToolTip_RefreshFactoryTooltip
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(MapToolTip __instance, Building building)
    {
        if (!CrossMarkers.IsCross(building))
        {
            return;
        }

        CrossTooltip.Apply(__instance, building);
    }
}
