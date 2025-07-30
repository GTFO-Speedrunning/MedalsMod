using System;
using CellMenu;
using Il2CppInterop.Runtime.Attributes;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace MedalsMod.GameObj.Prefabs;

internal sealed class GenericButton : MonoBehaviour, IMedalPrefab
{
    public Action OnButtonPressAction;
    
    [HideFromIl2Cpp]
    public TextMeshPro Text { get; set; }
    
    public void Init()
    {
        var cmItem = gameObject.GetComponentInChildren<CM_Item>();

        cmItem.OnBtnPressCallback = (Action<int>) OnButtonPressed;

        Text = gameObject.GetComponentInChildren<TextMeshPro>();
        Text.SetText("Button");
    }
    
    public void SetPopupSpriteMode(bool value)
    {
        var layer = value ? Utils.SortingLayers.POPUP_SPRITE : Utils.SortingLayers.MENU_SPRITE;

        foreach (var renderer in gameObject.GetComponentsInChildren<Renderer>())
        {
            renderer.sortingLayerName = layer;
        }
    }

    public void SetText(string text)
    {
        Text.SetText(text);
    }

    private void OnButtonPressed(int _)
    {
        OnButtonPressAction?.Invoke();
    }

    [HideFromIl2Cpp]
    public static void Create(Action<GameObject> onCompleted)
    {
        var prefab = MainMenuGuiLayer.Current.PageRundownNew.m_discordButton.gameObject;
        
        var go = Instantiate(prefab);

        go.name = "GenericButton";
        
        var cmItem = go.GetComponentInChildren<CM_Item>();

        DestroyImmediate(go.GetComponent<TMP_Localizer>());
        
        cmItem.OnBtnPressCallback = (Action<int>) Nothing;

        cmItem.m_onBtnPress = new UnityEvent();
        
        go.DontDestroyAndSetHideFlags();
        
        onCompleted?.Invoke(go);
    }

    private static void Nothing(int _)
    {
        
    }
}