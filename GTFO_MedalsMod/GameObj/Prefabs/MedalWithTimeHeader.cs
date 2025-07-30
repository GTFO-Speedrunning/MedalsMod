using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using MedalsMod.Data;
using TMPro;
using UnityEngine;
// ReSharper disable FieldCanBeMadeReadOnly.Local
// ReSharper disable InconsistentNaming

namespace MedalsMod.GameObj.Prefabs;

internal sealed class MedalWithTimeHeader : MonoBehaviour, IMedalPrefab
{
    private const string TIME_TEXT_GO = "TMP_GoalTime";
    private const string MEDAL_NAME_GO = "TMP_MedalName";
    private const string SPRITE_RENDERER_GO = "SpriteRenderer";

    private Il2CppReferenceField<TextMeshPro> _RF_medalNameTMP = null!;
    private Il2CppReferenceField<TextMeshPro> _RF_timeTMP = null!;
    private Il2CppReferenceField<SpriteRenderer> _RF_medalRenderer = null!;

    private TextMeshPro _medalNameTMP
    {
        get => _RF_medalNameTMP.Get();
        set => _RF_medalNameTMP.Set(value);
    }
    
    private TextMeshPro _timeTMP
    {
        get => _RF_timeTMP.Get();
        set => _RF_timeTMP.Set(value);
    }
    
    private SpriteRenderer _medalRenderer
    {
        get => _RF_medalRenderer.Get();
        set => _RF_medalRenderer.Set(value);
    }

    public void Init()
    {
        Setup();

        UpdateDisplay(Medal.Bronze, "Time Here");
    }

    private void Setup()
    {
        _medalNameTMP = transform.FindChild(MEDAL_NAME_GO).GetComponent<TextMeshPro>();
        _timeTMP = transform.FindChild(TIME_TEXT_GO).GetComponent<TextMeshPro>();
        _medalRenderer = transform.GetComponentInChildren<SpriteRenderer>();
    }

    internal void UpdateDisplay(Medal medal, string time)
    {
        if (_medalNameTMP == null)
            Setup();
        
        _medalNameTMP.SetText(medal.Localize());
        _timeTMP.SetText($"<#777>{time}</color>");
        _medalRenderer.sprite = MedalImages.GetSpriteFromMedal(medal);
    }
    
    [HideFromIl2Cpp]
    public static void Create(Action<GameObject> onCompleted)
    {
        var go = new GameObject("SingleHintPopupPrefab");

        var rectTrans = go.AddComponent<RectTransform>();
        
        rectTrans.localScale = Vector3.one * 9f;
        
        var tmp = CreateText(go.transform, MEDAL_NAME_GO);

        tmp.SetText("Medal Name Here");
        tmp.transform.localPosition = new Vector3(0, 1f, 0);
        
        var timeTmp = CreateText(go.transform, TIME_TEXT_GO);
        
        timeTmp.SetText("3:30");
        timeTmp.transform.localPosition = new Vector3(0, -2.5f, 0);
        timeTmp.transform.localScale = Vector3.one * 0.66f;
        //tmp.linkedTextComponent

        var spriteHolder = new GameObject(SPRITE_RENDERER_GO);
        
        spriteHolder.transform.SetParent(go.transform);
        spriteHolder.transform.localPosition = new Vector3(-6.5f, 0f, 0f);
        spriteHolder.transform.localScale = Vector3.one;

        spriteHolder.AddComponent<RectTransform>();
        
        var renderer = spriteHolder.AddComponent<SpriteRenderer>();

        renderer.sprite = MedalImages.GetSpriteFromMedal(Medal.Champion);
        renderer.sortingLayerName = Utils.SortingLayers.GLOBAL_POPUP_TEXT;
        
        go.SetUILayer();
        
        go.SetActive(false);
        
        onCompleted?.Invoke(go);
    }

    private static TextMeshPro CreateText(Transform parent, string textID)
    {
        var go = new GameObject(textID);

        go.transform.SetParent(parent);
        go.transform.localPosition = Vector3.zero;
        go.transform.localScale = Vector3.one;
        
        var rectTrans = go.AddComponent<RectTransform>();
        
        rectTrans.pivot = new Vector2(0f, 0.5f);
        rectTrans.sizeDelta = new Vector2(50f, 5f);
        
        var tmp = go.AddComponent<TextMeshPro>();

        tmp.sortingLayerID = SortingLayer.NameToID(Utils.SortingLayers.GLOBAL_POPUP_TEXT);

        tmp.SetToGTFOFont();
        
        return tmp;
    }
}