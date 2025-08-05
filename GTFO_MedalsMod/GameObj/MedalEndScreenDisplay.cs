using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using CellMenu;
using MedalsMod.Data;
using MedalsMod.GameObj.Prefabs;
using TMPro;
using UnityEngine;

namespace MedalsMod.GameObj;

internal sealed class MedalEndScreenDisplay
{
    private CM_PageExpeditionSuccess _pageSuccess;
    private SingleMedalTimeDisplay _pbDisplay;
    private MedalIconsHorizontal _medals;
    
    private GameObject _statusIconContainer;
    private TextMeshPro _statusTMP;
    
    public void Setup(CM_PageExpeditionSuccess pageSuccess)
    {
        _pageSuccess = pageSuccess;
        
        PrefabManager.Instantiate<MedalIconsHorizontal>(display =>
        {
            display.transform.SetParent(pageSuccess.m_movingContentHolder);
            display.transform.localPosition = new Vector3(-378f, 364f, 0);
            display.transform.localScale = Vector3.one;

            _medals = display;
            
            PrefabManager.Instantiate<SingleMedalTimeDisplay>(bestTimeDisplay =>
            {
                bestTimeDisplay.transform.SetParent(pageSuccess.m_movingContentHolder);
                bestTimeDisplay.transform.localPosition = new Vector3(-890f, 320f, 0f);
                bestTimeDisplay.transform.localScale = Vector3.one;
            
                bestTimeDisplay.transform.SetParent(_medals.transform, worldPositionStays: true);
                
                bestTimeDisplay.SetMedalIcon(Medal.Champion);
                bestTimeDisplay.SetMedalText("Champignon");
                bestTimeDisplay.SetTimeText("69:420");

                _pbDisplay = bestTimeDisplay;
            });
        });
        
        _statusIconContainer = new GameObject("StatusThingie");
        _statusIconContainer.transform.SetParent(pageSuccess.m_movingContentHolder);
        _statusIconContainer.transform.localPosition = new Vector3(-378f, 500f, 0);
        _statusIconContainer.transform.localScale = Vector3.one * 10;
        _statusIconContainer.AddComponent<RectTransform>().pivot = new Vector2(0.2f, 0.5f);
        _statusIconContainer.layer = LayerManager.LAYER_UI;
        
        _statusTMP = _statusIconContainer.AddComponent<TextMeshPro>();
        _statusTMP.SetToGTFOFont();
        _statusTMP.GetComponent<MeshRenderer>().sortingLayerName = Utils.SortingLayers.POPUP_SPRITE;
        _statusTMP.SetText("!");
    }
    
    private void PositionStatusIcon()
    {
        var baseOffsets = _pageSuccess.m_expeditionName.GetRenderedValues();

        _statusIconContainer.transform.localPosition = _pageSuccess.m_expeditionName.transform.localPosition;

        _statusIconContainer.transform.localPosition += new Vector3(baseOffsets.x + 50, -baseOffsets.y - 23, 0);
    }

    internal enum StatusIndicator
    {
        None,
        Waiting,
        SavedHostTime,
        SavedClientTime,
        Uploaded,
    }

    private Coroutine _statusIndicatorCoroutine;
    
    // TODO: This is a WIP / POC,
    // something that indicates if we successfully saved / uploaded to the server
    // Colors and/or design are not final I suppose
    internal void SetStatusIndicator(StatusIndicator state)
    {
        if (!_pageSuccess.m_isActive)
            return;

        var color = Color.white;
        switch (state)
        {
            case StatusIndicator.Waiting:
                color = Color.yellow;
                break;
            case StatusIndicator.SavedHostTime:
                color = Color.green;
                _statusTMP.SetText("H");
                break;
            case StatusIndicator.SavedClientTime:
                color = Color.cyan;
                _statusTMP.SetText("C");
                break;
            case StatusIndicator.Uploaded:
                color = Color.magenta;
                _statusTMP.SetText("U");
                break;
            default:
                break;
        }

        _statusTMP.color = color;

        if (_statusIndicatorCoroutine != null)
        {
            _pageSuccess.StopCoroutine(_statusIndicatorCoroutine);
            _statusIndicatorCoroutine = null;
        }

        if (state == StatusIndicator.Waiting)
        {
            _statusIndicatorCoroutine = _pageSuccess.StartCoroutine(Rotate(_statusTMP.gameObject).WrapToIl2Cpp());
        }
        else
        {
            _statusIndicatorCoroutine = CoroutineManager.BlinkIn(_statusIconContainer);
        }
    }

