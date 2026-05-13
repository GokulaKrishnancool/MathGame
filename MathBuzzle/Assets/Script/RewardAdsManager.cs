using System;
using UnityEngine;
using Unity.Services.LevelPlay;

public sealed class LevelPlayRewardedService : MonoBehaviour
{
    [Header("LevelPlay (Android)")]
    [SerializeField] private string androidAppKey = "251fc7cc5";
    [SerializeField] private string androidRewardedAdUnitId = "rtxwhv3fov2p8bhx";
    [SerializeField] private string placementName = null; // optional

    private LevelPlayRewardedAd _rewardedAd;
    private bool _initCalled;
    private bool _initSucceeded;

    public bool IsReady => _rewardedAd != null && _rewardedAd.IsAdReady();
    public bool IsInitialized => _initSucceeded;

    // MUST match MathGameUIController handlers
    public event Action<LevelPlayAdInfo, LevelPlayReward> Rewarded;
    public event Action<string> Failed;
    public event Action Closed;

    private bool CanUseAdsRuntime =>
        Application.platform == RuntimePlatform.Android && !Application.isEditor;

    private void OnEnable()
    {
        LevelPlay.OnInitSuccess += HandleInitSuccess;
        LevelPlay.OnInitFailed += HandleInitFailed;

        if (_initCalled) return;
        _initCalled = true;

        if (!CanUseAdsRuntime)
        {
            Debug.Log("[Ads] Disabled (Editor/Non-Android)");
            return;
        }

        if (string.IsNullOrWhiteSpace(androidAppKey) || androidAppKey.Contains("YOUR_"))
        {
            Failed?.Invoke("Android AppKey not set");
            return;
        }

        if (string.IsNullOrWhiteSpace(androidRewardedAdUnitId) || androidRewardedAdUnitId.Contains("YOUR_"))
        {
            Failed?.Invoke("Rewarded AdUnitId not set");
            return;
        }

        Debug.Log("[Ads] Init start");
        LevelPlay.Init(androidAppKey);
    }

    private void OnDisable()
    {
        LevelPlay.OnInitSuccess -= HandleInitSuccess;
        LevelPlay.OnInitFailed -= HandleInitFailed;
        UnregisterRewardedEvents();
    }

    private void HandleInitSuccess(LevelPlayConfiguration config)
    {
        _initSucceeded = true;
        Debug.Log("[Ads] Init success");

        if (_rewardedAd != null) return;

        _rewardedAd = new LevelPlayRewardedAd(androidRewardedAdUnitId);
        RegisterRewardedEvents();

        Debug.Log("[Ads] Rewarded created, loading...");
        _rewardedAd.LoadAd();
    }

    private void HandleInitFailed(LevelPlayInitError error)
    {
        _initSucceeded = false;
        string msg = error != null ? error.ToString() : "LevelPlay init failed";
        Debug.LogError("[Ads] Init failed: " + msg);
        Failed?.Invoke(msg);
    }

    private void RegisterRewardedEvents()
    {
        if (_rewardedAd == null) return;

        _rewardedAd.OnAdLoaded += OnAdLoaded;
        _rewardedAd.OnAdLoadFailed += OnAdLoadFailed;
        _rewardedAd.OnAdDisplayFailed += OnAdDisplayFailed;
        _rewardedAd.OnAdClosed += OnAdClosed;
        _rewardedAd.OnAdRewarded += OnAdRewarded;

        // optional
        _rewardedAd.OnAdDisplayed += OnAdDisplayed;
        _rewardedAd.OnAdClicked += OnAdClicked;
        _rewardedAd.OnAdInfoChanged += OnAdInfoChanged;
    }

    private void UnregisterRewardedEvents()
    {
        if (_rewardedAd == null) return;

        _rewardedAd.OnAdLoaded -= OnAdLoaded;
        _rewardedAd.OnAdLoadFailed -= OnAdLoadFailed;
        _rewardedAd.OnAdDisplayFailed -= OnAdDisplayFailed;
        _rewardedAd.OnAdClosed -= OnAdClosed;
        _rewardedAd.OnAdRewarded -= OnAdRewarded;

        _rewardedAd.OnAdDisplayed -= OnAdDisplayed;
        _rewardedAd.OnAdClicked -= OnAdClicked;
        _rewardedAd.OnAdInfoChanged -= OnAdInfoChanged;
    }

    public void Load()
    {
        if (!CanUseAdsRuntime) return;
        if (!_initSucceeded) { Debug.Log("[Ads] Load ignored (init not finished)"); return; }
        if (_rewardedAd == null) { Debug.Log("[Ads] Load ignored (rewarded null)"); return; }

        Debug.Log("[Ads] LoadAd()");
        _rewardedAd.LoadAd();
    }

    public void Show()
    {
        if (!CanUseAdsRuntime) { Failed?.Invoke("Ads only on Android device"); return; }
        if (!_initSucceeded) { Failed?.Invoke("Init not finished"); return; }
        if (_rewardedAd == null) { Failed?.Invoke("Rewarded not created"); return; }

        bool ready = _rewardedAd.IsAdReady();
        Debug.Log("[Ads] Show requested. Ready=" + ready);

        if (!ready)
        {
            // Your previous version silently returned; keep this message so you know what's happening.
            Failed?.Invoke("Rewarded not ready (still loading / no fill)");
            _rewardedAd.LoadAd();
            return;
        }

        Debug.Log("[Ads] ShowAd()");
        _rewardedAd.ShowAd(placementName);
    }

    // -------------------- Rewarded callbacks --------------------
    private void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log("[Ads] OnAdLoaded. Ready=" + (_rewardedAd != null && _rewardedAd.IsAdReady()));
    }

    private void OnAdLoadFailed(LevelPlayAdError error)
    {
        string msg = error != null ? error.ToString() : "Load failed";
        Debug.LogError("[Ads] OnAdLoadFailed: " + msg);
        Failed?.Invoke(msg);
    }

    private void OnAdDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("[Ads] OnAdDisplayed");
    }

    private void OnAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        string msg = error != null ? error.ToString() : "Display failed";
        Debug.LogError("[Ads] OnAdDisplayFailed: " + msg);
        Failed?.Invoke(msg);
        _rewardedAd?.LoadAd();
    }

    private void OnAdClicked(LevelPlayAdInfo adInfo) { }
    private void OnAdInfoChanged(LevelPlayAdInfo adInfo) { }

    private void OnAdClosed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("[Ads] OnAdClosed");
        Closed?.Invoke();
        _rewardedAd?.LoadAd();
    }

    private void OnAdRewarded(LevelPlayAdInfo adInfo, LevelPlayReward reward)
    {
        Debug.Log("[Ads] OnAdRewarded");
        Rewarded?.Invoke(adInfo, reward);
    }
}
