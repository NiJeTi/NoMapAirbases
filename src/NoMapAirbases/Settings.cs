using BepInEx.Configuration;

namespace NoMapAirbases;

internal sealed class Settings
{
    private const string SectionGeneral = "General";

    public ConfigEntry<bool> ShowAirbases { get; }
    public ConfigEntry<bool> ShowCevs { get; }
    public ConfigEntry<bool> ShowBuildings { get; }

    private Settings(
        ConfigEntry<bool> showAirbases,
        ConfigEntry<bool> showCevs,
        ConfigEntry<bool> showBuildings
    )
    {
        ShowAirbases = showAirbases;
        ShowCevs = showCevs;
        ShowBuildings = showBuildings;
    }

    public static Settings Init(ConfigFile config)
    {
        var showAirbases = config.Bind(
            SectionGeneral, "ShowAirbases", true,
            "Show airbases on the map at all times."
        );
        var showCevs = config.Bind(
            SectionGeneral, "ShowCevs", true,
            "Mark own CEVs and draw lines to the buildings they repair."
        );
        var showBuildings = config.Bind(
            SectionGeneral, "ShowBuildings", true,
            "Mark own destroyed buildings and show their repair progress."
        );

        return new Settings(showAirbases, showCevs, showBuildings);
    }
}
