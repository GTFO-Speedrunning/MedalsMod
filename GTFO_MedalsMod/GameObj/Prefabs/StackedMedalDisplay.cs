using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppInterop.Runtime.Attributes;
using MedalsMod.Data;
using MedalsMod.UI;
using TMPro;
using UnityEngine;
using Time = MedalsMod.Data.Time;

namespace MedalsMod.GameObj.Prefabs;

internal sealed class StackedMedalDisplay : MonoBehaviour, IMedalPrefab, ILocalizationUpdateReceiver
{
    private const string GO_NAME_TITLE = "Header";
    private const string GO_NAME_SEPARATOR = "Separator";
    private const string GO_NAME_PB = $"{nameof(SingleMedalTimeDisplay)}_PB";
    private const string GO_NAME_PREFIX_MEDAL = $"{nameof(SingleMedalTimeDisplay)}_Medal_";
    
    internal const string NO_TIME = "<#333>--:--";
    
    private TextMeshPro _titleTMP;
    private MeshRenderer _separatorMeshRenderer;
    private SingleMedalTimeDisplay _personalBest;
    
    private readonly Dictionary<Medal, SingleMedalTimeDisplay> _medalToInfoMap = new();

    public void Init()
    {
        for (var i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);

            switch (child.name)
            {
                case GO_NAME_TITLE:
                    _titleTMP = child.GetComponent<TextMeshPro>();
                    continue;
                case GO_NAME_PB:
                    _personalBest = child.GetComponent<SingleMedalTimeDisplay>();
                    continue;
                case GO_NAME_SEPARATOR:
                    _separatorMeshRenderer = child.GetComponent<MeshRenderer>();
                    continue;
            }

            if (!child.name.StartsWith(GO_NAME_PREFIX_MEDAL))
                continue;

            var medalString = child.name.Substring(GO_NAME_PREFIX_MEDAL.Length);

            if (!Enum.TryParse<Medal>(medalString, true, out var medal))
                continue;

            var display = child.GetComponent<SingleMedalTimeDisplay>();
            display.SpriteRenderer.sprite = MedalImages.GetSpriteFromMedal(medal);
            _medalToInfoMap[medal] = display;
        }
        
        SetPopupSpriteMode(false);
        
        UpdateLocalization();
        
