using System.Diagnostics.CodeAnalysis;
using HarmonyLib;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(MapOptions), nameof(MapOptions.ToggleShowAirbaseIcons))]
internal static class MapOptions_ToggleShowAirbaseIcons
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(MapOptions __instance)
    {
        Plugin.Settings.ShowAirbases.Value = __instance.showAirbaseIcon;
    }
}
