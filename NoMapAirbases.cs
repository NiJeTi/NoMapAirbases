#:property OutputType=Library
#:property OutputPath=$(MSBuildThisFileDirectory)bin/
#:property AppendTargetFrameworkToOutputPath=false

#:property TargetFramework=netstandard2.1
#:property LangVersion=latest
#:property ImplicitUsings=enable
#:property Nullable=enable

#:property PublishAot=false
#:property MSBuildWarningsAsMessages=$(MSBuildWarningsAsMessages);MSB3277

#:property RestoreAdditionalProjectSources=https://api.nuget.org/v3/index.json;https://nuget.bepinex.dev/v3/index.json;https://nuget.samboy.dev/v3/index.json

#:property Product=NoMapAirbases
#:property Version=1.0.1

#:package BepInEx.Analyzers@1.*
#:package BepInEx.Core@5.*
#:package BepInEx.PluginInfoProps@2.*
#:package HarmonyX@2.9.0
#:package UnityEngine.Modules@6000.3.28

using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NoMapAirbases;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
internal sealed class Plugin : BaseUnityPlugin
{
    private Harmony? _harmony;

    private void Awake()
    {
        try
        {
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

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class DynamicMap_Maximize
{
    private static readonly MethodInfo GetLocalAircraft = AccessTools.Method("GameManager:GetLocalAircraft");

    private static readonly MethodInfo ShowAirbases = AccessTools.Method("DynamicMap:ShowAirbases");

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method("DynamicMap:Maximize");
    }

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(object __instance)
    {
        if (!(bool)GetLocalAircraft.Invoke(null, [null]))
        {
            return;
        }

        ShowAirbases.Invoke(__instance, null);
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch]
internal static class MapToolTip_RefreshAirbase
{
    private static readonly string[] AirbaseRows = ["HPAD", "REV", "HGR-M", "HGR-H"];

    private static readonly string[] CarrierRows = ["SHP"];

    private static readonly MethodInfo RefreshAirbaseTooltip = AccessTools.Method("MapToolTip:RefreshAirbaseTooltip");

    private static readonly MethodInfo RefreshCarrierTooltip = AccessTools.Method("MapToolTip:RefreshCarrierTooltip");

    private static readonly FieldInfo ListToolTips = AccessTools.Field(AccessTools.TypeByName("MapToolTip"), "listToolTips");

    private static readonly MethodInfo IsLocalHQ = AccessTools.Method("GameManager:IsLocalHQ");

    private static readonly PropertyInfo CurrentHQ = AccessTools.Property(AccessTools.TypeByName("Airbase"), "CurrentHQ");

    private static readonly PropertyInfo Hangars = AccessTools.Property(AccessTools.TypeByName("Airbase"), "hangars");

    private static readonly PropertyInfo AirbaseDisabled = AccessTools.Property(AccessTools.TypeByName("Airbase"), "disabled");

    private static readonly PropertyInfo HangarDisabled = AccessTools.Property(AccessTools.TypeByName("Hangar"), "Disabled");

    private static readonly FieldInfo AttachedUnit = AccessTools.Field(AccessTools.TypeByName("Hangar"), "attachedUnit");

    private static readonly FieldInfo Definition = AccessTools.Field(AttachedUnit.FieldType, "definition");

    private static readonly FieldInfo Code = AccessTools.Field(Definition.FieldType, "code");

    private static readonly FieldInfo Value = AccessTools.Field(AccessTools.TypeByName("TooltipItem"), "value");

    private static readonly PropertyInfo Text = AccessTools.Property(Value.FieldType, "text");

    private static readonly MethodInfo SetColor = AccessTools.Method("TooltipItem:SetColor");

    private static readonly PropertyInfo ActiveTheme =
        AccessTools.Property(AccessTools.TypeByName("NuclearOption.UIStyleSystem.ThemeManager"), "Active");

    private static readonly PropertyInfo ColorTheme = AccessTools.Property(ActiveTheme.PropertyType, "ColorTheme");

    private static readonly PropertyInfo Warning = AccessTools.Property(ColorTheme.PropertyType, "Warning");

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        return [RefreshAirbaseTooltip, RefreshCarrierTooltip];
    }

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(object __instance, object airbase, MethodBase __originalMethod)
    {
        if (!(bool)IsLocalHQ.Invoke(null, [CurrentHQ.GetValue(airbase)]))
        {
            return;
        }

        var codes = __originalMethod == RefreshAirbaseTooltip ? AirbaseRows : CarrierRows;
        var total = new int[codes.Length];
        var working = new int[codes.Length];
        var airbaseDisabled = (bool)AirbaseDisabled.GetValue(airbase);

        foreach (var hangar in (IEnumerable)Hangars.GetValue(airbase))
        {
            var code = (string)Code.GetValue(Definition.GetValue(AttachedUnit.GetValue(hangar)));
            var row = Array.IndexOf(codes, code);
            if (row < 0)
            {
                continue;
            }

            total[row]++;
            if (!airbaseDisabled && !(bool)HangarDisabled.GetValue(hangar))
            {
                working[row]++;
            }
        }

        var items = (IList)ListToolTips.GetValue(__instance);
        for (var i = 0; i < codes.Length; i++)
        {
            var item = (Component)items[i];
            if (total[i] == 0)
            {
                item.gameObject.SetActive(false);
                continue;
            }

            item.gameObject.SetActive(true);
            Text.SetValue(Value.GetValue(item), $"{working[i]}/{total[i]}");
            SetColor.Invoke(item, [RowColor(working[i], total[i])]);
        }
    }

    private static Color RowColor(int working, int total)
    {
        if (working == total)
        {
            return Color.white;
        }

        if (working == 0)
        {
            return Color.grey;
        }

        return (Color)Warning.GetValue(ColorTheme.GetValue(ActiveTheme.GetValue(null)));
    }
}
