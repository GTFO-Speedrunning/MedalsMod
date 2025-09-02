using System;
using System.Collections.Generic;
using System.Linq;
using GameData;
using MedalsMod.Data;
using MedalsMod.GameObj;
using MedalsMod.GameObj.Prefabs;
using MedalsMod.UI.Menu;
using UnityEngine;

namespace MedalsMod.UI;

internal sealed class HintsListUI
{
    private readonly SelectionPopupMenu _menu;

    private static HintsListUI _instance;
    public static HintsListUI Instance => _instance ??= new HintsListUI();

    private HintsListUI()
    {
        _menu = new SelectionPopupMenu();
        
        var allLevels = Utils.AllExpeditions;
        
        var bestTimeText = MedalsLocalization.Get(MedalsLocalization.Constants.KEY_BEST_TIME);
        var clickConfirmText = $"<color=orange>{MedalsLocalization.Get(MedalsLocalization.Constants.KEY_CLICK_AGAIN_TO_SHOW_HINTS)}</color>";
        
        foreach (var tier in Enum.GetValues<eRundownTier>())
        {
            if (tier == eRundownTier.Surface)
                continue;

            var tierLetter = tier.ToString().Substring(4);
            
            var header = new SelectionPopupHeader($"{tierLetter} Tier")
            {
                IsActiveText = string.Empty,
                SetActiveConfirmText = clickConfirmText,
                SpriteLargeSize = Vector2.one * 3
            };

            foreach (var expedition in allLevels.Where(exp => exp.Tier == tier).OrderBy(LevelOrder))
            {
                var sprite = MedalImages.NoMedal;

                var expeditionName = expedition.GetName();

                if (SavedMedals.TryGetHighestMedal(expeditionName, out var pbMedal))
                {
                    sprite = MedalImages.GetSpriteFromMedal(pbMedal);
                }

                var time = StackedMedalDisplay.NO_TIME;
                if (SavedMedals.TryGetBestTime(expeditionName, out var pbTime))
                    time = pbTime.ToString();
                
                header.AddItem(new SelectionPopupItem()
                {
                    ID = expeditionName,
                    DisplayName = $"{expeditionName} - \"{expedition.ExpeditionInTier.Descriptive.PublicName}\"",
                    clickedAction = OnItemClicked,
                    CloseMenu = false,
                    SpriteSmall = sprite,
                    SpriteLarge = sprite,
                    upperTextCustomization = UpperTextSetter,
                    subtitleTextCustomization = SubtitleSetter,
                    SubTitle = pbMedal.Localize(),
                    Description = $"{time} {bestTimeText}"
                });
            }
            
            _menu.AddHeader(header);
        }
    }

    private string LevelOrder(Utils.ExpeditionInTierDataWrapped exp)
    {
        var name = exp.GetName();
        
        if (name == "T")
        {
            return "___";
        }

        return name;
    }

    private static string UpperTextSetter(ISelectionPopupItem item, string suptitle)
    {
        var levelName = item.ID;

        if (MedalsLocalization.HasHints(levelName))
            return suptitle;

        return $"<#100>{MedalsLocalization.Get(MedalsLocalization.Constants.KEY_NO_HINTS_AVAILABLE)}</color>";
    }
    
    private static string SubtitleSetter(ISelectionPopupItem item, string subtitle)
    {
        var levelName = item.ID;

        var newSubtitle = StackedMedalDisplay.NO_TIME;
        
        if (SavedMedals.TryGetBestTime(levelName, out var pbTime))
        {
            newSubtitle = pbTime.ToString();
        }

        return $"{newSubtitle} {MedalsLocalization.Get(MedalsLocalization.Constants.KEY_BEST_TIME)}";
    }

    private void OnItemClicked(ISelectionPopupItem item)
    {
        if (!item.WasDoubleClick)
            return;

        var levelName = item.ID;

        if (!MedalsLocalization.HasHints(levelName))
            return;
        
        item.CloseMenu = true;
        
        PopupExtended.ShowHintsPopup(levelName);
    }

    public void Show(string levelName = null)
    {
        var tier = Utils.GetTier(levelName);
        var key = Math.Max(0, (int)tier - 1);
        _menu.Show(key);

        if (!_menu.TryGetHeader(key, out var header))
            return;

        header.LastSelectedItemID = levelName;

        var itemToScrollTo = header.Items.FirstOrDefault(i => i.ID == levelName);

        var scrollPos = itemToScrollTo?.ScrollPosition ?? 0;
        
        // Redraw so the selected item properly changes
        header.Draw(key, scrollPos);
    }

    public void Hide()
    {
        _menu.Hide();
    }

    /// <summary>
    /// The menu doesn't refresh, so we have to just yeet it whenever a new time gets set to update everything xd
    /// </summary>
    public static void RefreshMenu()
    {
        _instance = null;
    }
}