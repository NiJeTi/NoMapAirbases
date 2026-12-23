using BepInEx.Configuration;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace NoMapAirbases.Mfd;

internal static class ToggleButtons
{
    private static readonly AccessTools.FieldRef<MapOptions_ToggleButton, TextMeshProUGUI> LabelRef =
        AccessTools.FieldRefAccess<MapOptions_ToggleButton, TextMeshProUGUI>("label");

    private static readonly AccessTools.FieldRef<MapOptions_ToggleButton, MonoBehaviour?> ScriptRef =
        AccessTools.FieldRefAccess<MapOptions_ToggleButton, MonoBehaviour?>("script");

    private static readonly AccessTools.FieldRef<MapOptions_ToggleButton, string> VariableNameRef =
        AccessTools.FieldRefAccess<MapOptions_ToggleButton, string>("variableName");

    private static readonly AccessTools.FieldRef<MapOptions_ToggleButton, List<MapOptions_ToggleButton>>
        OtherButtonsRef =
            AccessTools.FieldRefAccess<MapOptions_ToggleButton, List<MapOptions_ToggleButton>>("otherButtons");

    public static void Rebind(MapOptions_ToggleButton button, string label, ConfigEntry<bool> entry)
    {
        ScriptRef(button) = null;
        VariableNameRef(button) = string.Empty;
        OtherButtonsRef(button) = [];

        LabelRef(button).text = label;

        button.OnToggleMethod = new MapOptions_ToggleButton.CallBackEvent();
        button.OnToggleMethod.AddListener(() => entry.Value = !entry.Value);

        button.Set(entry.Value);
        MapScreen.Track(button, () => entry.Value);
    }
}
