using System;
using Il2CppInterop.Runtime.Attributes;
using MedalsMod.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MedalsMod.GameObj.Prefabs;

internal class SingleMedalTimeDisplay : MonoBehaviour, IMedalPrefab
{
    private const string GO_NAME_TIME_TMP = "TimeInfoText";
    private const string GO_NAME_NAME_TMP = "MedalInfoText";
    private const string GO_NAME_SPRITE_RENDERER = "MedalRenderer";
    private const string GO_NAME_BACKGROUND_GRADIENT = "GradientBackground";

    public void Init()
    {
        MedalText = transform.FindChild(GO_NAME_NAME_TMP).GetComponent<TextMeshPro>();
        TimeText = transform.FindChild(GO_NAME_TIME_TMP).GetComponent<TextMeshPro>();
        SpriteRenderer = transform.FindChild(GO_NAME_SPRITE_RENDERER).GetComponent<SpriteRenderer>();
        GradientBackground = transform.FindChild(GO_NAME_BACKGROUND_GRADIENT).GetComponent<SpriteRenderer>();
        
        SetGradientActive(false);
        SetMedalText("MEDAL HERE");
        SetTimeText("TIME HERE");
        SetMedalIcon(Medal.None);
    }

    [HideFromIl2Cpp]
    public SpriteRenderer SpriteRenderer { get; set; }
    [HideFromIl2Cpp]
    public TextMeshPro TimeText { get; set; }
    [HideFromIl2Cpp]
    public TextMeshPro MedalText { get; set; }
    [HideFromIl2Cpp]
    public SpriteRenderer GradientBackground { get; set; }
    
    [HideFromIl2Cpp]
    public void SetMedalIcon(Medal medal)
    {
        SpriteRenderer.sprite = MedalImages.GetSpriteFromMedal(medal);
    }
    
    public void SetMedalText(string text)
    {
        MedalText.SetText(text);
    }

    public void SetTimeText(string text)
    {
        TimeText.SetText(text);
    }

    public void SetGradientActive(bool active)
    {
        GradientBackground.gameObject.SetActive(active);
    }
    
    public void SetGradientColor(Color col)
    {
        GradientBackground.color = col;
    }

    public void SetPopupSpriteMode(bool value)
    {
        var layer = value ? Utils.SortingLayers.POPUP_SPRITE : Utils.SortingLayers.MENU_SPRITE;
        SpriteRenderer.sortingLayerName = layer;
        TimeText.gameObject.GetComponent<MeshRenderer>().sortingLayerName = layer;
        MedalText.gameObject.GetComponent<MeshRenderer>().sortingLayerName = layer;
        GradientBackground.sortingLayerName = layer;
    }
    
    [HideFromIl2Cpp]
    public static void Create(Action<GameObject> onCompleted)
    {
        var pageLoadoutTrans = GuiManager.Current.m_mainMenuLayer.PageLoadout.transform;
            
        var shareText = pageLoadoutTrans.FindChildRecursive("ShareText").gameObject;
        
        var mainGO = new GameObject(nameof(SingleMedalTimeDisplay));
        
        mainGO.AddComponent<RectTransform>();
        mainGO.transform.SetParent(null);
        mainGO.transform.localPosition = Vector3.zero;

        var spriteGO = new GameObject(GO_NAME_SPRITE_RENDERER);
        spriteGO.AddComponent<RectTransform>();
        spriteGO.transform.SetParent(mainGO.transform);
        spriteGO.transform.localPosition = new Vector3(-40f, -8.5f, 0f);
        spriteGO.transform.localScale = Vector3.one * 4.5f;
        var spriteRenderer = spriteGO.AddComponent<SpriteRenderer>();
        spriteRenderer.sortingLayerName = Utils.SortingLayers.MENU_SPRITE;
        
        var medalInfoTextGO = Instantiate(shareText, mainGO.transform);
        medalInfoTextGO.SetActive(true);
        Destroy(medalInfoTextGO.GetComponent<TMP_Localizer>());
        medalInfoTextGO.name = GO_NAME_NAME_TMP;
        medalInfoTextGO.transform.localPosition = new Vector3(140f, 10f, 0f);
        medalInfoTextGO.transform.localScale = Vector3.one * 2;
        var medalTmp = medalInfoTextGO.GetComponent<TextMeshPro>();
        medalTmp.SetText("MEDAL HERE");

        var timeInfoTextGO = Instantiate(shareText, mainGO.transform);
        timeInfoTextGO.SetActive(true);
        Destroy(timeInfoTextGO.GetComponent<TMP_Localizer>());
        timeInfoTextGO.name = GO_NAME_TIME_TMP;
        timeInfoTextGO.transform.localPosition = new Vector3(5f, 10f, 0f);
        timeInfoTextGO.transform.localScale = Vector3.one * 2;
        var timeTmp = timeInfoTextGO.GetComponent<TextMeshPro>();
        timeTmp.SetText("TIMER HERE");

        var pageMap = MainMenuGuiLayer.Current.PageMap;

        var gradientPrefab = pageMap.m_mapLegend.transform.FindChild("Header").FindChild("Background");

        var gradient = Instantiate(gradientPrefab, mainGO.transform);

        gradient.name = GO_NAME_BACKGROUND_GRADIENT;
        gradient.localPosition = new Vector3(-65f, -8f, 0f);
        gradient.localRotation = Quaternion.Euler(0, 0, 180);
        gradient.localScale = new Vector3(1f, 1.75f, 1.5f);
        var gradientRenderer = gradient.GetComponent<SpriteRenderer>();
        gradientRenderer.sortingLayerName = Utils.SortingLayers.MENU_SPRITE;
        gradientRenderer.sortingOrder = -1;
        
        mainGO.SetActive(false);
        
        mainGO.hideFlags = HideFlags.HideAndDontSave | HideFlags.DontUnloadUnusedAsset;
        DontDestroyOnLoad(mainGO);
        
        DefaultControls.SetLayerRecursively(mainGO, LayerManager.LAYER_UI);

        onCompleted.Invoke(mainGO);
    }
}