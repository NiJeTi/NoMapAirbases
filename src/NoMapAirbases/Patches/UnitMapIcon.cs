using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using HarmonyLib;
using NoMapAirbases.Repairs;
using NoMapAirbases.Visuals.Cevs;
using NoMapAirbases.Visuals.Crosses;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(UnitMapIcon), nameof(UnitMapIcon.UpdateColor))]
internal static class UnitMapIcon_UpdateColor
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(UnitMapIcon __instance)
    {
        if (CrossMarkers.IsCross(__instance.unit))
        {
            CrossIcon.Apply(__instance);
            return;
        }

        if (!CevRepair.IsCev(__instance.unit))
        {
            return;
        }

        CevRing.Apply(__instance);
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(UnitMapIcon), nameof(UnitMapIcon.UpdateIcon))]
internal static class UnitMapIcon_UpdateIcon
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(UnitMapIcon __instance, float mapInverseScale)
    {
        if (!CrossMarkers.IsCross(__instance.unit))
        {
            return;
        }

        CrossIcon.Scale(__instance, mapInverseScale);
        CrossIcon.Paint(__instance);
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class UnitMapIcon_OnUnitDisabled
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(typeof(UnitMapIcon), "UnitMapIcon_OnUnitDisabled");
    }

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static bool Prefix(UnitMapIcon __instance, Unit unit)
    {
        if (unit is not Building building || !CrossMarkers.IsCandidate(building))
        {
            return true;
        }

        CrossMarkers.OnDisabled(SceneSingleton<DynamicMap>.i, __instance);
        return false;
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(UnitMapIcon), nameof(UnitMapIcon.ClickIcon))]
internal static class UnitMapIcon_ClickIcon
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static bool Prefix(UnitMapIcon __instance)
    {
        return !CrossMarkers.IsCross(__instance.unit);
    }
}