    private IEnumerator Rotate(GameObject go, float speed = 120)
    {
        var rotation = 0f;

        while (_pageSuccess.m_isActive)
        {
            rotation += UnityEngine.Time.deltaTime * speed;
            rotation %= 360;

            switch (rotation)
            {
                case < 120:
                    if (_statusTMP.text != "/")
                        _statusTMP.SetText("/");
                    break;
                case < 240:
                    if (_statusTMP.text != "-")
                        _statusTMP.SetText("-");
                    break;
                case < 360:
                    if (_statusTMP.text != "\\")
                        _statusTMP.SetText("\\");
                    break;
            }
            yield return null;
        }
    }

    internal const string R8E1_CUSTOM_END_SCREEN = "CM_PageExpeditionSuccess_Resources expended_CellUI 2";
    
    public void BlinkIn()
    {
        if (_medals == null)
            return;

        _medals.transform.SetParent(_pageSuccess.m_sectorIconAlign);

        Plugin.L.LogDebug($"Blinking in Page: {_pageSuccess.name}");

        if (_pageSuccess.name.StartsWith(R8E1_CUSTOM_END_SCREEN))
        {
            _medals.transform.localPosition -= new Vector3(0, 138, 0);
            _pbDisplay.transform.localPosition += new Vector3(0, 16, 0);
        }

        _medals.BlinkIn();
        CoroutineManager.StartCoroutine(BlinkInRoutine().WrapToIl2Cpp());
    }
    
    private IEnumerator BlinkInRoutine()
    {
        _pbDisplay.gameObject.SetActive(false);
        _statusIconContainer.SetActive(false);
        
        //SetStatusIndicator(StatusIndicator.Waiting);
        
        yield return new WaitForSeconds(5f);

        var pbMedal = Medal.None;
        var pbTime = StackedMedalDisplay.NO_TIME;
        if (TimeCollector.TryGetPreviousBest(out var medal, out var time))
        {
            pbMedal = medal;
            pbTime = time.ToString();
        }

        _pbDisplay.SetMedalIcon(pbMedal);
        _pbDisplay.SetMedalText(MedalsLocalization.Get(MedalsLocalization.Constants.KEY_BEST_TIME));
        _pbDisplay.SetTimeText(pbTime);
        
        CoroutineManager.BlinkIn(_pbDisplay.gameObject);
        //PositionStatusIcon();
        //CoroutineManager.BlinkIn(_statusIconContainer);
        
        yield return new WaitForSeconds(1f);

        // If we don't get the time from the master
        TimeCollector.TrySaveLocalTime();
        
        var session = TimeCollector.LastCompletedSession;

        if (time == null || session.FinalTime < time)
        {
            pbTime = session.FinalTime.ToString();
            pbMedal = TimeCollector.GetMedalForRun(session);

            _pbDisplay.SetMedalIcon(pbMedal);
            
            if (time != null)
            {
                var difference = time.TotalSeconds - session.FinalTime.TotalSeconds;
                _pbDisplay.SetMedalText($"<size=70%>(<color=green>-{difference}s</color>)</size> {MedalsLocalization.Get(MedalsLocalization.Constants.KEY_BEST_TIME)}");
            }
            else
            {
                _pbDisplay.SetMedalText($"{MedalsLocalization.Get(MedalsLocalization.Constants.KEY_BEST_TIME)}");
            }
            
            _pbDisplay.SetTimeText($"{pbTime}");
        
            CoroutineManager.BlinkIn(_pbDisplay.gameObject);
        }
    }
}