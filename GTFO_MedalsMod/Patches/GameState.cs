#nullable enable

using GameEvent;
using HarmonyLib;
using MedalsMod.Data;
using MedalsMod.GameObj;
using Player;
using SNetwork;
using UnityEngine;
using Time = MedalsMod.Data.Time;

namespace MedalsMod.Patches;

#if DEBUG
[HarmonyPatch(typeof(GS_InLevel), nameof(GS_InLevel.Update))]
internal static class GS_InLevel__Update__Patch
{
    public static void Postfix()
    {
        var focusState = FocusStateManager.CurrentState;
        var guiLayer = MainMenuGuiLayer.Current;

        if (guiLayer.m_pages[(int) eCM_MenuPage.CMP_EXPEDITION_SUCCESS].m_isActive && focusState == eFocusState.FPS)
        {
            // In case we press ESC instead of the combo :p
            guiLayer.HidePage(eCM_MenuPage.CMP_EXPEDITION_SUCCESS);
            guiLayer.ShowPage(guiLayer.m_currentPageEnum);
        }

        if (!Input.GetKey(KeyCode.LeftShift) || !Input.GetKey(KeyCode.RightShift))
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            MainMenuGuiLayer.Current.AddPage(eCM_MenuPage.CMP_EXPEDITION_SUCCESS,
                MedalEndScreenDisplay.R8E1_CUSTOM_END_SCREEN);
            
            Plugin.L.LogDebug($"Instantiated R8E1 custom end screen. Warning, this overwrites the original end screen - testing only!");
            return;
        }
        

        if (!Input.GetKeyDown(KeyCode.I))
            return;
        
        switch (focusState)
        {
            case eFocusState.FPS:
                GameStatePatch.OnRunFinish(debugForceSetTime: true);
                FocusStateManager.ToggleMenu();
                guiLayer.HidePage(guiLayer.m_currentPageEnum);
                guiLayer.ShowPage(eCM_MenuPage.CMP_EXPEDITION_SUCCESS);
                break;
            case eFocusState.MainMenu:
                FocusStateManager.ToggleMenu();
                guiLayer.HidePage(eCM_MenuPage.CMP_EXPEDITION_SUCCESS);
                guiLayer.ShowPage(guiLayer.m_currentPageEnum);
                break;
        }
    }
}
#endif

[HarmonyPatch]
internal class GameStatePatch
{
    [HarmonyPatch(typeof(GameEventManager), nameof(GameEventManager.PostEvent),
        [
            typeof(eGameEvent),
            typeof(PlayerAgent),
            typeof(float),
            typeof(string),
            typeof(Il2CppSystem.Collections.Generic.Dictionary<string, string>)
        ])]
    [HarmonyPrefix]
    public static void Patch_PostEvent_Overload2(
        eGameEvent e,
        PlayerAgent player,
        float floatVal,
        string stringVal,
        Il2CppSystem.Collections.Generic.Dictionary<string, string> customAnalyticsPayload)
    {

        switch (e)
        {
            case eGameEvent.gs_Generating:
                var levelName = GetLevelName();
                TimeCollector.Drop(levelName, RundownManager.GetActiveExpeditionData().sessionSeed);
                break;
            case eGameEvent.gs_InLevel:
                OnRunStart();
                break;
            case eGameEvent.gs_ExpeditionFail:
            case eGameEvent.gs_ExpeditionAbort:
            case eGameEvent.game_quit:
                TimeCollector.SetInvalid();
                break;
            // case eGameEvent.player_chat_message_sent:
            case eGameEvent.gs_ExpeditionSuccess:
                OnRunFinish();
                break;
            case eGameEvent.checkpoint_reload:
                TimeCollector.OnCheckpointReloaded();
                TimeCollector.SetInvalid();
                break;
            default:
                break;
        }
    }

    private static void OnRunStart()
    {
        var levelName = GetLevelName();

        TimeCollector.Start(levelName);

        Plugin.L.LogInfo("Started level: " + levelName);
    }

    internal static void OnRunFinish(bool debugForceSetTime = false)
    {
        var exp = GetLevelName();
        var run = TimeCollector.FinishRun(exp, debugForceSetTime);

        if (!SNet.IsMaster)
            return;
        
        if (!run.IsValid)
            return;

        Plugin.L.LogMessage($"We are host, saving run. ({run.FinalTime})");
        SavedMedals.AddRun(run);
        SavedMedals.Save();
        
        Network.SendMatchEndData(run);
    }

    private static string GetLevelName()
    {
        return Utils.GetLevelName(RundownManager.ActiveExpedition,
            RundownManager.GetActiveExpeditionData().expeditionIndex);
    }

}
