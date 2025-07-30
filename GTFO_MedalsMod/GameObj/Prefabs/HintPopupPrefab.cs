using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using CellMenu;
using Il2CppInterop.Runtime.Attributes;
using MedalsMod.Data;
using MedalsMod.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace MedalsMod.GameObj.Prefabs;

internal sealed partial class HintPopupPrefab : MonoBehaviour, IMedalPrefab
{
    private const string CUSTOM_CONTENT_HOLDER = "CustomContentHolder";
    private const string EXTRA_HEADER_GO = "ExtraHeaderGO";
    private const string DISABLED_PARTS_GO = "DisabledGOs";
    private const string PREFIX_HINT_HOLDER = "HintHolder_";
    
    private const string TMP_MAIN_GO = "MainTMP";

    private bool _hasInitialized;
    private CM_GlobalPopup _popup;
    private Transform _disabledGOsTrans;
    private Transform _contentHolder;
    private readonly Dictionary<Medal, SingleHintDisplay> _hintDisplays = new();
    private TextMeshPro _allHintsHeaderTMP;
    private string _lastLevel;

    public void Init()
    {
        if (_hasInitialized)
            return;
        
        _hasInitialized = true;
        
        _popup = gameObject.GetComponent<CM_GlobalPopup>();

        _disabledGOsTrans = transform.FindChild(DISABLED_PARTS_GO);
        _contentHolder = transform.FindChild(CUSTOM_CONTENT_HOLDER);

        var extraHeaderGO = _popup.m_contentHolder.FindChild(EXTRA_HEADER_GO);
        var headerItem = extraHeaderGO.GetComponentInChildren<CM_Item>();

        headerItem.m_textAlphaOut = 1f;
        headerItem.m_textAlphaOver = 1f;
        headerItem.m_spriteAlphaOut = 0.8f;
        headerItem.m_spriteAlphaOver = 1f;
        headerItem.m_textColorOut[0] = Color.black;
        headerItem.m_spriteColorOut = new Color(0.75f, 0.67f, 0.64f, 0.8f);
        headerItem.m_spriteColorOver = Color.white;
        headerItem.OnHoverOut();

        _allHintsHeaderTMP = extraHeaderGO.GetComponentInChildren<TextMeshPro>();

        headerItem.OnBtnPressCallback = (Action<int>) DismissAndShowAll;
        
        MedalDisplays.RegisterLocalizationUpdateable(new ActionLocalizationUpdate(() =>
        {
            _allHintsHeaderTMP.SetText(MedalsLocalization.Get(MedalsLocalization.Constants.KEY_ALL_HINTS));
        }));
        
        for (var i = 0; i < _contentHolder.childCount; i++)
        {
            var child = _contentHolder.GetChild(i);

            if (!child.name.StartsWith(PREFIX_HINT_HOLDER))
                continue;

            if (!Enum.TryParse<Medal>(child.name.Remove(0, PREFIX_HINT_HOLDER.Length), out var medal))
                continue;
            
            _hintDisplays[medal] = new SingleHintDisplay(child.gameObject);
        }
    }

    private void DismissAndShowAll(int _)
    {
        _popup.Close();
        HintsListUI.Instance.Show(_lastLevel);
    }
    
    private class SingleHintDisplay
    {
        public GameObject GameObject { get; set; }
        private TextMeshPro TextMeshPro { get; set; }
        private RectTransform RectTransform { get; set; }
        private MedalWithTimeHeader MedalDisplay { get; set; }

        public SingleHintDisplay(GameObject go)
        {
            GameObject = go;
            TextMeshPro = go.transform.FindChild(TMP_MAIN_GO).GetComponent<TextMeshPro>();
            RectTransform = TextMeshPro.GetComponent<RectTransform>();
            MedalDisplay = go.GetComponentInChildren<MedalWithTimeHeader>(true);
        }

