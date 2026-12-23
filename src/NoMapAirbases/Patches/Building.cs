using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using HarmonyLib;
using NoMapAirbases.Repairs;
using NoMapAirbases.Visuals;
using NoMapAirbases.Visuals.Crosses;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class Building_RpcToggleRepairStatus
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(typeof(Building), "UserCode_RpcToggleRepairStatus_1687816056");
    }

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(Building __instance, bool repairInProgress)
    {
        if (!repairInProgress || !Factions.IsShown(__instance))
        {
            return;
        }

        RepairTracker.OnTick(__instance);
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(Building), nameof(Building.UnitDisabled))]
internal static class Building_UnitDisabled
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(Building __instance, bool newState)
    {
        if (newState)
        {
            return;
        }

        RepairTracker.Forget(__instance);

        var map = SceneSingleton<DynamicMap>.i;
        if (map == null)
        {
            return;
        }

        CrossMarkers.OnRepaired(map, __instance);
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(Building), nameof(Building.HQChanged))]
internal static class Building_HQChanged
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(Building __instance)
    {
        RepairTracker.Forget(__instance);

        var map = SceneSingleton<DynamicMap>.i;
        if (map == null)
        {
            return;
        }

        CrossMarkers.OnHqChanged(map, __instance);
    }
}
