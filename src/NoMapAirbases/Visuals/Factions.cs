namespace NoMapAirbases.Visuals;

internal static class Factions
{
    public static bool IsShown(Unit unit)
    {
        var mode = DynamicMap.GetFactionMode(unit.NetworkHQ, true);
        return mode is FactionMode.Friendly or FactionMode.Spectator;
    }
}
