using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MedalsMod.UI;

namespace MedalsMod.Data;

/// <summary>
/// This is a class that can store the medals that 
/// were obtained by the player
/// </summary>
internal static class SavedMedals
{
    private static Dictionary<string, Time> medalsObtained = new();

    private const string SAVED_MEDALS_FILE_NAME = "medals.json";
    
    private static string _savePath;
    private static string SavePath
    {
        get
        {
            if (_savePath != null)
                return _savePath;

            if (Plugin.IsMTFOLoaded)
            {
                _savePath = Path.Combine(
                    BepInEx.Paths.BepInExRootPath,
                    "LocalProgression",
                    "MedalsMod",
                    SAVED_MEDALS_FILE_NAME
                );
                
                return _savePath;
            }
            
            _savePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "GTFOMedalsMod",
                SAVED_MEDALS_FILE_NAME
            );
            
            return _savePath;
        }
    }

    /// <summary>
    /// Add a single run to the stored runs. Automatically saves the best time
    /// </summary>
    /// <param name="newTime"> time in which the level was completed </param>
    public static void AddRun(TimedSession newTime)
    {
        if (!newTime.IsValid)
        {
            Plugin.LogDebug("Run is invalid; not saving.");
            return;
        }
        
        var level = newTime.LevelName;
        
        if (!medalsObtained.TryGetValue(level, out var lastBestTime))
        {
            medalsObtained.Add(level, newTime);
            HintsListUI.RefreshMenu();
            return;
        }
        
        if (newTime < lastBestTime)
        {
            medalsObtained[level] = newTime;
            HintsListUI.RefreshMenu();
        }
    }

    
    /// <summary>
    /// Get the players Personal-Best Medal on a given level.
    /// </summary>
    /// <param name="level"> Level for which to get the players highest Medal. </param>
    /// <param name="highestMedal"> PB-Medal or <see cref="Medal"/>.<see cref="Medal.None"/> if no medal is obtained on this level. </param>
    /// <returns> <i>true</i> if player has a Medal on this <paramref name="level"/> </returns>
    public static bool TryGetHighestMedal(string level, out Medal highestMedal)
    {
        highestMedal = Medal.None;
        
        if (!medalsObtained.TryGetValue(level, out var bestTime))
        {
            return false;
        }

        if (!MedalRegistry.AllMedals.TryGetValue(level, out var times))
        {
            return false;
        }
        
        highestMedal = times?.GetMedal(bestTime) ?? Medal.None;
        
        return highestMedal != Medal.None;
    }
    
    /// <inheritdoc cref="TryGetHighestMedal(string, out Medal)"/>
    /// <param name="bestTime"> Personal best time </param>
    public static bool TryGetHighestMedal(string level, out Medal highestMedal, out Time bestTime)
    {
        highestMedal = Medal.None;
        
        if (!medalsObtained.TryGetValue(level, out bestTime))
        {
            return false;
        }

        if (!MedalRegistry.AllMedals.TryGetValue(level, out var times))
        {
            return false;
        }
        
        highestMedal = times?.GetMedal(bestTime) ?? Medal.None;
        
        return highestMedal != Medal.None;
    }

    /// <summary>
    /// Get the players Personal-Best time in a given level.
    /// </summary>
    /// <param name="level"> Level for which to get the players best time. </param>
    /// <param name="bestTime"> Personal best time or <c>null</c> if none exists. </param>
    /// <returns> <i>true</i> if player has a time set on this <paramref name="level"/> </returns>
    public static bool TryGetBestTime(string level, out Time bestTime)
    {
        return medalsObtained.TryGetValue(level, out bestTime);
    }

    public static void Load()
    {
        if (!File.Exists(SavePath))
        {
            medalsObtained = new();
            return;
        }

        try
        {
            var json = File.ReadAllText(SavePath);
            medalsObtained = JsonSerializer.Deserialize<Dictionary<string, Time>>(json) ?? new();
        }
        catch (Exception e)
        {
            Plugin.L.LogError(e);
            medalsObtained = new();
        }
    }

    public static void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
            var json = JsonSerializer.Serialize(medalsObtained);
            File.WriteAllText(SavePath, json);
        }
        catch (Exception ex)
        {
            Plugin.L.LogError($"Failed to save medals to {SavePath} ({ex.GetType().FullName}: {ex.Message})");
        }
    }
}
