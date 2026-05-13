using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Services.LevelPlay;

[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public sealed class MathGameUIController : MonoBehaviour
{
    [Header("UI Document")]
    [SerializeField] private UIDocument doc;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip sfxClick;
    [SerializeField] private AudioClip sfxCorrect;
    [SerializeField] private AudioClip sfxWrong;
    [SerializeField] private AudioClip sfxReward;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.6f;

    [Header("Ads (LevelPlay)")]
    [SerializeField] private LevelPlayRewardedService rewarded;

    private VisualElement root;

    // Background
    private VisualElement bgParticles;

    // Screens
    private VisualElement homeScreen;
    private VisualElement gameScreen;

    // Progress + tip
    private VisualElement uiProgress;
    private Label floatTip;

    // Header
    private Label uiPoints;
    private Label uiTime;
    private Label timerIcon;
    private Button btnMute;
    private Button btnHome; // optional
    private Button btnExit; // optional
    private bool isMuted;

    // Home (records)
    private Label lblHighScore; // UXML: LblHighScore
    private Label lblHighLevel; // UXML: LblHighLevel
    private Label lblNewRecord; // UXML: LblNewRecord

    // Game top
    private Label uiLevel;
    private Label uiBestStreak;

    // Card
    private VisualElement mainCard;
    private VisualElement timerBar;
    private Label uiCategory;
    private Label uiQuestion;
    private Label uiInput;

    // Modal
    private VisualElement uiModal;
    private Label modalTitle;
    private Label modalQuestion;
    private Label modalUserAns;
    private Label modalCorrectAns;
    private Button revivePointsBtn;
    private Button reviveAdBtn;
    private Button restartBtn;

    // Level up
    private VisualElement levelUpModal;
    private Label levelUpLine;
    private Button btnContinue;

    // Keypad
    private readonly Button[] digitBtns = new Button[10];
    private Button btnClear;
    private Button btnGo;

    private string userInput = "";
    private IVisualElementScheduledItem timerItem;

    // Particles (background)
    private struct Particle
    {
        public Label l;
        public float x, y;
        public float v;
        public float o;
        public float r;
        public float rv;
    }

    private readonly List<Particle> particles = new(64);
    private readonly string[] symbols = { "+", "-", "×", "÷", "?", "=", "√", "π", "Σ" };
    private System.Random rng;
    private IVisualElementScheduledItem particleItem;
    private double particleLast;

    private const string Hidden = "hidden";
    private const string MutedClass = "muted";
    private const string ShowClass = "show";
    private const string BumpClass = "bump";
    private const string Success = "success";
    private const string Warning = "warning";
    private const string Error = "error";

    // New-record animation classes (USS)
    private const string RecordShowClass = "show";
    private const string RecordExplodeClass = "explode";
    private const string RecordGlowClass = "glow";

    // History keys
    private const string HistKey = "mp_hist";
    private const int HistMax = 10;

    // Record keys
    private const string BestScoreKey = "mp_bestScore";         // all-time best points
    private const string BestLevelKey = "mp_bestLevel";         // all-time max level reached
    private const string SeenBestScoreKey = "mp_seenBestScore"; // used to play FX once
    private const string SeenBestLevelKey = "mp_seenBestLevel"; // used to play FX once

    // Logic
    private MathGameLogic logic;

    // Ads UI safety
    private bool adShowInProgress;
    private IVisualElementScheduledItem adPollItem;
    private float nextAdLoadTime;
    private const float AdRetryDelay = 2.0f;

    // Track max level reached in current run (important because wrong answer can reset level to 1)
    private int runMaxLevel = 1;

    private void Awake()
    {
        if (!doc) doc = GetComponent<UIDocument>();
        root = doc.rootVisualElement;

        rng = new System.Random(99);
        logic = new MathGameLogic(seed: 99);

        QueryUI();
        WireUI();

        HookRewarded();
        EnsureAudio();

        BuildParticles(60);
        StartParticles();

        logic.LoadPrefs();
        EnsureRecordKeysExist();

        ShowHome();
        RefreshHomeRecordsUI();
        HideNewRecordBanner(immediate: true);
        RefreshStaticUI();

        runMaxLevel = logic.Level;
    }

    private void OnDisable()
    {
        timerItem?.Pause();
        particleItem?.Pause();
        adPollItem?.Pause();
        UnhookLogicEvents();
        UnhookRewarded();

        // Safety: flush any pending prefs
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    // Android: quit is not guaranteed; save on pause/focus. [web:55][web:63]
    private void OnApplicationPause(bool pause)
    {
        if (pause) PlayerPrefs.Save();
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus) PlayerPrefs.Save();
    }

    // -------------------- Rewarded Hookup --------------------
    private void HookRewarded()
    {
        if (rewarded == null) return;

        rewarded.Rewarded += OnRewardedAdRewarded;
        rewarded.Failed += OnRewardedAdFailed;
        rewarded.Closed += OnRewardedAdClosed;
        rewarded.Load();
    }

    private void UnhookRewarded()
    {
        if (rewarded == null) return;

        rewarded.Rewarded -= OnRewardedAdRewarded;
        rewarded.Failed -= OnRewardedAdFailed;
        rewarded.Closed -= OnRewardedAdClosed;
    }

    private void OnRewardedAdRewarded(LevelPlayAdInfo adInfo, LevelPlayReward reward)
    {
        adShowInProgress = false;

        const int amount = 100;
        logic.GrantAdReward(amount);

        PlaySfx(sfxReward);
        HideVE(uiModal);

        logic.ContinueAfterLevelUp();
        StartTimer();

        ShowTip($"+{amount} PTS");
        RefreshStaticUI();
        RefreshAdButtonState();
        RefreshHomeRecordsUI();

        PlayerPrefs.Save();
    }

    private void OnRewardedAdFailed(string msg)
    {
        adShowInProgress = false;
        nextAdLoadTime = Time.unscaledTime + AdRetryDelay;

        if (reviveAdBtn != null)
        {
            reviveAdBtn.SetEnabled(true);
            reviveAdBtn.style.opacity = 0.7f;
        }

        ShowTip("AD NOT AVAILABLE");
    }

    private void OnRewardedAdClosed()
    {
        adShowInProgress = false;
        nextAdLoadTime = Time.unscaledTime + 0.25f;
        RefreshAdButtonState();
    }

    // -------------------- UI Query/Wire --------------------
    private void QueryUI()
    {
        bgParticles = root.Q<VisualElement>("BgParticles");

        homeScreen = root.Q<VisualElement>("HomeScreen");
        gameScreen = root.Q<VisualElement>("GameScreen");

        uiProgress = root.Q<VisualElement>("UiProgress");
        floatTip = root.Q<Label>("FloatTip");

        uiPoints = root.Q<Label>("UiPoints");
        uiTime = root.Q<Label>("UiTime");
        timerIcon = root.Q<Label>("TimerIcon");

        btnMute = root.Q<Button>("BtnMute");
        btnHome = root.Q<Button>("BtnHome");
        btnExit = root.Q<Button>("BtnExit");

        // Records (UXML)
        lblHighScore = root.Q<Label>("LblHighScore");
        lblHighLevel = root.Q<Label>("LblHighLevel");
        lblNewRecord = root.Q<Label>("LblNewRecord");

        uiLevel = root.Q<Label>("UiLevel");
        uiBestStreak = root.Q<Label>("UiBestStreak");

        mainCard = root.Q<VisualElement>("MainCard");
        timerBar = root.Q<VisualElement>("TimerBar");
        uiCategory = root.Q<Label>("UiCategory");
        uiQuestion = root.Q<Label>("UiQuestion");
        uiInput = root.Q<Label>("UiInput");

        uiModal = root.Q<VisualElement>("UiModal");
        modalTitle = root.Q<Label>("ModalTitle");
        modalQuestion = root.Q<Label>("ModalQuestion");
        modalUserAns = root.Q<Label>("ModalUserAns");
        modalCorrectAns = root.Q<Label>("ModalCorrectAns");

        revivePointsBtn = root.Q<Button>("RevivePointsBtn");
        reviveAdBtn = root.Q<Button>("ReviveAdBtn");
        restartBtn = root.Q<Button>("RestartBtn");

        levelUpModal = root.Q<VisualElement>("LevelUpModal");
        levelUpLine = root.Q<Label>("LevelUpLine");
        btnContinue = root.Q<Button>("BtnContinue");

        btnClear = root.Q<Button>("BClear");
        btnGo = root.Q<Button>("BGo");

        for (int i = 0; i <= 9; i++)
            digitBtns[i] = root.Q<Button>("B" + i);
    }

    private void WireUI()
    {
        var startBtn = root.Q<Button>("BtnStartMission");
        if (startBtn != null) startBtn.clicked += StartGameNew;

        if (btnMute != null) btnMute.clicked += ToggleMute;
        if (btnHome != null) btnHome.clicked += GoHome;
        if (btnExit != null) btnExit.clicked += ExitGame;

        for (int i = 0; i <= 9; i++)
        {
            int d = i;
            if (digitBtns[i] != null) digitBtns[i].clicked += () => PressDigit(d);
        }

        if (btnClear != null) btnClear.clicked += ClearInput;
        if (btnGo != null) btnGo.clicked += SubmitAnswer;

        if (revivePointsBtn != null) revivePointsBtn.clicked += ReviveWithPoints;
        if (reviveAdBtn != null) reviveAdBtn.clicked += ReviveWithAd;

        if (restartBtn != null) restartBtn.clicked += RestartFromLevel1;
        if (btnContinue != null) btnContinue.clicked += CloseLevelUp;

        HookLogicEvents();
    }

    private void HookLogicEvents()
    {
        logic.StateChanged += RefreshStaticUI;
        logic.ProblemChanged += OnProblemChanged;
        logic.TimeRatioChanged += OnTimeRatioChanged;
        logic.LevelUp += OnLevelUp;
        logic.GameEnded += OnGameEnded;
    }

    private void UnhookLogicEvents()
    {
        if (logic == null) return;

        logic.StateChanged -= RefreshStaticUI;
        logic.ProblemChanged -= OnProblemChanged;
        logic.TimeRatioChanged -= OnTimeRatioChanged;
        logic.LevelUp -= OnLevelUp;
        logic.GameEnded -= OnGameEnded;
    }

    // -------------------- Records + History --------------------
    private void EnsureRecordKeysExist()
    {
        if (!PlayerPrefs.HasKey(BestScoreKey)) PlayerPrefs.SetInt(BestScoreKey, 0);
        if (!PlayerPrefs.HasKey(BestLevelKey)) PlayerPrefs.SetInt(BestLevelKey, 1);

        // Initialize seen values so old records do not “explode” at first launch
        if (!PlayerPrefs.HasKey(SeenBestScoreKey))
            PlayerPrefs.SetInt(SeenBestScoreKey, PlayerPrefs.GetInt(BestScoreKey, 0));

        if (!PlayerPrefs.HasKey(SeenBestLevelKey))
            PlayerPrefs.SetInt(SeenBestLevelKey, PlayerPrefs.GetInt(BestLevelKey, 1));

        PlayerPrefs.Save();
    }

    private void RefreshHomeRecordsUI()
    {
        if (lblHighScore != null)
            lblHighScore.text = PlayerPrefs.GetInt(BestScoreKey, 0).ToString();

        if (lblHighLevel != null)
            lblHighLevel.text = PlayerPrefs.GetInt(BestLevelKey, 1).ToString();
    }

    private void SaveRunToHistory(string reasonText)
    {
        string old = PlayerPrefs.GetString(HistKey, "");
        var lines = new List<string>(old.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries));

        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | Lv {runMaxLevel} | Streak {logic.Streak} | Pts {logic.Points} | {reasonText}";
        lines.Insert(0, line);

        if (lines.Count > HistMax)
            lines.RemoveRange(HistMax, lines.Count - HistMax);

        PlayerPrefs.SetString(HistKey, string.Join("\n", lines));
        PlayerPrefs.Save();
    }

    private static bool ShouldPlayNewRecordOnce(string seenKey, int newValue)
    {
        int seen = PlayerPrefs.GetInt(seenKey, int.MinValue);
        return newValue > seen;
    }

    private static void MarkNewRecordSeen(string seenKey, int value)
    {
        PlayerPrefs.SetInt(seenKey, value);
        PlayerPrefs.Save();
    }

    private void ShowNewRecordExplosion(string text)
    {
        if (lblNewRecord == null) return;

        lblNewRecord.text = text;

        lblNewRecord.RemoveFromClassList(Hidden);

        lblNewRecord.RemoveFromClassList(RecordExplodeClass);
        lblNewRecord.RemoveFromClassList(RecordGlowClass);
        lblNewRecord.RemoveFromClassList(RecordShowClass);

        lblNewRecord.schedule.Execute(() =>
        {
            lblNewRecord.AddToClassList(RecordShowClass);
            lblNewRecord.AddToClassList(RecordGlowClass);

            lblNewRecord.schedule.Execute(() =>
            {
                lblNewRecord.AddToClassList(RecordExplodeClass);

                lblNewRecord.schedule.Execute(() =>
                {
                    lblNewRecord.RemoveFromClassList(RecordExplodeClass);
                }).StartingIn(120);

            }).StartingIn(40);
        });
    }

    private void HideNewRecordBanner(bool immediate)
    {
        if (lblNewRecord == null) return;

        lblNewRecord.RemoveFromClassList(RecordExplodeClass);
        lblNewRecord.RemoveFromClassList(RecordGlowClass);
        lblNewRecord.RemoveFromClassList(RecordShowClass);

        if (immediate)
        {
            lblNewRecord.AddToClassList(Hidden);
            return;
        }

        lblNewRecord.schedule.Execute(() => lblNewRecord.AddToClassList(Hidden)).StartingIn(300);
    }

    // -------------------- Ads Button Logic --------------------
    private void StartAdPollingWhileModalOpen()
    {
        adPollItem?.Pause();
        adPollItem = root.schedule.Execute(() =>
        {
            if (uiModal == null) return;
            if (uiModal.ClassListContains(Hidden))
            {
                adPollItem?.Pause();
                return;
            }

            RefreshAdButtonState();
        }).Every(400);
    }

    private void RefreshAdButtonState()
    {
        if (reviveAdBtn == null) return;

        if (adShowInProgress)
        {
            reviveAdBtn.SetEnabled(false);
            reviveAdBtn.style.opacity = 0.4f;
            return;
        }

        reviveAdBtn.SetEnabled(true);

        if (rewarded == null)
        {
            reviveAdBtn.style.opacity = 1f;
            return;
        }

        bool ready = rewarded.IsReady;
        reviveAdBtn.style.opacity = ready ? 1f : 0.7f;

        if (!ready && Time.unscaledTime >= nextAdLoadTime)
        {
            nextAdLoadTime = Time.unscaledTime + AdRetryDelay;
            rewarded.Load();
        }
    }

    // -------------------- UI Flow --------------------
    private void ShowHome()
    {
        ShowVE(homeScreen);
        HideVE(gameScreen);
        HideVE(uiModal);
        HideVE(levelUpModal);
    }

    private void GoHome()
    {
        PlaySfx(sfxClick);
        timerItem?.Pause();

        HideVE(uiModal);
        HideVE(levelUpModal);

        ShowHome();
        RefreshHomeRecordsUI();
        HideNewRecordBanner(immediate: false);
        RefreshStaticUI();

        PlayerPrefs.Save();
    }

    private void ExitGame()
    {
        PlaySfx(sfxClick);
        PlayerPrefs.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void StartGameNew() => StartFromLevel1();

    private void StartFromLevel1()
    {
        HideVE(uiModal);
        HideVE(levelUpModal);
        HideVE(homeScreen);
        ShowVE(gameScreen);

        userInput = "";
        if (uiInput != null) uiInput.text = "";

        HideNewRecordBanner(immediate: true);

        logic.ResetRunToLevel1();
        runMaxLevel = logic.Level;

        StartTimer();
        RefreshStaticUI();
        PlaySfx(sfxClick);
    }

    private void RestartFromLevel1()
    {
        PlaySfx(sfxClick);
        HideVE(uiModal);
        StartFromLevel1();
    }

    private void StartTimer()
    {
        timerItem?.Pause();
        timerItem = root.schedule.Execute(() =>
        {
            logic.TickOneSecond();
            if (uiTime != null) uiTime.text = logic.TimeLeft.ToString();

            if (timerIcon != null)
            {
                timerIcon.AddToClassList("tick");
                timerIcon.schedule.Execute(() => timerIcon.RemoveFromClassList("tick")).StartingIn(100);
            }
        }).Every(1000);
    }

    private void OnProblemChanged(MathGameLogic.Problem p)
    {
        userInput = "";
        if (uiInput != null) uiInput.text = "";
        if (uiCategory != null) uiCategory.text = p.Category;
        if (uiQuestion != null) uiQuestion.text = p.QuestionText;
        if (uiLevel != null) uiLevel.text = logic.Level.ToString();

        if (timerBar != null)
            timerBar.style.width = new Length(100f, LengthUnit.Percent);

        ApplyTimerClasses(1f);
    }

    private void OnTimeRatioChanged(float ratio01)
    {
        if (timerBar != null)
            timerBar.style.width = new Length(Mathf.Clamp01(ratio01) * 100f, LengthUnit.Percent);

        ApplyTimerClasses(ratio01);
    }

    private void ApplyTimerClasses(float ratio)
    {
        if (uiTime == null || timerIcon == null || timerBar == null) return;

        uiTime.RemoveFromClassList(Success);
        uiTime.RemoveFromClassList(Warning);
        uiTime.RemoveFromClassList(Error);

        timerIcon.RemoveFromClassList(Success);
        timerIcon.RemoveFromClassList(Warning);
        timerIcon.RemoveFromClassList(Error);

        timerBar.RemoveFromClassList(Success);
        timerBar.RemoveFromClassList(Warning);
        timerBar.RemoveFromClassList(Error);

        if (ratio < 0.3f)
        {
            uiTime.AddToClassList(Error);
            timerIcon.AddToClassList(Error);
            timerBar.AddToClassList(Error);
        }
        else if (ratio < 0.6f)
        {
            uiTime.AddToClassList(Warning);
            timerIcon.AddToClassList(Warning);
            timerBar.AddToClassList(Warning);
        }
        else
        {
            uiTime.AddToClassList(Success);
            timerIcon.AddToClassList(Success);
            timerBar.AddToClassList(Success);
        }
    }

    private void PressDigit(int d)
    {
        PlaySfx(sfxClick);
        if (userInput.Length >= 5) return;

        userInput += d.ToString();
        if (uiInput != null) uiInput.text = userInput;

        if (uiInput != null)
        {
            uiInput.style.scale = new Scale(new Vector3(1.1f, 1.1f, 1f));
            uiInput.schedule.Execute(() => uiInput.style.scale = new StyleScale(StyleKeyword.Null)).StartingIn(60);
        }
    }

    private void ClearInput()
    {
        PlaySfx(sfxClick);
        userInput = "";
        if (uiInput != null) uiInput.text = "";
    }

    private void SubmitAnswer()
    {
        PlaySfx(sfxClick);
        if (string.IsNullOrEmpty(userInput)) return;

        bool ok = logic.SubmitAnswer(userInput);

        if (ok)
        {
            PlaySfx(sfxCorrect);
            BumpOnce(uiPoints);
            ShowTip("+5 PTS");
        }
        else
        {
            PlaySfx(sfxWrong);
            Shake(mainCard, 0.4f, 10f);
        }

        runMaxLevel = Mathf.Max(runMaxLevel, logic.Level);
        RefreshStaticUI();

        // Save will happen on pause or on game end (avoid saving every click).
    }

    private void OnLevelUp()
    {
        timerItem?.Pause();

        runMaxLevel = Mathf.Max(runMaxLevel, logic.Level);

        if (levelUpLine != null)
            levelUpLine.text = $"CONGRATS! REACHED LEVEL {logic.Level}";

        ShowVE(levelUpModal);
    }

    private void CloseLevelUp()
    {
        PlaySfx(sfxClick);
        HideVE(levelUpModal);
        logic.ContinueAfterLevelUp();
        StartTimer();
    }

    private void OnGameEnded(MathGameLogic.EndReason reason)
    {
        timerItem?.Pause();

        int bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        int bestLevel = PlayerPrefs.GetInt(BestLevelKey, 1);

        bool newBestScore = logic.Points > bestScore;
        bool newBestLevel = runMaxLevel > bestLevel;

        if (newBestScore) PlayerPrefs.SetInt(BestScoreKey, logic.Points);
        if (newBestLevel) PlayerPrefs.SetInt(BestLevelKey, runMaxLevel);
        if (newBestScore || newBestLevel) PlayerPrefs.Save();

        RefreshHomeRecordsUI();

        // Explosion only one time per new record value
        bool playScoreFx = newBestScore && ShouldPlayNewRecordOnce(SeenBestScoreKey, logic.Points);
        bool playLevelFx = newBestLevel && ShouldPlayNewRecordOnce(SeenBestLevelKey, runMaxLevel);

        if (playScoreFx && playLevelFx)
        {
            ShowNewRecordExplosion("NEW RECORDS!");
            MarkNewRecordSeen(SeenBestScoreKey, logic.Points);
            MarkNewRecordSeen(SeenBestLevelKey, runMaxLevel);
        }
        else if (playScoreFx)
        {
            ShowNewRecordExplosion("NEW HIGH SCORE!");
            MarkNewRecordSeen(SeenBestScoreKey, logic.Points);
        }
        else if (playLevelFx)
        {
            ShowNewRecordExplosion("NEW MAX LEVEL!");
            MarkNewRecordSeen(SeenBestLevelKey, runMaxLevel);
        }
        else
        {
            HideNewRecordBanner(immediate: false);
        }

        string reasonText = reason == MathGameLogic.EndReason.TimeUp ? "TIME'S UP!" : "WRONG ANSWER";

        // NEW: Save history line so it is available after app restart.
        SaveRunToHistory(reasonText);

        if (modalTitle != null) modalTitle.text = reasonText;

        var p = logic.CurrentProblem;
        if (modalQuestion != null) modalQuestion.text = p.QuestionText;
        if (modalUserAns != null) modalUserAns.text = string.IsNullOrEmpty(userInput) ? "None" : userInput;
        if (modalCorrectAns != null) modalCorrectAns.text = p.Answer.ToString();

        ShowVE(uiModal);

        const int reviveCost = 200;
        if (revivePointsBtn != null)
        {
            bool can = logic.CanReviveWithPoints(reviveCost);
            revivePointsBtn.SetEnabled(can);
            revivePointsBtn.style.opacity = can ? 1f : 0.4f;
        }

        adShowInProgress = false;
        nextAdLoadTime = Time.unscaledTime;
        RefreshAdButtonState();
        StartAdPollingWhileModalOpen();

        PlayerPrefs.Save();
    }

    private void ReviveWithPoints()
    {
        PlaySfx(sfxClick);

        const int reviveCost = 200;
        if (!logic.CanReviveWithPoints(reviveCost))
        {
            ShowTip("NEED MORE POINTS!");
            return;
        }

        logic.ReviveWithPoints(reviveCost);

        PlaySfx(sfxReward);
        HideVE(uiModal);

        StartTimer();
        RefreshStaticUI();
        RefreshHomeRecordsUI();

        PlayerPrefs.Save();
    }

    private void ReviveWithAd()
    {
        PlaySfx(sfxClick);

        if (rewarded == null)
        {
            ShowTip("ADS NOT SET");
            return;
        }

        if (!rewarded.IsReady)
        {
            ShowTip("AD LOADING...");
            RefreshAdButtonState();
            return;
        }

        adShowInProgress = true;
        RefreshAdButtonState();
        rewarded.Show();
    }

    private void RefreshStaticUI()
    {
        if (uiPoints != null) uiPoints.text = logic.Points.ToString();
        if (uiBestStreak != null) uiBestStreak.text = logic.BestStreak.ToString();
        if (uiLevel != null) uiLevel.text = logic.Level.ToString();

        float p01 = logic.Target <= 0 ? 0f : (float)logic.SolveCount / logic.Target;
        if (uiProgress != null)
            uiProgress.style.width = new Length(Mathf.Clamp01(p01) * 100f, LengthUnit.Percent);

        if (uiTime != null)
            uiTime.text = logic.TimeLeft.ToString();
    }

    // -------------------- Audio --------------------
    private void EnsureAudio()
    {
        if (!sfxSource) sfxSource = gameObject.AddComponent<AudioSource>();
        if (!musicSource) musicSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        sfxSource.loop = false;

        musicSource.loop = true;
        musicSource.playOnAwake = false;

        ApplyMuteStateToAudio();

        if (!isMuted && musicSource.clip != null && !musicSource.isPlaying)
            musicSource.Play();
    }

    private void ApplyMuteStateToAudio()
    {
        if (sfxSource) sfxSource.mute = isMuted;
        if (musicSource) musicSource.mute = isMuted;
        if (musicSource) musicSource.volume = musicVolume;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (isMuted || clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    private void ToggleMute()
    {
        if (!isMuted) PlaySfx(sfxClick);

        isMuted = !isMuted;

        if (btnMute != null)
        {
            if (isMuted) btnMute.AddToClassList(MutedClass);
            else btnMute.RemoveFromClassList(MutedClass);
            btnMute.text = isMuted ? "🔇" : "🔊";
        }

        ApplyMuteStateToAudio();

        PlayerPrefs.Save();
    }

    // -------------------- Particles --------------------
    private void BuildParticles(int count)
    {
        if (bgParticles == null) return;

        bgParticles.Clear();
        particles.Clear();

        count = Mathf.Clamp(count, 0, 80);

        for (int i = 0; i < count; i++)
        {
            var lbl = new Label(symbols[rng.Next(symbols.Length)]);
            lbl.style.position = Position.Absolute;
            lbl.style.unityFontStyleAndWeight = FontStyle.Bold;
            lbl.style.fontSize = Mathf.Lerp(18f, 28f, (float)rng.NextDouble());
            lbl.style.color = new Color(0.00f, 0.95f, 1.00f, 1f);

            bgParticles.Add(lbl);

            particles.Add(new Particle
            {
                l = lbl,
                x = (float)rng.NextDouble() * 1080f,
                y = (float)rng.NextDouble() * 1920f,
                v = Mathf.Lerp(18f, 55f, (float)rng.NextDouble()),
                o = Mathf.Lerp(0.08f, 0.28f, (float)rng.NextDouble()),
                r = (float)rng.NextDouble() * 360f,
                rv = -25f + (float)rng.NextDouble() * 50f
            });
        }
    }

    private void StartParticles()
    {
        if (bgParticles == null) return;

        particleItem?.Pause();
        particleLast = Time.realtimeSinceStartupAsDouble;

        particleItem = bgParticles.schedule.Execute(() =>
        {
            if (bgParticles.panel == null) return;

            var size = bgParticles.worldBound.size;
            float w = Mathf.Max(1f, size.x);
            float h = Mathf.Max(1f, size.y);

            double now = Time.realtimeSinceStartupAsDouble;
            float dt = (float)(now - particleLast);
            particleLast = now;

            for (int i = 0; i < particles.Count; i++)
            {
                var pa = particles[i];
                pa.y -= pa.v * dt;
                pa.r += pa.rv * dt;

                if (pa.y < -60f)
                {
                    pa.y = h + 60f;
                    pa.x = UnityEngine.Random.Range(0f, w);
                    pa.l.text = symbols[rng.Next(symbols.Length)];
                }

                pa.l.style.left = pa.x;
                pa.l.style.top = pa.y;
                pa.l.style.opacity = pa.o;
                pa.l.style.rotate = new Rotate(new Angle(pa.r, AngleUnit.Degree));

                particles[i] = pa;
            }
        }).Every(16);
    }

    // -------------------- Helpers --------------------
    private void BumpOnce(VisualElement ve)
    {
        if (ve == null) return;
        ve.AddToClassList(BumpClass);
        ve.schedule.Execute(() => ve.RemoveFromClassList(BumpClass)).StartingIn(200);
    }

    private IVisualElementScheduledItem tipHideItem;

    private void ShowTip(string txt)
    {
        if (floatTip == null) return;

        floatTip.text = txt;
        floatTip.AddToClassList(ShowClass);

        tipHideItem?.Pause();
        tipHideItem = floatTip.schedule.Execute(() =>
        {
            floatTip.RemoveFromClassList(ShowClass);
        }).StartingIn(1500);
    }

    private void Shake(VisualElement ve, float durationSec, float amp)
    {
        if (ve == null) return;

        float start = Time.realtimeSinceStartup;
        ve.schedule.Execute(() =>
        {
            float t = Time.realtimeSinceStartup - start;

            if (t >= durationSec)
            {
                ve.style.translate = new Translate(0, 0, 0);
                return;
            }

            float x = Mathf.Sin(t * 50f) * amp;
            ve.style.translate = new Translate(x, 0, 0);
        }).Every(16).Until(() => (Time.realtimeSinceStartup - start) >= durationSec);
    }

    private static void ShowVE(VisualElement ve)
    {
        if (ve != null) ve.RemoveFromClassList(Hidden);
    }

    private static void HideVE(VisualElement ve)
    {
        if (ve != null) ve.AddToClassList(Hidden);
    }
}
