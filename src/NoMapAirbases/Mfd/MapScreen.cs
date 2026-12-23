using HarmonyLib;

namespace NoMapAirbases.Mfd;

internal static class MapScreen
{
    private static readonly AccessTools.FieldRef<MapOptions_ToggleButton, string> VariableNameRef =
        AccessTools.FieldRefAccess<MapOptions_ToggleButton, string>("variableName");

    private static readonly List<(MapOptions_ToggleButton Button, Func<bool> State)> Toggles = [];

    private static bool _dirty;

    public static void Subscribe(Settings settings)
    {
        settings.ShowAirbases.SettingChanged += (_, _) => OnAirbasesChanged(settings.ShowAirbases.Value);
        settings.ShowCevs.SettingChanged += (_, _) => _dirty = true;
        settings.ShowBuildings.SettingChanged += (_, _) => _dirty = true;
    }

    public static void Attach(MapOptions options)
    {
        Toggles.Clear();

        options.showAirbaseIcon = Plugin.Settings.ShowAirbases.Value;

        var airbase = options.screen.displayPanel
            .GetComponentsInChildren<MapOptions_ToggleButton>(true)
            .FirstOrDefault(b => VariableNameRef(b) == nameof(MapOptions.showAirbaseIcon));
        if (airbase != null)
        {
            Track(airbase, () => options.showAirbaseIcon);
        }

        RepairsSection.Create(options);

        _dirty = true;
    }

    public static void Track(MapOptions_ToggleButton button, Func<bool> state)
    {
        Toggles.Add((button, state));
    }

    public static void Sync()
    {
        if (!_dirty)
        {
            return;
        }

        _dirty = false;
        Toggles.RemoveAll(t => t.Button == null);

        foreach (var (button, state) in Toggles)
        {
            button.Set(state());
        }
    }

    private static void OnAirbasesChanged(bool show)
    {
        _dirty = true;

        var options = SceneSingleton<MapOptions>.i;
        if (options != null)
        {
            options.showAirbaseIcon = show;
        }
    }
}
