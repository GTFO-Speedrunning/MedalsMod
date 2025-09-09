using Localization;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MedalsMod.Data;

internal static partial class MedalsLocalization
{
    private static Language _currentLanguage = Language.English;

    private static Dictionary<Language, LocalizationData> _languages { get; set; } = new();

    public static string Get(string localizationKey)
    {
        if (_languages.TryGetValue(_currentLanguage, out var localization))
        {
            var text = localization.GetText(localizationKey);
            if (!string.IsNullOrWhiteSpace(text))
                return text;
        }

        // english fallback
        if (_languages.TryGetValue(Language.English, out var englishLocalization)) 
        {
            var text = englishLocalization.GetText(localizationKey);
            if (!string.IsNullOrWhiteSpace(text))
                return text;
        }

        return $"LOCALIZATION KEY NOT FOUND: {localizationKey}";
    }

    public static bool HasHints(string levelName)
    {
        if (_languages.TryGetValue(_currentLanguage, out var localization))
        {
            if (localization.HasHints(levelName))
                return true;
        }

        // english fallback
        if (_languages.TryGetValue(Language.English, out var englishLocalization))
        {
            if (englishLocalization.HasHints(levelName))
                return true;
        }

        return false;
    }
    
    public static string GetHint(string levelName, Medal medal)
    {
        if (_languages.TryGetValue(_currentLanguage, out var localization))
        {
            var text = localization.GetHint(levelName, medal);
            if (!string.IsNullOrWhiteSpace(text))
                return text;
        }

        // english fallback
        if (_languages.TryGetValue(Language.English, out var englishLocalization))
        {
            var text = englishLocalization.GetHint(levelName, medal);
            if (!string.IsNullOrWhiteSpace(text))
                return text;
        }

        return $"LOCALIZATION HINT NOT FOUND: {levelName}, {medal}";
    }

    public static void Load()
    {
        var baseFilePath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "/Resources/Localization/";
        
        foreach (var language in Enum.GetValues<Language>())
        {
            var filePath = Path.Combine(baseFilePath, $"{language}.json");

            try
            {
                var json = File.ReadAllText(filePath);
                _languages.Add(language, JsonSerializer.Deserialize<LocalizationData>(json));
            }
            catch (Exception)
            {
                Plugin.L.LogError($"Language localization for MedalsMod not found: {language}");
            }
        }

        if (!Plugin.IsMTFOLoaded)
            return;

        var hintOverrideBasePath = Path.Combine(
            BepInEx.Paths.ConfigPath,
            "MedalsMod/",
            "Hints/"
        );
        
        Directory.CreateDirectory(hintOverrideBasePath);
        
        foreach (var language in Enum.GetValues<Language>())
        {
            var filePath = Path.Combine(hintOverrideBasePath, $"{language}.json");

            try
            {
                var json = File.ReadAllText(filePath);
                var hintsData = JsonSerializer.Deserialize<Dictionary<string, HintLocalizationData>>(json);
                _languages[language]._hintTranslation = hintsData;
            }
            catch (Exception)
            {
                Plugin.L.LogWarning($"Override hint localization for (Modded) MedalsMod not found: {language}");
                _languages[language]._hintTranslation = new();
            }
        }
    }
    
    public static void SetLanguage(Language language)
    {
        _currentLanguage = language;
    }
}

[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
internal class LocalizationData
{
    // text id -> translation
    [JsonPropertyName("generic")]
    public Dictionary<string, string> _genericTranslations { get; set; } = new();

    // level name string -> Hint
    [JsonPropertyName("hints")]
    public Dictionary<string, HintLocalizationData> _hintTranslation { get; set; } = new();

    public string GetText(string key)
    {
        return _genericTranslations.GetValueOrDefault(key);
    }

    public bool HasHints(string levelName) =>  !string.IsNullOrWhiteSpace(levelName) && _hintTranslation.TryGetValue(levelName, out var hints) && (hints?.HasAnyHints ?? false);
    
    public string GetHint(string levelName, Medal medal)
    {
        if (string.IsNullOrWhiteSpace(levelName))
            return null;
        
        if (!_hintTranslation.TryGetValue(levelName, out var hint))
        {
            return null;
        }

        return medal switch
        {
            Medal.None => null,
            Medal.Bronze => hint.Bronze,
            Medal.Silver => hint.Silver,
            Medal.Gold => hint.Gold,
            Medal.Champion => hint.Champion,
            _ => null
        };
    }
}

[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
internal class HintLocalizationData
{
    [JsonPropertyName("Bronze")]
    public string Bronze { get; set; }
    
    [JsonPropertyName("Silver")]
    public string Silver { get; set; }
    
    [JsonPropertyName("Gold")]
    public string Gold { get; set; }
    
    [JsonPropertyName("Champion")]
    public string Champion { get; set; }
    
    [JsonIgnore]
    public bool HasAnyHints => !string.IsNullOrWhiteSpace(Bronze)
                               || !string.IsNullOrWhiteSpace(Silver)
                               || !string.IsNullOrWhiteSpace(Gold)
                               || !string.IsNullOrWhiteSpace(Champion);
}
