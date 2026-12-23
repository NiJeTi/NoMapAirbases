using NoMapAirbases.Repairs;
using NoMapAirbases.Visuals.Cevs;
using NoMapAirbases.Visuals.Crosses;

namespace NoMapAirbases.Visuals;

internal static class VisualToggles
{
    public static void Subscribe(Settings settings)
    {
        settings.ShowCevs.SettingChanged += (_, _) => RefreshCevs();
        settings.ShowBuildings.SettingChanged += (_, _) => RefreshBuildings(settings.ShowBuildings.Value);
    }

    private static void RefreshCevs()
    {
        var map = SceneSingleton<DynamicMap>.i;
        if (map == null)
        {
            return;
        }

        foreach (var mapIcon in map.mapIcons)
        {
            if (mapIcon is UnitMapIcon icon && icon.unit != null && CevRepair.IsCev(icon.unit))
            {
                CevRing.Apply(icon);
            }
        }
    }

    private static void RefreshBuildings(bool show)
    {
        var map = SceneSingleton<DynamicMap>.i;
        if (map == null)
        {
            return;
        }

        if (show)
        {
            CrossMarkers.SpawnAll(map);
        }
        else
        {
            CrossMarkers.RemoveAll(map);
        }
    }
}
