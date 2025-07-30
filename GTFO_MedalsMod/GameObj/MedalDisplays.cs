using System.Collections.Generic;
using MedalsMod.Data;
using MedalsMod.GameObj.Prefabs;

namespace MedalsMod.GameObj;

internal static class MedalDisplays
{
    internal static StackedMedalDisplay PageLoadout;
    internal static StackedMedalDisplay ExpeditionWindow;
    internal static GenericButton ExpeditionWindowHintButton;
    internal static GenericButton ExpeditionPageLoadoutHintsButton;
    
    private static readonly HashSet<ILocalizationUpdateReceiver> _localizationReceivers = new();
    
    internal static void RegisterLocalizationUpdateable(ILocalizationUpdateReceiver receiver)
    {
        _localizationReceivers.Add(receiver);
    }
    
    internal static void OnLocalizationUpdate()
    {
        foreach (var receiver in _localizationReceivers)
        {
            if (receiver == null)
                continue;
            
            receiver.UpdateLocalization();
        }
    }

    public static void UpdateMedals(string levelName)
    {
        PageLoadout?.UpdateMedals(levelName);
        SetHintButtonText(ExpeditionPageLoadoutHintsButton, levelName);
    }

    public static void SetHintButtonText(GenericButton button, string levelName)
    {
        if (button == null)
            return;
        
        var hasHints = MedalsLocalization.HasHints(levelName);

        var key = hasHints ? MedalsLocalization.Constants.KEY_HINTS : MedalsLocalization.Constants.KEY_NO_HINTS;
                
        button.SetText($"{(hasHints ? string.Empty : "<#644>")}{MedalsLocalization.Get(key)}");
    }
}