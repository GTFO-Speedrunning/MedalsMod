using System;
using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime.Attributes;
using MedalsMod.Data;
using UnityEngine;

namespace MedalsMod.GameObj.Prefabs;

internal sealed class SingleMedalWithMask : MonoBehaviour, IMedalPrefab
{
    private const string GO_NAME_SPRITE_RENDERER = "MedalRenderer";
    
    private SpriteMask _spriteMask;
    private SpriteRenderer _spriteRenderer;
    private Medal _medal;
    private Coroutine _coroutine;

    public void Init()
    {
        _spriteMask = gameObject.GetComponent<SpriteMask>();

        _spriteRenderer = gameObject.GetComponentInChildren<SpriteRenderer>();
        
        _spriteMask.alphaCutoff = 0;
    }

    public void Setup(Medal medal)
    {
        _medal = medal;
        _spriteRenderer.sprite = MedalImages.GetSpriteFromMedal(medal);
    }
    
    public void Reset()
    {
        _spriteMask.alphaCutoff = 0f;
        gameObject.SetActive(false);
    }

    public void Reveal()
    {
        if (_coroutine != null)
            CoroutineManager.StopCoroutine(_coroutine);
        
        gameObject.SetActive(true);
        
        // using `CoroutineManager` here so the sound player gets recycled even if this behaviour gets disabled
        // (e.g. when returning to lobby early)
        _coroutine = CoroutineManager.StartCoroutine(RevealMedal().WrapToIl2Cpp());
    }
    
    private static IEnumerator FadeIn(SpriteMask mask, float speed = 0.4f)
    {
        var value = 0f;
        while (value < 1f)
        {
            value += UnityEngine.Time.deltaTime * speed;
            mask.alphaCutoff = EaseOutCirc(value);
            yield return null;
        }
    }
    
    // easings.net
    private static float EaseOutCirc(float x)
    {
        return Mathf.Sqrt(1 - Mathf.Pow(x - 1, 2));
    }

    private IEnumerator RevealMedal()
    {
        if (_medal == Medal.None)
            yield break;
        
        var soundPlayer = new CellSoundPlayer();

        soundPlayer.Post($"Play{_medal}", isGlobal: true);
        
        yield return FadeIn(_spriteMask);

        // Let sound play out
        yield return new WaitForSeconds(5f);
        
        soundPlayer.Recycle();

        _coroutine = null;
    }

    [HideFromIl2Cpp]
    public static void Create(Action<GameObject> onCompleted)
    {
        var mainGO = new GameObject("MedalHolder");
        
        mainGO.AddComponent<RectTransform>();
        mainGO.transform.SetParent(null);
        mainGO.transform.localPosition = Vector3.zero;
        mainGO.transform.localScale = Vector3.one * 13.2f;

        var spriteMask = mainGO.AddComponent<SpriteMask>();
        spriteMask.sprite = MedalImages.Mask;
        spriteMask.alphaCutoff = 0;
        
        var spriteGO = new GameObject(GO_NAME_SPRITE_RENDERER);
        spriteGO.AddComponent<RectTransform>();
        spriteGO.transform.SetParent(mainGO.transform);
        spriteGO.transform.localPosition = Vector3.zero;
        spriteGO.transform.localScale = Vector3.one;
        var spriteRenderer = spriteGO.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = MedalImages.GetSpriteFromMedal(Medal.Champion);
        spriteRenderer.sortingLayerName = Utils.SortingLayers.POPUP_SPRITE;
        spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        
        mainGO.SetActive(false);
        
        mainGO.SetUILayer();
        mainGO.DontDestroyAndSetHideFlags();

        onCompleted?.Invoke(mainGO);
    }
}