        public void UpdateMedalTime(Medal medal, string time)
        {
            MedalDisplay.UpdateDisplay(medal, time);
        }

        public void SetHintText(string text)
        {
            TextMeshPro.SetText(text);
        }

        public void ApplyLayout(Layout.Entry layout)
        {
            GameObject.transform.localPosition = layout.Position;
            RectTransform.localPosition = layout.LocalTextPosition;
            RectTransform.sizeDelta = layout.SizeDelta;
        }
    }

    public void Start()
    {
        Init();

        foreach (var (medal, display) in _hintDisplays)
        {
            display.GameObject.SetActive(false);
        }
        
        CoroutineManager.StartCoroutine(DelayedSetup().WrapToIl2Cpp());
    }

    private IEnumerator DelayedSetup()
    {
        yield return null;

        var level = _popup.m_upperText.text;

        SetLayout(LayoutType.List);
        SetContent(level);
    }

    private void SetLayout(LayoutType layoutType)
    {
        if (!Layouts.TryGetValue(layoutType, out var layout))
            return;

        foreach (var (medal, display) in _hintDisplays)
        {
            display.ApplyLayout(layout.Get(medal));
        }
    }

    private void SetContent(string level)
    {
        _lastLevel = level;
        
        if (!MedalRegistry.AllMedals.TryGetValue(level, out var medalTimes))
        {
            medalTimes = new("0:0 0:0 0:0 0:0");
        }

        var soundPlayer = GlobalPopupMessageManager.Current.m_popupSoundPlayer;
        
        const float baseDelay = 1f;
        const float between = 0.6f;
        var count = 0;
        foreach (var (medal, display) in _hintDisplays)
        {
            if (!TryGetHint(level, medal, out var hint))
            {
                display.GameObject.SetActive(false);
                continue;
            }

            var delay = baseDelay + between * count++;
            CoroutineManager.BlinkIn(display.GameObject, delay);
            _popup.PlayPopupSoundEffect(display.GameObject, soundPlayer, count, delay);
            display.UpdateMedalTime(medal, $"{medalTimes.GetTime(medal)}");
            display.SetHintText(hint);
        }
    }

    private static bool TryGetHint(string level, Medal medal, out string hint)
    {
        hint = MedalsLocalization.GetHint(level, medal);
        
        if (string.IsNullOrWhiteSpace(hint))
            return false;

        return !hint.StartsWith("LOCALIZATION HINT NOT FOUND:");
    }

