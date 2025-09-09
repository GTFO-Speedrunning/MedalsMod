using GTFO.API.JSON;
using System;
using System.Collections.Generic;
using System.IO;

namespace MedalsMod.Data;

internal enum Medal
{
    None,
    Bronze,
    Silver,
    Gold,
    Champion,
}

internal static class MedalColors
{
    public static string GetMedalColor(Medal medal)
    {
        return medal switch
        {
            Medal.Bronze => "#cd7f32",
            Medal.Silver => "#c0c0c0",
            Medal.Gold => "#ffd700",
            Medal.Champion => "#FF2EFF",
            _ => "#ffffff"
        };
    }
}

internal static class MedalNames
{
    public static string Localize(this Medal medal)
    {
        return medal switch
        {
            Medal.Bronze => MedalsLocalization.Get("Bronze"),
            Medal.Silver => MedalsLocalization.Get("Silver"),
            Medal.Gold => MedalsLocalization.Get("Gold"),
            Medal.Champion => MedalsLocalization.Get("Champion"),
            _ => MedalsLocalization.Get("NoMedal"),
        };
    }
}

internal class MedalTimes
{
    public readonly Time bronzeTime;
    public readonly Time silverTime;
    public readonly Time goldTime;
    public readonly Time championTime;

    /// <summary>
    /// Construct the medal times from a string that looks like this:
    /// "2:35 5:10 10:20 20:0"
    /// First medal is champion and so on...
    /// </summary>
    /// <param name="data"></param>
    internal MedalTimes(string data)
    {
        var parts = data.Split(' ');

        var times = new Time[4];

        for (var i = 0; i < parts.Length; i++) {
            try {
                times[i] = ParseTime(parts[i]);
            }
            catch
            {
                times[i] = null;
            }
        }

        championTime = times[0];
        goldTime = times[1];
        silverTime = times[2];
        bronzeTime = times[3];
    }

    public Medal GetMedal(Time time)
    {
        if (time == null)
            return Medal.None;
        
        if (championTime?.IsBeatenBy(time) ?? false)
            return Medal.Champion;
        if (goldTime?.IsBeatenBy(time) ?? false)
            return Medal.Gold;
        if (silverTime?.IsBeatenBy(time) ?? false)
            return Medal.Silver;
        if (bronzeTime?.IsBeatenBy(time) ?? false)
            return Medal.Bronze;

        return Medal.None;
    }

    private static Time ParseTime(string timeStr)
    {
        var tokens = timeStr.Split(':');

        if (tokens.Length != 2)
            throw new FormatException($"Invalid time format: {timeStr}");

        if (!ulong.TryParse(tokens[0], out var minutes) || !ulong.TryParse(tokens[1], out var seconds))
            throw new FormatException($"Invalid numbers in time: {timeStr}");

        return new Time(minutes, seconds);
    }

    public Time GetTime(Medal medal)
    {
        return medal switch
        {
            Medal.Bronze => bronzeTime,
            Medal.Silver => silverTime,
            Medal.Gold => goldTime,
            Medal.Champion => championTime,
            _ => Time.Zero,
        };
    }
}

internal static class MedalRegistry
{

    internal static readonly Dictionary<string, MedalTimes> AllMedals = MedalDataLoader.LoadMedalTimesFromJson();
}

internal static class MedalDataLoader
{
    internal const string KEY_ZERO = "_ZERO";

    private static string _medalTimesFilePath;
    private static string MedalTimesFilePath
    {
        get
        {
            if (_medalTimesFilePath != null)
                return _medalTimesFilePath;

            if (Plugin.IsMTFOLoaded)
            {
                _medalTimesFilePath = Path.Combine(
                    BepInEx.Paths.ConfigPath,
                    "MedalsMod",
                    "MedalTargetTimes.json"
                );

                Directory.CreateDirectory(Path.GetDirectoryName(_medalTimesFilePath)!);
                
                if (!File.Exists(_medalTimesFilePath))
                {
                    var template = new Dictionary<string, string>
                    {
                        ["LevelName"] = "3:00 5:00 7:00 10:00"
                    };
                    File.WriteAllText(_medalTimesFilePath, JsonSerializer.Serialize(template));
                }

                return _medalTimesFilePath;
            }
            
            _medalTimesFilePath = Path.Combine(
                Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!,
                "Resources/",
                "Medals.json"
            );
            
            return _medalTimesFilePath;
        }
    }
    
    internal static Dictionary<string, MedalTimes> LoadMedalTimesFromJson()
    {
        var result = new Dictionary<string, MedalTimes>();

        var filePath = MedalTimesFilePath;

        if (!File.Exists(filePath))
        {
            Plugin.L.LogWarning($"Medal times JSON file not found: {filePath}");
            return result;
        }

        try
        {
            var json = File.ReadAllText(filePath);
            var rawDict = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            foreach (var kv in rawDict)
            {
                try
                {
                    result[kv.Key] = new MedalTimes(kv.Value);
                }
                catch (Exception e)
                {
                    Plugin.L.LogError($"Invalid MedalTimes value for '{kv.Key}': {e.Message}");
                }
            }
        }
        catch (Exception e)
        {
            Plugin.L.LogError($"Failed to load or parse medals.json: {e.Message}");
        }

        result[KEY_ZERO] = new MedalTimes("0:0 0:0 0:0 0:0");
        
        return result;
    }
}