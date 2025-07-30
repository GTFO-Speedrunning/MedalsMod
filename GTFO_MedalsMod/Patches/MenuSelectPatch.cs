using CellMenu;
using GameData;
using HarmonyLib;
using MedalsMod.GameObj;
using MedalsMod.GameObj.Prefabs;
using UnityEngine;

namespace MedalsMod.Patches;

//ExpeditionInTierData data, string rundownKey, eRundownTier tierID, int expIndex, Color tierColor, Transform root
[HarmonyPatch(typeof(CM_ExpeditionIcon_New), nameof(CM_ExpeditionIcon_New.Setup),
    typeof(ExpeditionInTierData), typeof(string), typeof(eRundownTier), typeof(int), typeof(Color), typeof(Transform))]
internal static class CM_ExpeditionIcon_New__Setup__Patch
{
    public static void Postfix(CM_ExpeditionIcon_New __instance, ExpeditionInTierData data, int expIndex)
    {
        // CM_ExpeditionIcon_MenuBar(Clone)
        if (__instance.gameObject.name.Contains("_MenuBar"))
            return;
        
        PrefabManager.Instantiate<RundownScreenSingleExpeditionDisplay>((display) =>
        {
            var root = __instance.transform.FindChild("Root");
            
            display.transform.SetParent(root);
            display.transform.localRotation = Quaternion.identity;
            display.transform.localScale = Vector3.one * 0.75f;

            var offset = (__instance.m_statusText.text.Contains("<br>") || __instance.HostingFriendsCount > 0) ? -140f : -110f;
            
            display.transform.localPosition = new Vector3(-110f, offset, 0);

            var levelName = __instance.ShortName;
            
            display.UpdateMedal(levelName);
            MedalDisplays.RegisterLocalizationUpdateable(display);
        });
    }
}

[HarmonyPatch(typeof(CM_PageRundown_New), nameof(CM_PageRundown_New.RebuildFriendsInfo))]
internal class CM_PageRundown_New__RebuildFriendsInfo__Patch
{
    public static void Postfix(CM_PageRundown_New __instance)
    {
        if (__instance?.m_expIconsAll == null)
            return;
        
        foreach (var icon in __instance.m_expIconsAll)
        {
            if (icon == null)
                continue;
            CM_ExpeditionIcon_New__SetStatus__Patch.UpdateDisplay(icon);
        }
    }
}

[HarmonyPatch(typeof(CM_ExpeditionIcon_New), nameof(CM_ExpeditionIcon_New.SetStatus))]
internal class CM_ExpeditionIcon_New__SetStatus__Patch
{
    private static void Postfix(CM_ExpeditionIcon_New __instance)
    {
        UpdateDisplay(__instance);
    }

    internal static void UpdateDisplay(CM_ExpeditionIcon_New icon)
    {
        var display = icon.GetComponentInChildren<RundownScreenSingleExpeditionDisplay>();

        if (display == null)
            return;
        
        var offset = (icon.m_statusText.text.Contains("<br>") || icon.HostingFriendsCount > 0) ? -140f : -110f;
            
        display.transform.localPosition = new Vector3(-110f, offset, 0);
        
        var expeditionData = icon.DataBlock;
        var expIndex = icon.ExpIndex;
        var levelName = Utils.GetLevelName(expeditionData, expIndex);
            
        display.UpdateMedal(levelName);
    }
}
