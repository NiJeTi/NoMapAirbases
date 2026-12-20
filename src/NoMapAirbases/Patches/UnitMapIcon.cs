using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using NoMapAirbases.Repairs;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(UnitMapIcon), nameof(UnitMapIcon.UpdateColor))]
internal static class UnitMapIcon_UpdateColor
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(UnitMapIcon __instance)
    {
        if (!CevRepair.IsCev(__instance.unit))
        {
            return;
        }

        CevRing.Apply(__instance);
    }
}
