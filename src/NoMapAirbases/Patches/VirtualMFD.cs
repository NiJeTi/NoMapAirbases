using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using HarmonyLib;
using NoMapAirbases.Mfd;

namespace NoMapAirbases.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class VirtualMFD_Start
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(typeof(VirtualMFD), "Start");
    }

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix()
    {
        if (GameManager.gameState == GameState.Editor)
        {
            return;
        }

        MapScreen.Attach(SceneSingleton<MapOptions>.i);
    }
}
