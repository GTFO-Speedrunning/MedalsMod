using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime.Attributes;
using MedalsMod.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace MedalsMod.GameObj.Prefabs;

internal sealed class MedalIconsHorizontal : MonoBehaviour, IMedalPrefab
{
    private const string PREFIX_GAMEOBJECTS = "MedalHolder_";

    internal Dictionary<Medal, SingleMedalWithMask> MedalDisplays = new();
    
    public void Init()
    {
        for (var i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);

            if (!child.name.StartsWith(PREFIX_GAMEOBJECTS))
                continue;

            if (!Enum.TryParse<Medal>(child.name.Substring(PREFIX_GAMEOBJECTS.Length), out var medal))
                continue;

            var display = child.GetComponent<SingleMedalWithMask>();
            MedalDisplays[medal] = display;
            display.Setup(medal);
        }
    }
    
    public void BlinkIn()
    {
        var baseTime = 8.5f;
        
        var hasSecondary = RundownManager.HasSecondaryLayer(RundownManager.ActiveExpedition);
        var hasOverload = RundownManager.HasThirdLayer(RundownManager.ActiveExpedition);

        if (!hasSecondary)
            baseTime -= 1.1f;

        if (!hasOverload)
            baseTime -= 1.1f;
        
        CoroutineManager.StartCoroutine(BlinkInRoutine(initialDelay: baseTime).WrapToIl2Cpp());
    }
    
    private IEnumerator BlinkInRoutine(float initialDelay)
    {
        foreach (var (_, display) in MedalDisplays)
        {
            display.Reset();
        }

        yield return new WaitForSeconds(initialDelay);
        
        // Get info from host about completion time
        var achievedMedal = TimeCollector.GetMedalForLastRun();

        if (achievedMedal == Medal.None)
        {
            yield break;
        }
        
        foreach (var (medal, display) in MedalDisplays)
        {
            if (medal > achievedMedal)
                continue;
            
            display.Reveal();

            yield return new WaitForSeconds(0.7f);
        }
    }
    
    [HideFromIl2Cpp]
    public static void Create(Action<GameObject> onCompleted)
    {
        PrefabManager.Instantiate<SingleMedalWithMask>(displayBronze =>
        {
            var containerGO = new GameObject("MedalContainer");
            
            containerGO.AddComponent<RectTransform>();
        
            var sortingGroup = containerGO.AddComponent<SortingGroup>();
            sortingGroup.sortingLayerName = Utils.SortingLayers.POPUP_SPRITE;
            sortingGroup.sortingOrder = 3;

            displayBronze.name = $"{PREFIX_GAMEOBJECTS}{Medal.Bronze}";
            displayBronze.transform.SetParent(containerGO.transform);
            displayBronze.transform.localPosition = Vector3.zero;
            CreateMedal(containerGO.transform, Medal.Silver);
            CreateMedal(containerGO.transform, Medal.Gold);
            CreateMedal(containerGO.transform, Medal.Champion);
            
            containerGO.SetUILayer();
            containerGO.DontDestroyAndSetHideFlags();
            
            onCompleted?.Invoke(containerGO);
        });
    }

    private static void CreateMedal(Transform parent, Medal medal)
    {
        PrefabManager.Instantiate<SingleMedalWithMask>(display =>
        {
            display.name = $"{PREFIX_GAMEOBJECTS}{medal}";
            
            var offset = (int)medal - 1;
            display.transform.SetParent(parent);
            display.transform.localPosition = Vector3.right * 200f * offset;

            if (medal != Medal.Champion)
                return;

            // Don't question it :D - making that one bigger as the sprite doesn't match 100%
            display.transform.localScale = Vector3.one * 13.7f;
            display.transform.localPosition += new Vector3(0, 1, 0);
        });
    }
}