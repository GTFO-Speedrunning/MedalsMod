using HarmonyLib;
using MedalsMod.GameObj;
using MedalsMod.GameObj.Prefabs;
using MedalsMod.UI;

namespace MedalsMod.Patches;

[HarmonyPatch(typeof(GlobalPopupMessageManager), nameof(GlobalPopupMessageManager.Setup))]
internal static class PopupManagerPatch
{
    public static void Postfix()
    {
        PrefabManager.Instantiate<HintPopupPrefab>(popupPrefab =>
        {
            Plugin.L.LogDebug("PopupPrefab Created!!");
            popupPrefab.gameObject.SetActive(false);
            GlobalPopupMessageManager.m_popupTypeToPrefabMap[(PopupType)PopupTypeEx.Hints] = popupPrefab.GetComponent<CM_GlobalPopup>();
        });
    }
}