using MedalsMod.Data;

namespace MedalsMod.UI;

internal static class PopupExtended
{
    public static void ShowHintsPopupCurrentLevel()
    {
        var level = Utils.GetLevelName(RundownManager.Current?.m_actExp);
        
        Plugin.LogDebug($"Hints popup for: {level}");
        ShowHintsPopup(level);
    }
    
    public static void ShowHintsPopupCurrentLevelOrAllHintsList()
    {
        var level = Utils.GetLevelName(RundownManager.Current?.m_actExp);

        if (MedalsLocalization.HasHints(level))
        {
            Plugin.LogDebug($"Hints popup for: {level}");
            ShowHintsPopup(level);
        }
        
        HintsListUI.Instance.Show(level);
    }
    
    public static void ShowHintsPopup(string level)
    {
        if (string.IsNullOrWhiteSpace(level))
            return;
        
        GlobalPopupMessageManager.ShowPopup(new PopupMessage()
        {
            Header = $"{MedalsLocalization.Get(MedalsLocalization.Constants.KEY_HINTS)} - {level}",
            BlinkInContent = true,
            BlinkTimeInterval = 0.6f,
            PopupType = (PopupType)PopupTypeEx.Hints,
            UpperText = level,
            LowerText = "",
            OnCloseCallback = null,
        });
    }
}