using System;
using CellMenu;
using GameData;
using HarmonyLib;
using MedalsMod.Data;
using MedalsMod.GameObj;
using MedalsMod.GameObj.Prefabs;
using MedalsMod.UI;
using UnityEngine;

namespace MedalsMod.Patches;


[HarmonyPatch]
internal static class ExpeditionMenuPatch
{

    [HarmonyPatch(typeof(MainMenuGuiLayer), nameof(MainMenuGuiLayer.OnExpeditionUpdated), [
        typeof(pActiveExpedition),
        typeof(ExpeditionInTierData)
        ])]
    [HarmonyPostfix]
    public static void PostfixLobby(pActiveExpedition activeExpedition, ExpeditionInTierData expeditionInTierData)
    {
        var levelName = Utils.GetLevelName(expeditionInTierData, activeExpedition.expeditionIndex);

        MedalDisplays.UpdateMedals(levelName);
    }
}

[HarmonyPatch(typeof(GameDataInit), nameof(GameDataInit.Initialize))]
internal static class GameDataInit__Initialize__Patch
{
    public static void Postfix()
    {
        PrefabManager.Setup();
    }
}

[HarmonyPatch(typeof(CM_PageLoadout), nameof(CM_PageLoadout.Setup))]
internal static class CM_PageLoadout__Setup__Patch
{
    public static void Postfix(CM_PageLoadout __instance)
    {
        PrefabManager.Instantiate<StackedMedalDisplay>((medalDisplay) =>
        {
            medalDisplay.transform.SetParent(__instance.m_movingContentHolder);
            medalDisplay.transform.localPosition = new Vector3(1340f, 25f, 0f);
            medalDisplay.transform.localScale = Vector3.one * 0.8f;
            
            medalDisplay.SetPopupSpriteMode(false);
            
            MedalDisplays.PageLoadout = medalDisplay;
            MedalDisplays.RegisterLocalizationUpdateable(medalDisplay);
        });
        
        PrefabManager.Instantiate<GenericButton>((button) =>
        {
            button.transform.SetParent(__instance.m_movingContentHolder);
            button.transform.localPosition = new Vector3(1425f, -100f, 0f);
            button.transform.localScale = Vector3.one;
            
            button.SetPopupSpriteMode(false);
            button.OnButtonPressAction = PopupExtended.ShowHintsPopupCurrentLevelOrAllHintsList;
            
            MedalDisplays.ExpeditionPageLoadoutHintsButton = button;
            
            MedalDisplays.RegisterLocalizationUpdateable(new ActionLocalizationUpdate(() =>
            {
                MedalDisplays.SetHintButtonText(button, Utils.GetActiveLevelName());
            }));
            
            button.SetText(MedalsLocalization.Get(MedalsLocalization.Constants.KEY_HINTS));
        });
    }
}

[HarmonyPatch(typeof(CM_PageExpeditionSuccess), nameof(CM_PageExpeditionSuccess.Setup))]
internal static class CM_PageExpeditionSuccess__Setup__Patch
{
    internal static MedalEndScreenDisplay DefaultEndScreenDisplay;
    internal static MedalEndScreenDisplay LatestMedalEndScreen;
    public static void Postfix(CM_PageExpeditionSuccess __instance)
    {
        var endScreenDisplay = new MedalEndScreenDisplay();
        endScreenDisplay.Setup(__instance);

        LatestMedalEndScreen = endScreenDisplay;
        
        if (DefaultEndScreenDisplay != null)
            return;
        
        DefaultEndScreenDisplay = endScreenDisplay;
    }
}

[HarmonyPatch(typeof(CM_PageExpeditionSuccess), nameof(CM_PageExpeditionSuccess.OnEnable))]
internal static class CM_PageExpeditionSuccess__OnEnable__Patch
{
    private static void Postfix(CM_PageExpeditionSuccess __instance)
    {
        if (__instance.m_root == null)
        {
            // OnEnable gets called once on instantiation before Setup has run.
            return;
        }

        if (__instance.Pointer == MainMenuGuiLayer.Current.PageExpeditionSuccess.Pointer)
        {
            CM_PageExpeditionSuccess__Setup__Patch.DefaultEndScreenDisplay.BlinkIn();
            return;
        }
        
        CM_PageExpeditionSuccess__Setup__Patch.LatestMedalEndScreen.BlinkIn();
    }
}

