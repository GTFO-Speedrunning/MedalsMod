using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using GameData;
using UnityEngine;

namespace MedalsMod;

internal static class Utils
{
    private static ExpeditionInTierDataWrapped[] _allExpeditions;
    public static ExpeditionInTierDataWrapped[] AllExpeditions => _allExpeditions ??= GetAllLevels();
    
    public static string GetLevelName(ExpeditionInTierData expeditionInTierData, int expeditionIndex)
    {
        if (expeditionInTierData == null)
            return null;
        
        expeditionIndex += 1;
        var descriptive = expeditionInTierData.Descriptive;
        return $"{descriptive.Prefix}{(descriptive.SkipExpNumberInName ? string.Empty : expeditionIndex)}";
    }

    public static string GetActiveLevelName()
    {
        return GetLevelName(RundownManager.ActiveExpedition);
    }
    
    public static string GetLevelName(ExpeditionInTierData expeditionInTierData)
    {
        if (expeditionInTierData == null)
            return null;
        
        var exp = AllExpeditions.FirstOrDefault(level => level.ExpeditionInTier.Pointer == expeditionInTierData.Pointer);
        return exp?.GetName();
    }
    
    public static eRundownTier GetTier(string levelName)
    {
        if (string.IsNullOrWhiteSpace(levelName))
            return 0;
        return AllExpeditions.FirstOrDefault(exp => exp.GetName() == levelName)?.Tier ?? 0;
    }

    private static ExpeditionInTierDataWrapped[] GetAllLevels()
    {
        var setupBlock = GameSetupDataBlock.GetBlock(1);

        var levelList = new List<ExpeditionInTierDataWrapped>();

        var tutorialRundown = RundownDataBlock.GetBlock(39); // Tutorial_Holder Rundown
        var tutorialEIT = tutorialRundown.TierA.ToArray().FirstOrDefault(exp => exp?.Descriptive?.Prefix == "T");
        levelList.Add(new ExpeditionInTierDataWrapped(tutorialRundown, eRundownTier.TierA, tutorialEIT, 1, 1));
        
        foreach (var rundownPID in setupBlock.RundownIdsToLoad)
        {
            var rundownBlock = RundownDataBlock.GetBlock(rundownPID);

            levelList.AddRange(IterateTiers(rundownBlock, eRundownTier.TierA, rundownBlock.TierA.ToArray()));
            levelList.AddRange(IterateTiers(rundownBlock, eRundownTier.TierB, rundownBlock.TierB.ToArray()));
            levelList.AddRange(IterateTiers(rundownBlock, eRundownTier.TierC, rundownBlock.TierC.ToArray()));
            levelList.AddRange(IterateTiers(rundownBlock, eRundownTier.TierD, rundownBlock.TierD.ToArray()));
            levelList.AddRange(IterateTiers(rundownBlock, eRundownTier.TierE, rundownBlock.TierE.ToArray()));
        }
        
        return levelList.ToArray();
    }

    private static IEnumerable<ExpeditionInTierDataWrapped> IterateTiers(RundownDataBlock rundownBlock,
        eRundownTier tier,
        ExpeditionInTierData[] expeditionInTiers)
    {
        var storyNumber = 0u;
        var index = 0u;
        foreach (var expData in expeditionInTiers)
        {
            try
            {
                if (!expData.Enabled)
                    continue;

                if (expData.Accessibility == eExpeditionAccessibility.AlwayBlock)
                    continue;

                storyNumber++;
                yield return new ExpeditionInTierDataWrapped(rundownBlock, tier, expData, index, storyNumber);
            }
            finally
            {
                index++;
            }
        }
    }
    
    internal static class SortingLayers
    {
        public const string POPUP_SPRITE = "MenuPopupSprite";
        public const string MENU_SPRITE = "MenuSprite";
        public const string GLOBAL_POPUP_TEXT = "GlobalPopupText";
    }

    internal class ExpeditionInTierDataWrapped
    {
        public ExpeditionInTierDataWrapped(RundownDataBlock rundownBlock, eRundownTier tier,
            ExpeditionInTierData expData, uint index, uint storyNumber)
        {
            RundownBlock = rundownBlock;
            Tier = tier;
            ExpeditionIndex = index;
            ExpeditionStoryNumber = storyNumber;
            ExpeditionInTier = expData;
        }

        public uint ExpeditionStoryNumber { get; set; }

        public uint ExpeditionIndex { get; set; }
        public ExpeditionInTierData ExpeditionInTier { get; set; }
        public RundownDataBlock RundownBlock { get; set; }
        public eRundownTier Tier { get; set; }

