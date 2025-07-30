using MedalsMod.Data;

namespace MedalsMod.GameObj.Prefabs;

internal sealed class RundownScreenSingleExpeditionDisplay : SingleMedalTimeDisplay, ILocalizationUpdateReceiver
{
    public void UpdateMedal(string levelName)
    {
        SavedMedals.TryGetHighestMedal(levelName, out var pbMedal);

        if (!SavedMedals.TryGetBestTime(levelName, out var pbTime))
        {
            gameObject.SetActive(false);
            return;
        }
        
        gameObject.SetActive(true);
        
        SetPopupSpriteMode(false);
        
        SetTimeText($"{pbTime}");
        SetMedalIcon(pbMedal);
        UpdateLocalization();
    }

    public void UpdateLocalization()
    {
        SetMedalText(MedalsLocalization.Get(MedalsLocalization.Constants.KEY_PB));
    }
}