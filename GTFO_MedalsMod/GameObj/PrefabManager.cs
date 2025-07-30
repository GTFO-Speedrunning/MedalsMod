using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using CellMenu;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using MedalsMod.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Time = UnityEngine.Time;

namespace MedalsMod.GameObj;

// WARNING: This is kinda cursed and very much over-engineered lol
internal static class PrefabManager
{
    public static TMP_FontAsset Font { get; internal set; }
    
    private static readonly HashSet<string> _ourTypes = new();
    private static bool _isSettingUp;
    
    private static readonly Dictionary<Type, PrefabInfo> _medalPrefabInfos = new();

    private class PrefabInfo
    {
        public bool HasPrefab => Prefab != null;
        public bool IsReady { get; private set; }
        public GameObject Prefab { get; private set; }
        
        public event Action<PrefabInfo> OnReady;

        internal void Create(Type runtimeType, MethodInfo createMethod)
        {
            var completionAction = new Action<GameObject>((prefab) =>
            {
                Plugin.LogDebug($"Waiting for prefab {prefab.name} ({Time.frameCount})");
                CoroutineManager.StartCoroutine(AfterTwoFrames(() =>
                {
                    Plugin.LogDebug($"Prefab generated: {runtimeType.Name} -> {prefab.name} ({Time.frameCount})");
                    Prefab = prefab;
                    IsReady = true;
                    OnReady?.Invoke(this);
                }).WrapToIl2Cpp());
            });
            
            createMethod?.Invoke(null, [completionAction]);
        }
    }
    
    private static IEnumerator AfterTwoFrames(Action action)
    {
        yield return null;
        yield return null;
        action?.Invoke();
    }
    
    internal static void Setup()
    {
        if (_isSettingUp)
            return;

        _isSettingUp = true;

        CoroutineManager.StartCoroutine(AfterTwoFrames(CreateAllPrefabs).WrapToIl2Cpp());
    }

    internal static void Instantiate<T>(Action<T> onInstantiated, Medal medal = Medal.None) where T : IMedalPrefab
    {
        Instantiate(typeof(T), ActionWrapped, medal);
        return;

        void ActionWrapped(IMedalPrefab prefab)
        {
            onInstantiated?.Invoke((T)prefab);
        }
    }
    
    internal static void Instantiate(Type type, Action<IMedalPrefab> onInstantiated, Medal medal = Medal.None)
    {
        var action = new Action(() =>
        {
            if (!_medalPrefabInfos.TryGetValue(type, out var info) || !info.HasPrefab)
            {
                Plugin.L.LogError($"PrefabManager.Instantiate(): Could not find prefab for type '{type.Name}'");
                return;
            }
        
            var instance = Object.Instantiate(info.Prefab);

            instance.SetActive(true);

            var comps = instance.GetComponentsInChildren<MonoBehaviour>();

            foreach (var comp in comps)
            {
                var il2cppType = comp.GetIl2CppType();
                if (!_ourTypes.Contains(il2cppType.FullName))
                    continue;

                Plugin.LogDebug($"Found Comp: {il2cppType.FullName} on {comp.gameObject.name}");
                
                il2cppType.GetMethod(nameof(IMedalPrefab.Init))?.Invoke(comp, null);
            }
            
            var medalPrefabComp = instance.AddComponent(Il2CppType.From(type)).TryCast<MonoBehaviour>() as IMedalPrefab;
 
            medalPrefabComp!.Init();

            onInstantiated?.Invoke(medalPrefabComp);
        });

        if (!_medalPrefabInfos.TryGetValue(type, out var info))
        {
            _medalPrefabInfos[type] = info = new();
        }

        if (info.IsReady)
        {
            InvokeAction();
        }

        info.OnReady += InvokeAction;

        return;

        void InvokeAction(object _ = null)
        {
            try
            {
                action.Invoke();
            }
            catch (Exception e)
            {
                Plugin.L.LogError($"PrefabInstantiation action failed! (Type: {type.FullName}): {e.Message}\n{e}");
            }
        }
    }
    
    [MethodImpl(MethodImplOptions.NoOptimization | MethodImplOptions.NoInlining)]
    private static void CreateAllPrefabs()
    {
        GrabFont(MainMenuGuiLayer.Current.PageLoadout);
        
        Plugin.LogDebug("Creating all prefabs ...");
        var prefabRuntimeTypes = AccessTools.GetTypesFromAssembly(Assembly.GetExecutingAssembly()).Where(t => t.IsAssignableTo(typeof(IMedalPrefab)));

        foreach (var runtimeType in prefabRuntimeTypes)
        {
            if (runtimeType.IsInterface)
                continue;
            
            if (runtimeType.IsAssignableTo(typeof(MonoBehaviour)))
            {
                ClassInjector.RegisterTypeInIl2Cpp(runtimeType);
                _ourTypes.Add(runtimeType.FullName);
            }
            
            var createMethod = GetCreatMethod(runtimeType, runtimeType.FullName);
            
            if (!_medalPrefabInfos.TryGetValue(runtimeType, out var info))
            {
                _medalPrefabInfos[runtimeType] = info = new();
            }
            
            info.Create(runtimeType, createMethod);
        }
    }

    private static MethodInfo GetCreatMethod(Type type, string debugName)
    {
        while (true)
        {
            if (type == typeof(MonoBehaviour) || type == null)
            {
                Plugin.L.LogError($"Could not find 'Create' method for type '{debugName}'");
                return null;
            }

            var createMethod = type.GetMethod("Create", AccessTools.all);

            if (createMethod != null)
                return createMethod;
            
            type = type.BaseType;
        }
    }

    internal static void GrabFont(CM_PageLoadout pageLoadout)
    {
        try
        {
            var tmp = pageLoadout.m_discordButton.m_texts[0];

            Font = tmp.font;
        }
        catch (Exception ex)
        {
            Plugin.L.LogError($"Failed to get font and material! - {ex.GetType().Name}: {ex.Message}");
        }
    }

    public static void SetToGTFOFont(this TextMeshPro tmp)
    {
        // For whatever reason (IL2CPP Jank probably) renderer can be null
        // even though it should have been set in Awake() ...
        if (tmp.m_renderer == null)
            tmp.m_renderer = tmp.gameObject.GetComponent<MeshRenderer>();
        tmp.font = Font;
    }

    public static void SetUILayer(this GameObject go)
    {
        DefaultControls.SetLayerRecursively(go, LayerManager.LAYER_UI);
    }

    public static void DontDestroyAndSetHideFlags(this Object obj)
    {
        if (obj == null)
            return;
        
        Object.DontDestroyOnLoad(obj);
        obj.hideFlags = HideFlags.HideAndDontSave | HideFlags.DontUnloadUnusedAsset;
    }
}