    [HideFromIl2Cpp]
    public static void Create(Action<GameObject> onCompleted)
    {
        PrefabManager.Instantiate<MedalWithTimeHeader>(hintPrefab =>
        {
            var prefab = GlobalPopupMessageManager.m_popupTypeToPrefabMap[PopupType.Confirmation].gameObject;

            var go = Instantiate(prefab);

            var globalPopup = go.GetComponent<CM_GlobalPopup>();
            
            go.name = "MedalsModHintsPopupPrefab";

            var customContentHolder = new GameObject(CUSTOM_CONTENT_HOLDER);
            
            customContentHolder.transform.SetParent(go.transform);
            customContentHolder.transform.localPosition = Vector3.zero;
            customContentHolder.transform.localScale = Vector3.one;
            
            customContentHolder.AddComponent<RectTransform>();
            
            hintPrefab.transform.SetParent(customContentHolder.transform);
            hintPrefab.transform.localPosition = new Vector3(-60, 120f, 0f);

            hintPrefab.gameObject.SetActive(false);
            
            CreateHintThing(customContentHolder.transform, PREFIX_HINT_HOLDER + Medal.Champion, new Vector3(-620f, 280f, 0f));
            CreateHintThing(customContentHolder.transform, PREFIX_HINT_HOLDER + Medal.Gold, new Vector3(-620f, -60f, 0f));
            CreateHintThing(customContentHolder.transform, PREFIX_HINT_HOLDER + Medal.Silver, new Vector3(120f, 280f, 0f));
            CreateHintThing(customContentHolder.transform, PREFIX_HINT_HOLDER + Medal.Bronze, new Vector3(120f, -60f, 0f));
            
            var disabledGo = new GameObject(DISABLED_PARTS_GO);
            
            disabledGo.transform.SetParent(go.transform);
            disabledGo.transform.localPosition = Vector3.zero;
            disabledGo.SetActive(false);
            
            // Disabling the two text fields by unparenting them from the content holder
            // also prevents them from getting blinked in
            globalPopup.m_upperText.transform.SetParent(disabledGo.transform);
            globalPopup.m_lowerText.transform.SetParent(disabledGo.transform);

            var extraHeaderGo = Instantiate(globalPopup.m_headerText.transform.parent.gameObject, globalPopup.m_headerText.transform.parent.parent, true);

            extraHeaderGo.name = EXTRA_HEADER_GO;
            extraHeaderGo.transform.localPosition += new Vector3(450, 0, 0);
            extraHeaderGo.GetComponentInChildren<TextMeshPro>().SetText(MedalsLocalization.Get(MedalsLocalization.Constants.KEY_ALL_HINTS));
            
            var extraHeaderItem = extraHeaderGo.AddComponent<CM_Item>();
            
            var collider = extraHeaderGo.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(350f, 35f);
            collider.offset = new Vector2(175f, 18f);
            
            extraHeaderItem.m_textAlphaOut = 1f;
            extraHeaderItem.m_textAlphaOver = 1f;
            extraHeaderItem.m_spriteAlphaOut = 0.9f;
            extraHeaderItem.m_spriteAlphaOver = 1f;

            extraHeaderItem.m_alphaSpriteOnHover = true;
            extraHeaderItem.m_alphaTextOnHover = true;
            
            extraHeaderItem.m_hoverSpriteArray = extraHeaderGo.GetComponentsInChildren<SpriteRenderer>().ToArray();
            
            extraHeaderItem.Setup();
            extraHeaderItem.CheckAndSetTextAlpha();
            extraHeaderItem.m_onBtnPress = new UnityEvent();
            extraHeaderItem.OnBtnPressCallback = (Action<int>) (_ => {});

            
            DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave | HideFlags.DontUnloadUnusedAsset;

            go.SetActive(false);
            
            onCompleted.Invoke(go);
        });
    }

    private static void CreateHintThing(Transform parent, string goName, Vector3 localPosition)
    {
        PrefabManager.Instantiate<MedalWithTimeHeader>(hintPrefab =>
        {
            var holder = new GameObject(goName);
            
            holder.AddComponent<RectTransform>();

            holder.transform.SetParent(parent);
            holder.transform.localPosition = localPosition;
            holder.transform.localScale = Vector3.one;
            
            hintPrefab.transform.parent = holder.transform;
            hintPrefab.transform.localPosition = Vector3.zero;

            var mainTMPGO = new GameObject(TMP_MAIN_GO);
            
            mainTMPGO.transform.SetParent(holder.transform);
            mainTMPGO.transform.localPosition = new Vector3(-100, -55f, 0f);
            mainTMPGO.transform.localScale = Vector3.one * 6;
            
            var mainRectTrans = mainTMPGO.AddComponent<RectTransform>();
            mainRectTrans.sizeDelta = new Vector2(115f, 37.5f);
            mainRectTrans.pivot = new Vector2(0f, 1f); // Top left corner
            
            var tmp = mainTMPGO.AddComponent<TextMeshPro>();
            tmp.SetToGTFOFont();
            tmp.sortingLayerID = SortingLayer.NameToID(Utils.SortingLayers.GLOBAL_POPUP_TEXT);
            
#if DEBUG
            tmp.SetText(Utils.LOREM_IPSUM);
#else
            tmp.SetText(string.Empty);
#endif
            
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            
            holder.SetUILayer();
        });
    }

    
}