using System.Diagnostics.CodeAnalysis;
using HarmonyLib;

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