        UpdateMedals(MedalDataLoader.KEY_ZERO);
    }

    public void UpdateLocalization()
    {
        _titleTMP.SetText($"<color=orange>{MedalsLocalization.Get(MedalsLocalization.Constants.KEY_SPEEDRUN_MEDALS_TEXT)}</color>");
        _personalBest.MedalText.SetText(MedalsLocalization.Get(MedalsLocalization.Constants.KEY_PB));
        
        foreach (var (medal, component) in _medalToInfoMap)
        {
            component.MedalText.SetText(medal.Localize());
        }
    }

    public void SetPopupSpriteMode(bool value)
    {
        foreach (var (_, component) in _medalToInfoMap)
        {
            component.SetPopupSpriteMode(value);
        }
        
        _personalBest.SetPopupSpriteMode(value);
        
        var layer = value ? Utils.SortingLayers.POPUP_SPRITE : Utils.SortingLayers.MENU_SPRITE;
        _titleTMP.gameObject.GetComponent<MeshRenderer>().sortingLayerName = layer;
        _separatorMeshRenderer.sortingLayerName = layer;
    }
    
    [HideFromIl2Cpp]
    public void UpdateMedals(string levelName)
    {
        SavedMedals.TryGetHighestMedal(levelName, out var pbMedal);
        SavedMedals.TryGetBestTime(levelName, out var pbTime);
        var pbMedalColor = MedalColors.GetMedalColor(pbMedal);
        
        UpdateMedals(levelName, pbMedal, pbTime, pbMedalColor);
    }
    
    [HideFromIl2Cpp]
    public void UpdateMedals(string levelName, Medal pbMedal, Time pbTime, string pbMedalColor)
    {
        if (!MedalRegistry.AllMedals.TryGetValue(levelName, out var medalTimes))
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        
        _personalBest.TimeText.SetText(NO_TIME);
        _personalBest.SetGradientActive(false);
        
        if (pbTime != null)
        {
            _personalBest.TimeText.SetText($"{pbTime}");
            if (ColorUtility.TryParseHtmlString(pbMedalColor, out var col))
            {
                _personalBest.SetGradientActive(true);
                _personalBest.SetGradientColor(new Color(col.r, col.g, col.b, 0.1f));
            }
        }

        foreach (var (medal, component) in _medalToInfoMap)
        {
            var time = medalTimes.GetTime(medal);
            component.gameObject.SetActive(time != null);
            
            var timeString = $"{time}";
            if (time?.stamp <= 10)
                timeString = NO_TIME;
            
            component.TimeText.SetText(timeString);
        }
        
        _personalBest.SpriteRenderer.enabled = pbMedal != Medal.None;
        _personalBest.SpriteRenderer.sprite = MedalImages.GetSpriteFromMedal(pbMedal);
        
        var sortValue = 3;
        var pbWasPositioned = false;

        foreach (var medal in Enum.GetValues<Medal>().Reverse())
        {
            if (!_medalToInfoMap.TryGetValue(medal, out var info))
                continue;
            
            if (!pbWasPositioned && pbMedal >= medal)
            {
                Reposition(_personalBest, sortValue--);
                pbWasPositioned = true;
            }

            Reposition(info, sortValue--);
        }
        
        if (!pbWasPositioned)
            Reposition(_personalBest, sortValue);
    }
    
    [HideFromIl2Cpp]
    public static void Reposition(SingleMedalTimeDisplay comp, int index)
    {
        comp.transform.localPosition = Vector3.up * 50 * index;
    }
    
    [HideFromIl2Cpp]
    public static void Create(Action<GameObject> onCompleted)
    {
        PrefabManager.Instantiate((Action<SingleMedalTimeDisplay>)OnDone);
        return;

        void OnDone(SingleMedalTimeDisplay personalBest)
        {
            var holderGO = new GameObject(nameof(StackedMedalDisplay));
            holderGO.AddComponent<RectTransform>();
            holderGO.layer = LayerManager.LAYER_UI;

            CreateMedalTimeDisplay(Medal.Bronze, holderGO.transform);
            CreateMedalTimeDisplay(Medal.Silver, holderGO.transform);
            CreateMedalTimeDisplay(Medal.Gold, holderGO.transform);
            CreateMedalTimeDisplay(Medal.Champion, holderGO.transform);
            
            personalBest.transform.SetParent(holderGO.transform);
            personalBest.gameObject.name = GO_NAME_PB;
            personalBest.SpriteRenderer.enabled = false;
            personalBest.MedalText.SetText("PB");
            
            var headerGO = Instantiate(personalBest.TimeText.gameObject, holderGO.transform);
            headerGO.name = GO_NAME_TITLE;
            var headerTMP = headerGO.GetComponent<TextMeshPro>();
            headerTMP.SetText("<color=orange>Speedrun Medals</color>");
            headerGO.transform.localPosition = Vector3.up * 50 * 5;
            
            var separator = new GameObject(GO_NAME_SEPARATOR);
            var rectTrans = separator.AddComponent<RectTransform>();
            rectTrans.sizeDelta = Vector2.one;
            separator.transform.SetParent(holderGO.transform);
            var tmp = separator.AddComponent<TextMeshPro>();
            tmp.SetText("-");
            separator.transform.localPosition = new Vector3(72f, 200f, 0f);
            separator.transform.localScale = new Vector3(350f, 5f, 1f);
            separator.layer = LayerManager.LAYER_UI;
            
            holderGO.SetActive(false);
            
            DontDestroyOnLoad(holderGO);
            holderGO.hideFlags = HideFlags.HideAndDontSave | HideFlags.DontUnloadUnusedAsset;
            
            onCompleted.Invoke(holderGO);
        }

        void CreateMedalTimeDisplay(Medal medal, Transform parent)
        {
            PrefabManager.Instantiate((SingleMedalTimeDisplay val) =>
            {
                val.transform.SetParent(parent);
                val.gameObject.name = GO_NAME_PREFIX_MEDAL + medal;
            }, medal);
        }
    }
}