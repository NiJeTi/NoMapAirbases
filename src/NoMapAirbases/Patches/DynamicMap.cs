using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using HarmonyLib;
using NoMapAirbases.Mfd;
using NoMapAirbases.Repairs;
using NoMapAirbases.Visuals.Crosses;
using NoMapAirbases.Visuals.Lines;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(DynamicMap), nameof(DynamicMap.Maximize))]
internal static class DynamicMap_Maximize
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(DynamicMap __instance)
    {
        if (!GameManager.GetLocalAircraft(out _))
        {
            return;
        }

        __instance.ShowAirbases();
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class DynamicMap_Update
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(typeof(DynamicMap), "Update");
    }

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(DynamicMap __instance)
    {
        RepairLinks.Tick(__instance);
        RepairLines.Draw(__instance);
        MapScreen.Sync();
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(DynamicMap), nameof(DynamicMap.GenerateMap))]
internal static class DynamicMap_GenerateMap
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(DynamicMap __instance)
    {
        CrossMarkers.SpawnAll(__instance);
    }
}
