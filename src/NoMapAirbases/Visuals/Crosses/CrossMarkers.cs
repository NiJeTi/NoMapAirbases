using HarmonyLib;
using NoMapAirbases.Repairs;
using UnityEngine;

namespace NoMapAirbases.Visuals.Crosses;

internal static class CrossMarkers
{
    private static readonly AccessTools.FieldRef<DynamicMap, Dictionary<Unit, UnitMapIcon>> IconLookupRef =
        AccessTools.FieldRefAccess<DynamicMap, Dictionary<Unit, UnitMapIcon>>("iconLookup");

    public static bool IsCross(Unit unit)
    {
        return unit is Building { disabled: true };
    }

    public static bool IsCandidate(Building building)
    {
        return Plugin.Settings.ShowBuildings.Value
            && building.disabled
            && RepairTracker.IsRepairable(building)
            && Factions.IsShown(building)
            && building.definition.mapIconSize > 0f;
    }

    public static void SpawnAll(DynamicMap map)
    {
        foreach (var building in UnityEngine.Object.FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (IsCandidate(building))
            {
                Spawn(map, building);
            }
        }
    }

    public static void RemoveAll(DynamicMap map)
    {
        var crosses = map.mapIcons
            .OfType<UnitMapIcon>()
            .Select(icon => icon.unit)
            .OfType<Building>()
            .Where(IsCross)
            .ToList();
        if (crosses.Count == 0)
        {
            return;
        }

        map.HideTooltip();
        foreach (var building in crosses)
        {
            Remove(map, building);
        }
    }

    public static void OnRepaired(DynamicMap map, Building building)
    {
        Remove(map, building);
        if (Factions.IsShown(building))
        {
            map.AddIcon(building);
        }
    }

    public static void OnHqChanged(DynamicMap map, Building building)
    {
        if (!building.disabled)
        {
            return;
        }

        if (IsCandidate(building))
        {
            Spawn(map, building);
        }
        else
        {
            Remove(map, building);
        }
    }

    public static void OnDisabled(DynamicMap map, UnitMapIcon icon)
    {
        if (map.selectedIcons.Contains(icon))
        {
            map.DeselectIcon(icon.unit);
        }

        CrossIcon.Apply(icon);
    }

    private static void Spawn(DynamicMap map, Building building)
    {
        if (map.TryGetIcon(building, out _))
        {
            return;
        }

        var icon = UnityEngine.Object.Instantiate(map.unitMapIconPrefab, map.iconLayer.transform);
        icon.transform.localScale = Vector3.one;
        icon.SetIcon(building);
        map.mapIcons.Add(icon);
        IconLookupRef(map).Add(building, icon);
        CrossIcon.Apply(icon);
        icon.UpdateIcon(
            map.mapDisplayFactor,
            1f / map.mapImage.transform.localScale.x,
            map.mapImage.transform,
            DynamicMap.mapMaximized);
    }

    private static void Remove(DynamicMap map, Building building)
    {
        if (!map.TryGetIcon(building, out var icon))
        {
            return;
        }

        map.RemoveIcon(icon);
        icon.RemoveIcon();
    }
}
