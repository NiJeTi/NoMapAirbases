using BepInEx;
using HarmonyLib;
using NoMapAirbases.Mfd;
using NoMapAirbases.Visuals;

namespace NoMapAirbases;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
internal sealed class Plugin : BaseUnityPlugin
{
    public static Settings Settings { get; private set; } = null!;

    private Harmony? _harmony;

    private void Awake()
    {
        try
        {
            Settings = Settings.Init(Config);
            VisualToggles.Subscribe(Settings);
            MapScreen.Subscribe(Settings);

            _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            _harmony.PatchAll();
        }
        catch (Exception e)
        {
            enabled = false;
            Logger.LogError($"Failed to patch: {e}");
            return;
        }

        Logger.LogInfo("Patch successful");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }
}
