using HarmonyLib;
using Localization;

namespace MedalsMod.Patches;

[HarmonyPatch(typeof(GameDataTextLocalizationService), nameof(GameDataTextLocalizationService.SetCurrentLanguage))]
internal class GameDataTextLocalizationService__SetCurrentLanguage__Patch
{
    private static void Postfix(Language language)
    {
        Plugin.OnLocalizationUpdate(language);
    }
}