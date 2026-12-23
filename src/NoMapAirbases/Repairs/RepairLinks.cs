using UnityEngine;

namespace NoMapAirbases.Repairs;

internal static class RepairLinks
{
    internal sealed record Link(UnitMapIcon Cev, Building Building, float RepairRate);

    private const float OrderInterval = 5f;
    private const float LinkInterval = 1f;

    private static readonly List<Link> Current = [];

    private static float _lastOrders = float.MinValue;
    private static float _lastLinks = float.MinValue;

    public static IReadOnlyList<Link> Links => Current;

    public static void Tick(DynamicMap map)
    {
        var requestOrders = Time.time - _lastOrders >= OrderInterval;
        var rebuildLinks = Time.time - _lastLinks >= LinkInterval;
        if (!requestOrders && !rebuildLinks)
        {
            return;
        }

        if (requestOrders)
        {
            _lastOrders = Time.time;
        }

        if (rebuildLinks)
        {
            _lastLinks = Time.time;
            Current.Clear();
        }

        foreach (var mapIcon in map.mapIcons)
        {
            if (mapIcon is not UnitMapIcon icon || icon.unit == null || !CevRepair.IsShownCev(icon.unit))
            {
                continue;
            }

            if (requestOrders)
            {
                CevRepair.RequestOrder(icon.unit);
            }

            if (rebuildLinks && CevRepair.TryGetTarget(icon.unit, out var building, out var repairRate))
            {
                Current.Add(new Link(icon, building, repairRate));
            }
        }
    }

    public static bool TryGetRate(Building building, out float repairRate)
    {
        foreach (var link in Current)
        {
            if (link.Building != building)
            {
                continue;
            }

            repairRate = link.RepairRate;
            return true;
        }

        repairRate = 0f;
        return false;
    }
}