        public string GetName()
        {
            return $"{ExpeditionInTier.Descriptive?.Prefix}{(ExpeditionInTier.Descriptive?.SkipExpNumberInName ?? false ? string.Empty : ExpeditionStoryNumber)}";
        }

        public override string ToString()
        {
            return $"Rundown_{RundownBlock.persistentID}__{Tier}__Index_{ExpeditionIndex}";
        }

        public bool Is(ExpeditionInTierData expedition)
        {
            if (expedition == null)
                return false;
            return ExpeditionInTier.Pointer == expedition.Pointer;
        }
    }
    
    #if DEBUG
    public const string LOREM_IPSUM =
        @"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Duis aliquam lectus id lorem lacinia ultrices. Curabitur et viverra justo. Duis id ligula euismod, viverra ante at, faucibus tortor. Interdum et malesuada fames ac ante ipsum primis in faucibus. Quisque risus nulla, dapibus at nisl vitae, pulvinar tristique orci. Ut augue lacus, placerat nec sapien eget, lobortis luctus dui. Nulla sed ligula risus. Fusce sem sapien, pretium sit amet vulputate sit amet, accumsan quis lorem.\nSed id neque convallis, vulputate felis a, dignissim ex. Phasellus tincidunt tincidunt neque, sit amet sollicitudin est tristique in. Pellentesque tempor mauris a congue iaculis. Fusce lobortis libero vel varius posuere. Vivamus ac mollis eros. Donec eget euismod mi. In elementum diam rutrum felis bibendum, pellentesque vestibulum neque semper.\nSed vitae nibh tincidunt, venenatis elit et, feugiat felis. Phasellus laoreet, justo ut pharetra accumsan, orci mauris rhoncus purus, vitae consectetur felis erat sed mauris. Quisque ullamcorper, orci sit amet convallis convallis, nisl sapien vulputate enim, nec mattis lorem mauris non felis. Phasellus aliquam enim sed dapibus placerat. Sed odio augue, lacinia non bibendum sit amet, porttitor vitae magna. Pellentesque lacus dui, tempor ut luctus eget, aliquam eu nisi. Morbi non vehicula ipsum. Cras feugiat dignissim diam, vitae faucibus tortor pellentesque finibus. Nullam vitae lacus ac lectus dapibus suscipit. Suspendisse lacinia metus enim, non aliquet libero sodales eget. Nullam egestas erat a volutpat mattis. Etiam sit amet rutrum augue.\nPellentesque nisi ligula, elementum hendrerit odio in, auctor luctus tellus. Suspendisse hendrerit iaculis diam id ornare. Nullam aliquet lorem ut mi volutpat, ut posuere tellus sollicitudin. Duis pulvinar lorem id convallis aliquam. Suspendisse auctor quam ipsum, id molestie risus pharetra at. Pellentesque mi tortor, consequat eget rhoncus ac, vestibulum ut nunc. Etiam eleifend vestibulum pellentesque. Suspendisse nec odio eget eros vehicula vulputate. Cras eleifend, metus sit amet rutrum maximus, dolor eros sodales orci, sed auctor mauris tellus in augue. Phasellus viverra, metus quis tincidunt imperdiet, est nulla vulputate augue, vitae feugiat ligula diam sit amet quam. Sed venenatis ipsum id elit elementum, ac vestibulum est facilisis. Donec dapibus nisi dui, non aliquam massa finibus a. Curabitur gravida lectus non lorem tristique, eget sagittis quam interdum. Mauris et lorem augue. Etiam tincidunt nibh nisl, non tincidunt lectus auctor quis. Integer posuere, nunc sed fringilla venenatis, metus risus sollicitudin turpis, in porttitor massa mi faucibus mi.\nEtiam tincidunt enim in purus euismod, ac imperdiet augue laoreet. Sed vitae magna nisi. Pellentesque nec iaculis risus. Vestibulum eget semper justo. Fusce nibh arcu, lobortis eget massa mattis, efficitur commodo risus. Donec auctor eros ut augue sagittis consequat. Cras pharetra eros eget rhoncus semper. Nunc leo lacus, egestas ut fermentum ac, tempor eu massa. Suspendisse blandit, purus in fringilla sagittis, turpis ante gravida eros, et gravida justo nisi id magna. In hac habitasse platea dictumst. Nulla blandit commodo lacus, sit amet efficitur ante. Nulla ultricies lacus dui, ac pellentesque felis hendrerit at. Aenean eget molestie felis. Nullam efficitur, eros sit amet vulputate elementum, mi turpis volutpat sem, eget lacinia neque erat at tellus. Nam volutpat viverra varius. Duis sed nunc facilisis, porttitor lorem quis, laoreet felis.";
    #endif
}