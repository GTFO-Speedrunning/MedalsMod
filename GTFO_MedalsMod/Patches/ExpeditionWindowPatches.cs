using CellMenu;
using GameData;
using HarmonyLib;
using MedalsMod.Data;
using MedalsMod.GameObj;
using MedalsMod.GameObj.Prefabs;
using MedalsMod.UI;
using UnityEngine;

namespace MedalsMod.Patches;

[HarmonyPatch(typeof(CM_ExpeditionWindow), nameof(CM_ExpeditionWindow.Setup))]
internal static class CM_ExpeditionWindow__Setup__Patch
{
    public static void Postfix(CM_ExpeditionWindow __instance)
    {
        PrefabManager.Instantiate<StackedMedalDisplay>((display) =>
        {
            display.transform.SetParent(__instance.transform);
            display.transform.localPosition = new Vector3(-320f, -270f, 0f);
            display.transform.localScale = Vector3.one;

            display.SetPopupSpriteMode(true);
            
            MedalDisplays.ExpeditionWindow = display;
            MedalDisplays.RegisterLocalizationUpdateable(display);
        });
        
        PrefabManager.Instantiate<GenericButton>((button) =>
        {
            button.transform.SetParent(__instance.transform);
            button.transform.localPosition = new Vector3(-200f, -400f, 0f);
            button.transform.localScale = Vector3.one;
            
            button.SetPopupSpriteMode(true);
            button.OnButtonPressAction = () =>
            {
                __instance.SetVisible(false);
                
                var levelName = Utils.GetLevelName(__instance.m_data, __instance.m_expIndex);

                if (MedalsLocalization.HasHints(levelName))
                {
                    PopupExtended.ShowHintsPopup(levelName);
                    return;
                }
                
                HintsListUI.Instance.Show(levelName);
            };

            MedalDisplays.ExpeditionWindowHintButton = button;
            MedalDisplays.RegisterLocalizationUpdateable(new ActionLocalizationUpdate(() =>
            {
                var levelName = Utils.GetLevelName(__instance.m_data, __instance.m_expIndex);
                MedalDisplays.SetHintButtonText(button, levelName);
            }));
            
            button.SetText(MedalsLocalization.Get(MedalsLocalization.Constants.KEY_HINTS));
        });
    }
}

[HarmonyPatch(typeof(CM_ExpeditionWindow), nameof(CM_ExpeditionWindow.SetExpeditionInfo))]
internal static class CM_ExpeditionWindow__SetExpeditionInfo__Patch
{
    public static void Postfix(ExpeditionInTierData data, int expIndex)
    {
        var levelName = Utils.GetLevelName(data, expIndex);
        MedalDisplays.ExpeditionWindow?.UpdateMedals(levelName);
        MedalDisplays.SetHintButtonText(MedalDisplays.ExpeditionWindowHintButton, levelName);
    }
}
