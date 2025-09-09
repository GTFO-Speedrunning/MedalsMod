using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Localization;
using MedalsMod;
using MedalsMod.Data;
using MedalsMod.GameObj;
using MedalsMod.UI;

[assembly: AssemblyVersion(Plugin.VERSION)]
[assembly: AssemblyFileVersion(Plugin.VERSION)]
[assembly: AssemblyInformationalVersion(Plugin.VERSION)]

namespace MedalsMod;

[BepInPlugin(GUID, MOD_NAME, VERSION)]
[BepInDependency("dev.gtfomodding.gtfo-api")]
[BepInDependency(MTFO_GUID, BepInDependency.DependencyFlags.SoftDependency)]
internal sealed class Plugin : BasePlugin
{
    private const string MTFO_GUID = "com.dak.MTFO";
    private const string ARCHIVE_GUID = "dev.AuriRex.gtfo.TheArchive";
    private const string CCONSOLE_GUID = "CConsole";
    public const string GUID = "dev.GTFOSpeedrunning.MedalsMod";
    public const string MOD_NAME = ManifestInfo.TSName;
    public const string VERSION = ManifestInfo.TSVersion;

    internal static ManualLogSource L;

    private static readonly Harmony _harmony = new(GUID);

    internal static bool IsMTFOLoaded => BepInEx.Unity.IL2CPP.IL2CPPChainloader.Instance.Plugins.Any(kvp => kvp.Key == MTFO_GUID);
    internal static bool IsArchiveLoaded => BepInEx.Unity.IL2CPP.IL2CPPChainloader.Instance.Plugins.Any(kvp => kvp.Key == ARCHIVE_GUID);
    internal static bool IsCConsoleLoaded => BepInEx.Unity.IL2CPP.IL2CPPChainloader.Instance.Plugins.Any(kvp => kvp.Key == CCONSOLE_GUID);

    internal new static Config Config { get; private set; } = new();
    
    public override void Load()
    {
        L = Log;

        _harmony.PatchAll(Assembly.GetExecutingAssembly());

        if (IsMTFOLoaded)
        {
            LoadModdedConfig();
        }
        
        MedalsLocalization.Load();
        SavedMedals.Load();
        MedalImages.Load();
        
        L.LogInfo("MedalsMod loaded!");
    }

    private static void LoadModdedConfig()
    {
        try
        {
            var path = Path.Combine(
                Paths.ConfigPath,
                "MedalsMod/",
                "Config.json"
            );

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            if (!File.Exists(path))
            {
                File.WriteAllText(path, JsonSerializer.Serialize(new Config()));
                return;
            }

            Config = JsonSerializer.Deserialize<Config>(File.ReadAllText(path)!);
        }
        catch (Exception ex)
        {
            L.LogError($"Failed to load config: {ex}");
        }
    }

    public static void OnLocalizationUpdate(Language language)
    {
        MedalsLocalization.SetLanguage(language);
        
        MedalDisplays.OnLocalizationUpdate();
        
        HintsListUI.RefreshMenu();
    }

    [Conditional("DEBUG")]
    public static void LogDebug(string s)
    {
        L.LogDebug(s);
    }
}