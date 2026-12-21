using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.EventSystems;
using Spine.Unity;

public class UIManager : MonoBehaviour
{
    [System.Serializable]
    private sealed class UltraWheelPayoutIcon
    {
        public GameObject icon;
        public TMP_Text wedgeValueText;
    }

    [System.Serializable]
    private sealed class ScatterPaytableWheel
    {
        public TMP_Text[] segments;
    }

    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private JSFunctCalls jsFunctCalls;

    [Header("Loading & Intro")]
    [SerializeField] private GameObject gameScreen;
    [SerializeField] private GameObject gameLogoObject;



    [Header("Bet Controls")]
    [SerializeField] private TMP_Text betAmountText;
    [SerializeField] private Button betPlusButton;
    [SerializeField] private Button betMinusButton;
    [Header("Bet Controls - Portrait")]
    [SerializeField] private TMP_Text betAmountTextPortrait;
    [SerializeField] private Button betPlusButtonPortrait;
    [SerializeField] private Button betMinusButtonPortrait;

    [Header("Balance & Win")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text winAmountText;
    [SerializeField] private GameObject winTextObject;
    [SerializeField] private GameObject goodLuckObject;
    [Header("Balance & Win - Portrait")]
    [SerializeField] private TMP_Text balanceTextPortrait;
    [SerializeField] private TMP_Text winAmountTextPortrait;
    [SerializeField] private GameObject winTextObjectPortrait;
    [SerializeField] private GameObject goodLuckObjectPortrait;

    [Header("Ultra Wheel Controls")]
    [SerializeField] private Button wheelSpinButton;
    [SerializeField] private Button wheelSpinButtonPortrait;
    [SerializeField] private Button uwpTakeButton;
    [SerializeField] private Button uwpTakeButtonPortrait;

    [Header("Ultra Wheel Intro Title")]
    [SerializeField] private RectTransform ultraWheelIntroTitle;
    [SerializeField] private SkeletonGraphic ultraWheelIntroBats;
    [SerializeField, Min(0f), Tooltip("Seconds for the bats to travel from below the screen to above it. The reels switch as the bats cross the center.")]
    private float ultraWheelBatSweepDuration = 1.5f;
    [SerializeField, Min(0f), Tooltip("Seconds for the Ultra Wheel title to grow over the base reels.")]
    private float ultraWheelTitleGrowDuration = 0.3f;
    [SerializeField, Min(0f), Tooltip("Seconds to hold the fully grown title when the bat animation is unavailable.")]
    private float ultraWheelTitleHoldDuration = 0.5f;
    [SerializeField, Min(0f), Tooltip("Seconds for the title to shrink over the mini reels before Part 1 opens.")]
    private float ultraWheelTitleShrinkDuration = 0.3f;

    private Sequence ultraWheelTitleSequence;
    private Vector3 ultraWheelTitleHomeScale;
    private Vector2 ultraWheelBatsHomePosition;

    [Header("Ultra Wheel Mini Reels")]
    [SerializeField] private CanvasGroup ultraBaseReels;
    [SerializeField] private GameObject ultraWheelPopupContent;
    [SerializeField] private GameObject ultraMiniReelPrompt;
    [SerializeField] private UltraWheelMiniReelView ultraMiniReelView;
    [SerializeField] private RectTransform ultraWheelScreen;
    [SerializeField, Min(0f), Tooltip("Seconds for the red mini-reel frame to shake before it slides away.")]
    private float ultraMiniReelShakeDuration = 0.35f;
    [SerializeField, Min(0f), Tooltip("Seconds for each slide between the mini reels and the Ultra Wheels.")]
    private float ultraWheelSlideDuration = 0.45f;

    private Sequence ultraWheelTransition;
    private bool ultraViewsOpen;
    private float ultraBaseReelAlpha;
    private bool ultraBaseReelsBlockedRaycasts;
    private bool ultraLogoWasVisible;
    private Vector2 ultraMiniReelsHome;
    private Vector2 ultraWheelScreenHome;
    private Vector2 ultraBaseReelsHome;
    private Vector3 ultraPopupHomeScale;
    private Tween ultraPopupScaleTween;

    [Header("Ultra Wheel Popup")]
    [SerializeField] private GameObject ultraWheelPayout;
    [SerializeField, Tooltip("Payout icons and their labels in Wheel 1, Wheel 2, Wheel 3 order.")]
    private UltraWheelPayoutIcon[] ultraWheelPayoutIcons;
    [SerializeField] private TMP_Text ultraWheelTotalWinText;
    [SerializeField, Min(0f), Tooltip("Seconds for Uni_Popup to grow to its scene scale in either Ultra Wheel part.")]
    private float ultraPopupGrowDuration = 0.30f;
    [SerializeField, Min(0f), Tooltip("Seconds for Uni_Popup to shrink to zero when Take is pressed.")]
    private float ultraPopupShrinkDuration = 0.30f;
    [SerializeField, Min(0f), Tooltip("Seconds for the Ultra Wheel popup to count up to its cash payout.")]
    private float ultraWheelCountUpDuration = 1f;

    [Header("Ultra Wheel Return")]
    [SerializeField, Min(0f), Tooltip("Seconds for the Ultra Wheels to slide down after the payout count-up.")]
    private float ultraWheelsSlideDownDuration = 0.45f;
    [SerializeField, Min(0f), Tooltip("Seconds for the base reels to slide up after the Ultra Wheels leave.")]
    private float ultraBaseReelsSlideUpDuration = 0.45f;

    private Tween ultraWheelCountUp;

    [Header("Scatter Wheel Popup")]
    [SerializeField] private GameObject scatterWheelPopup;
    [SerializeField] private GameObject scatterWheelPopupContent;
    [SerializeField, Min(0f), Tooltip("Seconds for the Scatter popup to grow while the prize counts up.")]
    private float scatterPopupGrowAndCountUpDuration = 2f;
    [SerializeField, Min(0f), Tooltip("Seconds to hold the popup at full size with the final prize visible.")]
    private float scatterPopupStayDuration = 0.5f;
    [SerializeField, Min(0f), Tooltip("Seconds for the Scatter popup to shrink to zero.")]
    private float scatterPopupShrinkDuration = 0.5f;

    [Header("Spin Button")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button stopButton;
    [Header("Spin Button - Portrait")]
    [SerializeField] private Button spinButtonPortrait;
    [SerializeField] private Button stopButtonPortrait;

    [Header("Auto Play Stop Control")]
    [SerializeField] private Button autoSpinStopButton;
    [SerializeField] private TMP_Text autoSpinRemainingText;
    [Header("Auto Play Stop Control - Portrait")]
    [SerializeField] private Button autoSpinStopButtonPortrait;
    [SerializeField] private TMP_Text autoSpinRemainingTextPortrait;

    [Header("Auto Play Panel")]
    [SerializeField] private GameObject autoPlayPanel;
    [SerializeField] private RectTransform autoPlayPanelRect;
    [SerializeField] private Button autoPlayCloseButton;
    [Header("Auto Play Selection Buttons")]
    [SerializeField] private Button autoPlay10Button;
    [SerializeField] private Button autoPlay50Button;
    [SerializeField] private Button autoPlay100Button;
    [SerializeField] private Button autoPlay200Button;
    [SerializeField] private Button autoPlay500Button;
    [SerializeField] private Button autoPlayInfiniteButton;

    [Header("Auto Play Panel - Portrait")]
    [SerializeField] private GameObject autoPlayPanelPortrait;
    [SerializeField] private RectTransform autoPlayPanelRectPortrait;
    [SerializeField] private Button autoPlayCloseButtonPortrait;
    [SerializeField] private Button autoPlay10ButtonPortrait;
    [SerializeField] private Button autoPlay50ButtonPortrait;
    [SerializeField] private Button autoPlay100ButtonPortrait;
    [SerializeField] private Button autoPlay200ButtonPortrait;
    [SerializeField] private Button autoPlay500ButtonPortrait;
    [SerializeField] private Button autoPlayInfiniteButtonPortrait;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private RectTransform settingsPanelRect;
    [SerializeField] private Button settingsOpenButton;
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private Button settingsBgCloseButton;
    [SerializeField] private Button gameQuitButton;
    [Header("Settings Panel - Portrait")]
    [SerializeField] private GameObject settingsPanelPortrait;
    [SerializeField] private RectTransform settingsPanelRectPortrait;
    [SerializeField] private Button settingsOpenButtonPortrait;
    [SerializeField] private Button settingsCloseButtonPortrait;
    [SerializeField] private Button settingsBgCloseButtonPortrait;
    [SerializeField] private Button gameQuitButtonPortrait;

    [Header("Speed Buttons (Three-Layer Toggle)")]
    [SerializeField] private Button normalSpeedButton;
    [SerializeField] private Button turboSpeedButton;
    [SerializeField] private Button quickSpeedButton;
    [Header("Speed Buttons - Portrait")]
    [SerializeField] private Button normalSpeedButtonPortrait;
    [SerializeField] private Button turboSpeedButtonPortrait;
    [SerializeField] private Button quickSpeedButtonPortrait;

    [Header("Sound Panel")]
    [SerializeField] private GameObject soundPanel;
    [SerializeField] private RectTransform soundPanelRect;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button soundPanelCloseButton;
    [SerializeField] private Button soundPanelOpenButton;
    [SerializeField] private Button soundPanelOpenButtonPortrait;

    [Header("Game Rules Panel")]
    [SerializeField] private GameObject gameRulesPanel;
    [SerializeField] private RectTransform gameRulesPanelRect;
    [SerializeField] private Button gameRulesOpenButton;
    [SerializeField] private Button gameRulesBackButton;
    [Header("Game Rules Panel - Portrait")]
    [SerializeField] private Button gameRulesOpenButtonPortrait;

    [Header("Guide Panel")]
    [SerializeField] private GameObject guidePanel;
    [SerializeField] private RectTransform guidePanelRect;
    [SerializeField] private Button guideOpenButton;
    [SerializeField] private Button guideBackButton;
    [Header("Guide Panel - Portrait")]
    [SerializeField] private Button guideOpenButtonPortrait;

    [Header("Game Rules Dynamic Texts")]
    [SerializeField] private TMP_Text totalLineCountText;
    [SerializeField, Tooltip("GNG paytable value labels in symbol ID order, starting at 0.")]
    private TMP_Text[] gngSymbolPayoutTexts;
    [SerializeField] private TMP_Text gngMixedEyesPayoutText;
    [SerializeField, Tooltip("Info Page wheels in reel order. Each wheel's labels run clockwise from the top.")]
    private ScatterPaytableWheel[] scatterPaytableWheels;

    [Header("Ping Display")]
    [SerializeField] private TMP_Text pingText;
    [SerializeField] private TMP_Text pingTextPortrait;

    [Header("Platform Jackpot")]
    [SerializeField] private TMP_Text grandJackpotText;
    [SerializeField] private TMP_Text majorJackpotText;
    [SerializeField] private TMP_Text minorJackpotText;
    [SerializeField] private TMP_Text miniJackpotText;

    [Header("Platform Jackpot - Portrait")]
    [SerializeField] private TMP_Text grandJackpotTextPortrait;
    [SerializeField] private TMP_Text majorJackpotTextPortrait;
    [SerializeField] private TMP_Text minorJackpotTextPortrait;
    [SerializeField] private TMP_Text miniJackpotTextPortrait;

    [Header("Expand-Shrink Controls")]
    [SerializeField] private Button expandButton;
    [SerializeField] private Button shrinkButton;
    [Header("Expand-Shrink Controls - Portrait")]
    [SerializeField] private Button expandButtonPortrait;
    [SerializeField] private Button shrinkButtonPortrait;

    private bool isExpanded = false;
    private bool isSettingsPanelOpen = false;

    private Tween balanceTween;
    private Tween winTween;


    // Optimistic balance: the locally-deducted balance shown while the spin is in flight
    private double optimisticBalance = 0;
    private bool hasOptimisticBalance = false;

    [Header("Rapid Stop Cooldown")]
    [Tooltip("Seconds the player must wait before pressing Stop again after an immediate stop.")]
    [SerializeField] private float rapidStopCooldown = 1f;
    private float lastRapidStopTime = -99f;

    private int currentRulesPage = 0;
    private bool isPageAnimating;
    [Header("UI State")]
    private double currentWinDisplayValue = 0;

    private Sequence scatterPopupSequence;
    private Tween scatterPopupCountUp;
    private Vector3 scatterPopupOpenScale;

    private void Awake()
    {
        if (jsFunctCalls != null)
        {
            jsFunctCalls.RegisterVisibilityListener(gameObject.name);
        }
    }



    public void OnFocusChanged(string value)
    {
        bool focused = value == "1";
        Debug.Log("UNITY FOCUS CHANGED: " + value + " (focused: " + focused + ")");
        AudioManager.Instance?.SetMuteAll(!focused);
        if (gameManager != null && gameManager.socketManager != null)
        {
            gameManager.socketManager.HandleFocusChange(focused);
        }
    }

    private void Start()
    {
        SetupButtons();
        SetupAutoPlayPanel();
        SetupSettingsPanel();
        SetupGameRulesPanel();
        SetupGuidePanel();

        InitializeExpandShrink();

        if (gameScreen) gameScreen.SetActive(true);
        InitializeUI();
        StartCoroutine(WaitForInitialization());
        RegisterFullscreenListener();
    }

    private void OnDisable()
    {
        CloseUltraWheelViews();
        HideScatterWheelPopup();
    }

    private void InitializeUI()
    {
        if (soundPanel) soundPanel.SetActive(false);
        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, false);
        if (autoPlayPanelRect) autoPlayPanelRect.anchoredPosition = new Vector2(autoPlayPanelRect.anchoredPosition.x, -600f);
        if (autoPlayPanelRectPortrait) autoPlayPanelRectPortrait.anchoredPosition = new Vector2(autoPlayPanelRectPortrait.anchoredPosition.x, -600f);
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);

        SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        UpdateSpeedButtonsVisibility(gameManager.currentSpinSpeed);

        isSettingsPanelOpen = false;
        SetGameObjectActive(settingsPanel, settingsPanelPortrait, false);
        if (gameRulesPanel) gameRulesPanel.SetActive(false);
        if (guidePanel) guidePanel.SetActive(false);
        if (ultraWheelPopupContent) ultraWheelPopupContent.SetActive(false);
        HideScatterWheelPopup();

        SetButtonActive(wheelSpinButton, wheelSpinButtonPortrait, false);
        UpdatePingDisplay("-- ms");
    }

    #region Loading & Intro Sequence

    private IEnumerator WaitForInitialization()
    {
        float initializationTimeout = 20f;
        float timer = 0f;
        while (!gameManager.isInitialized && !gameManager.initializationFailed && timer < initializationTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (gameManager.initializationFailed || !gameManager.isInitialized)
        {
            if (gameManager.socketManager != null)
            {
                gameManager.socketManager.SetRaycastBlocker(false);
            }

            if (popupManager != null)
            {
                string errorMsg = gameManager.initializationFailed ? "Game failed to initialize." : "Initialization timed out. Please check your connection.";
                popupManager.ShowErrorPopup("Connection Error", errorMsg, true);
            }
        }
        else
        {
            AudioManager.Instance?.PlayBgMusic();
        }
    }

    #endregion

    #region UI Synchronization Helpers

    private void SetTMPText(TMP_Text text1, TMP_Text text2, string content)
    {
        if (text1) text1.text = content;
        if (text2) text2.text = content;
    }

    private void SetGameObjectActive(GameObject obj1, GameObject obj2, bool active)
    {
        if (obj1) obj1.SetActive(active);
        if (obj2) obj2.SetActive(active);
    }

    private void SetButtonInteractable(Button btn1, Button btn2, bool interactable)
    {
        if (btn1) btn1.interactable = interactable;
        if (btn2) btn2.interactable = interactable;
    }

    private void SetButtonActive(Button btn1, Button btn2, bool active)
    {
        if (btn1) btn1.gameObject.SetActive(active);
        if (btn2) btn2.gameObject.SetActive(active);
    }

    #endregion

    #region Button Setup

    private void SetupButtons()
    {
        // Bet buttons
        if (betPlusButton)  betPlusButton.onClick.AddListener(() => gameManager.IncreaseBet());
        if (betMinusButton) betMinusButton.onClick.AddListener(() => gameManager.DecreaseBet());
        if (betPlusButtonPortrait)  betPlusButtonPortrait.onClick.AddListener(() => gameManager.IncreaseBet());
        if (betMinusButtonPortrait) betMinusButtonPortrait.onClick.AddListener(() => gameManager.DecreaseBet());

        // Spin button
        if (spinButton)
        {
            var holdHandler = spinButton.GetComponent<SpinButtonHoldHandler>();
            if (holdHandler != null)
            {
                holdHandler.OnClick.AddListener(OnSpinButtonPressed);
                holdHandler.OnHoldThreeSeconds.AddListener(OnSpinButtonHeld);
            }
            else
            {
                spinButton.onClick.AddListener(OnSpinButtonPressed);
            }
        }
        if (spinButtonPortrait)
        {
            var holdHandler = spinButtonPortrait.GetComponent<SpinButtonHoldHandler>();
            if (holdHandler != null)
            {
                holdHandler.OnClick.AddListener(OnSpinButtonPressed);
                holdHandler.OnHoldThreeSeconds.AddListener(OnSpinButtonHeld);
            }
            else
            {
                spinButtonPortrait.onClick.AddListener(OnSpinButtonPressed);
            }
        }

        // Stop button
        if (stopButton) stopButton.onClick.AddListener(OnStopButtonPressed);
        if (stopButtonPortrait) stopButtonPortrait.onClick.AddListener(OnStopButtonPressed);

        // Auto spin stop button
        if (autoSpinStopButton)
        {
            autoSpinStopButton.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayButton();
                gameManager.RequestStop();
            });
        }
        if (autoSpinStopButtonPortrait)
        {
            autoSpinStopButtonPortrait.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayButton();
                gameManager.RequestStop();
            });
        }

        if (autoPlayCloseButton) autoPlayCloseButton.onClick.AddListener(CloseAutoPlayPanel);
        if (autoPlayCloseButtonPortrait) autoPlayCloseButtonPortrait.onClick.AddListener(CloseAutoPlayPanel);

        if (gameQuitButton) gameQuitButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExitButtonPressed(); });
        if (gameQuitButtonPortrait) gameQuitButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExitButtonPressed(); });

        if (expandButton) expandButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExpand(); });
        if (shrinkButton) shrinkButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnShrink(); });
        if (expandButtonPortrait) expandButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExpand(); });
        if (shrinkButtonPortrait) shrinkButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnShrink(); });

        if (wheelSpinButton) wheelSpinButton.onClick.AddListener(OnWheelSpinClicked);
        if (wheelSpinButtonPortrait) wheelSpinButtonPortrait.onClick.AddListener(OnWheelSpinClicked);

        // Take button for universal win popup
        if (uwpTakeButton) uwpTakeButton.onClick.AddListener(OnUniversalWinTakeButtonClicked);
        if (uwpTakeButtonPortrait) uwpTakeButtonPortrait.onClick.AddListener(OnUniversalWinTakeButtonClicked);

        // Speed buttons setup (Three-layer Toggle)
        if (normalSpeedButton) normalSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Turbo); });
        if (turboSpeedButton)  turboSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.QuickSpin); });
        if (quickSpeedButton)  quickSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Normal); });
        if (normalSpeedButtonPortrait) normalSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Turbo); });
        if (turboSpeedButtonPortrait)  turboSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.QuickSpin); });
        if (quickSpeedButtonPortrait)  quickSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Normal); });
    }

    private void SetupAutoPlayPanel()
    {
        if (autoPlay10Button)       autoPlay10Button.onClick.AddListener(() => StartAutoplayWithRounds(10));
        if (autoPlay50Button)       autoPlay50Button.onClick.AddListener(() => StartAutoplayWithRounds(50));
        if (autoPlay100Button)      autoPlay100Button.onClick.AddListener(() => StartAutoplayWithRounds(100));
        if (autoPlay200Button)      autoPlay200Button.onClick.AddListener(() => StartAutoplayWithRounds(200));
        if (autoPlay500Button)      autoPlay500Button.onClick.AddListener(() => StartAutoplayWithRounds(500));
        if (autoPlayInfiniteButton) autoPlayInfiniteButton.onClick.AddListener(() => StartAutoplayWithRounds(-1));

        if (autoPlay10ButtonPortrait)       autoPlay10ButtonPortrait.onClick.AddListener(() => StartAutoplayWithRounds(10));
        if (autoPlay50ButtonPortrait)       autoPlay50ButtonPortrait.onClick.AddListener(() => StartAutoplayWithRounds(50));
        if (autoPlay100ButtonPortrait)      autoPlay100ButtonPortrait.onClick.AddListener(() => StartAutoplayWithRounds(100));
        if (autoPlay200ButtonPortrait)      autoPlay200ButtonPortrait.onClick.AddListener(() => StartAutoplayWithRounds(200));
        if (autoPlay500ButtonPortrait)      autoPlay500ButtonPortrait.onClick.AddListener(() => StartAutoplayWithRounds(500));
        if (autoPlayInfiniteButtonPortrait) autoPlayInfiniteButtonPortrait.onClick.AddListener(() => StartAutoplayWithRounds(-1));
    }

    private void SetupSettingsPanel()
    {
        if (settingsOpenButton) settingsOpenButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            if (isSettingsPanelOpen)
                CloseSettingsPanel();
            else
                OpenSettingsPanel();
        });
        if (settingsOpenButtonPortrait) settingsOpenButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            if (isSettingsPanelOpen)
                CloseSettingsPanel();
            else
                OpenSettingsPanel();
        });

        if (settingsCloseButton) settingsCloseButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsCloseButtonPortrait) settingsCloseButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsBgCloseButton) settingsBgCloseButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsBgCloseButtonPortrait) settingsBgCloseButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        // Sound panel buttons & sliders
        if (soundPanelOpenButton) soundPanelOpenButton.onClick.AddListener(OpenSoundPanel);
        if (soundPanelOpenButtonPortrait) soundPanelOpenButtonPortrait.onClick.AddListener(OpenSoundPanel);
        if (soundPanelCloseButton) soundPanelCloseButton.onClick.AddListener(CloseSoundPanel);

        if (musicSlider)
        {
            if (AudioManager.Instance != null) musicSlider.value = AudioManager.Instance.MusicVolume;
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }
        if (sfxSlider)
        {
            if (AudioManager.Instance != null) sfxSlider.value = AudioManager.Instance.SfxVolume;
            sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        }
    }

    private void SetupGameRulesPanel()
    {
        if (gameRulesOpenButton) gameRulesOpenButton.onClick.AddListener(OpenGameRulesPanel);
        if (gameRulesOpenButtonPortrait) gameRulesOpenButtonPortrait.onClick.AddListener(OpenGameRulesPanel);

        if (gameRulesBackButton) gameRulesBackButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); CloseGameRulesPanel(); });
    }

    private void SetupGuidePanel()
    {
        if (guideOpenButton) guideOpenButton.onClick.AddListener(OpenGuidePanel);
        if (guideOpenButtonPortrait) guideOpenButtonPortrait.onClick.AddListener(OpenGuidePanel);

        if (guideBackButton) guideBackButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); CloseGuidePanel(); });
    }

    #endregion

    #region Game Events

    internal void OnGameInitialized()
    {
        currentWinDisplayValue = 0;
        if (gameManager.gameConfig.gngFeatures != null)
        {
            UpdateGngPaytablePayouts();
            UpdateScatterWheelPaytable();
        }

        UpdateBetDisplay();
        UpdateBalanceDisplay();
        UpdateWinDisplay(0);
    }

    internal void OnSpinStarted()
    {
        AudioManager.Instance?.PlaySpinStart();
        SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        SetBetControlsEnabled(false);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        UpdateWinDisplay(0);
        UpdateBalanceDisplay();

        CloseAutoPlayPanelImmediate();
    }

    internal void OnGngWinPresentationStarted(double winAmount, bool allowAutoplayStop = true)
    {
        UpdateWinDisplay(winAmount);
        SetBetControlsEnabled(false);
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: allowAutoplayStop && gameManager.isAutoPlaying);
    }

    internal IEnumerator ShowScatterWheelPopup(double winAmount)
    {
        HideScatterWheelPopup();
        UpdateWinDisplay(winAmount);
        if (scatterWheelPopup == null) yield break;

        float growAndCountUpDuration = Mathf.Max(0f, scatterPopupGrowAndCountUpDuration);
        float stayDuration = Mathf.Max(0f, scatterPopupStayDuration);
        float shrinkDuration = Mathf.Max(0f, scatterPopupShrinkDuration);
        if (growAndCountUpDuration + stayDuration + shrinkDuration <= 0f) yield break;

        var popupTransform = scatterWheelPopup.transform;
        scatterPopupOpenScale = popupTransform.localScale;
        if (growAndCountUpDuration > 0f) popupTransform.localScale = Vector3.zero;

        TMP_Text amountText = scatterWheelPopupContent != null
            ? scatterWheelPopupContent.GetComponentInChildren<TMP_Text>(true)
            : null;
        var counter = amountText != null ? new WinAmountCounter(amountText, winAmount, "0.###") : null;
        if (growAndCountUpDuration <= 0f) counter?.ShowFinal();
        if (scatterWheelPopupContent != null) scatterWheelPopupContent.SetActive(true);
        scatterWheelPopup.SetActive(true);

        Sequence animation = DOTween.Sequence();
        scatterPopupSequence = animation;
        if (growAndCountUpDuration > 0f)
        {
            animation.Append(popupTransform.DOScale(scatterPopupOpenScale, growAndCountUpDuration).SetEase(Ease.OutCubic));
            if (counter != null)
            {
                scatterPopupCountUp = counter.CreateTween(growAndCountUpDuration);
                if (winAmount > 0) AudioManager.Instance?.BindCountUpSound(scatterPopupCountUp);
                animation.Join(scatterPopupCountUp);
            }
        }

        animation.AppendInterval(stayDuration);
        if (shrinkDuration > 0f)
        {
            animation.Append(popupTransform.DOScale(Vector3.zero, shrinkDuration).SetEase(Ease.InCubic));
        }

        yield return animation.WaitForCompletion();
        if (scatterPopupSequence == animation) HideScatterWheelPopup();
    }

    internal void HideScatterWheelPopup()
    {
        bool restoreScale = scatterPopupSequence != null;
        AudioManager.Instance?.StopCountUp(scatterPopupCountUp);
        scatterPopupCountUp = null;
        scatterPopupSequence?.Kill();
        scatterPopupSequence = null;
        if (scatterWheelPopupContent != null) scatterWheelPopupContent.SetActive(false);
        if (scatterWheelPopup != null)
        {
            scatterWheelPopup.SetActive(false);
            if (restoreScale) scatterWheelPopup.transform.localScale = scatterPopupOpenScale;
        }
    }

    internal IEnumerator PresentUltraWheelIntroTitle()
    {
        HideUltraWheelIntroTitle();
        Sequence batSweep = CreateUltraWheelBatSweep();
        if (batSweep == null) AudioManager.Instance?.StartUltraWheelIntroAudio();
        if (ultraWheelIntroTitle == null && batSweep == null)
        {
            ShowUltraMiniReelLayout();
            yield break;
        }

        Sequence intro = DOTween.Sequence();
        ultraWheelTitleSequence = intro;
        if (ultraWheelIntroTitle != null)
        {
            ultraWheelTitleHomeScale = ultraWheelIntroTitle.localScale;
            ultraWheelIntroTitle.localScale = Vector3.zero;
            ultraWheelIntroTitle.gameObject.SetActive(true);
            intro.Append(ultraWheelIntroTitle.DOScale(ultraWheelTitleHomeScale, ultraWheelTitleGrowDuration)
                .SetEase(Ease.OutCubic));
            if (batSweep == null) intro.AppendInterval(ultraWheelTitleHoldDuration);
        }

        if (batSweep != null)
            intro.Insert(0f, batSweep);
        else
            intro.AppendCallback(ShowUltraMiniReelLayout);

        if (ultraWheelIntroTitle != null)
        {
            intro.Append(ultraWheelIntroTitle.DOScale(Vector3.zero, ultraWheelTitleShrinkDuration)
                .SetEase(Ease.InCubic));
        }

        yield return intro.WaitForCompletion();
        if (ultraWheelTitleSequence == intro) HideUltraWheelIntroTitle();
    }

    private Sequence CreateUltraWheelBatSweep()
    {
        if (ultraWheelIntroBats == null || ultraWheelBatSweepDuration <= 0f) return null;

        var graphic = ultraWheelIntroBats;
        var clip = graphic.SkeletonDataAsset?.GetSkeletonData(false)?.FindAnimation(graphic.startingAnimation);
        var canvas = graphic.GetComponentInParent<Canvas>(true);
        if (clip == null || canvas == null) return null;

        var bats = graphic.rectTransform;
        var canvasRect = (RectTransform)canvas.rootCanvas.transform;
        var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(bats.parent, bats);
        var mask = bats.parent.GetComponent<RectMask2D>();
        float entryBottom = mask != null
            ? mask.rectTransform.rect.yMin + mask.padding.y
            : bats.parent.InverseTransformPoint(canvasRect.TransformPoint(0f, canvasRect.rect.yMin, 0f)).y;
        float exitTop = mask != null
            ? mask.rectTransform.rect.yMax - mask.padding.w
            : bats.parent.InverseTransformPoint(canvasRect.TransformPoint(0f, canvasRect.rect.yMax, 0f)).y;
        ultraWheelBatsHomePosition = bats.anchoredPosition;
        float startY = ultraWheelBatsHomePosition.y + entryBottom - bounds.max.y;
        float endY = ultraWheelBatsHomePosition.y + exitTop - bounds.min.y;
        bats.anchoredPosition = new Vector2(ultraWheelBatsHomePosition.x, startY);

        graphic.gameObject.SetActive(true);
        var state = graphic.AnimationState;
        state.ClearTracks();
        graphic.Skeleton.SetToSetupPose();
        var track = state.SetAnimation(0, clip, false);
        track.TimeScale = clip.Duration / ultraWheelBatSweepDuration;

        float reelSwitchTime = Mathf.InverseLerp(startY, endY, ultraWheelBatsHomePosition.y) * ultraWheelBatSweepDuration;
        var sweep = DOTween.Sequence();
        sweep.AppendCallback(() => AudioManager.Instance?.StartUltraWheelIntroAudio());
        sweep.Append(bats.DOAnchorPosY(endY, ultraWheelBatSweepDuration).SetEase(Ease.Linear));
        sweep.InsertCallback(reelSwitchTime, ShowUltraMiniReelLayout);
        sweep.AppendCallback(HideUltraWheelBats);
        return sweep;
    }

    private void HideUltraWheelBats()
    {
        if (ultraWheelIntroBats == null || !ultraWheelIntroBats.gameObject.activeSelf) return;

        ultraWheelIntroBats.gameObject.SetActive(false);
        ultraWheelIntroBats.rectTransform.anchoredPosition = ultraWheelBatsHomePosition;
    }

    private void HideUltraWheelIntroTitle()
    {
        if (ultraWheelTitleSequence == null) return;

        ultraWheelTitleSequence.Kill();
        ultraWheelTitleSequence = null;
        HideUltraWheelBats();
        if (ultraWheelIntroTitle != null)
        {
            ultraWheelIntroTitle.gameObject.SetActive(false);
            ultraWheelIntroTitle.localScale = ultraWheelTitleHomeScale;
        }
    }

    internal void ShowUltraMiniReelLayout()
    {
        if (!ultraViewsOpen)
        {
            ultraViewsOpen = true;
            ultraBaseReelAlpha = ultraBaseReels.alpha;
            ultraBaseReelsBlockedRaycasts = ultraBaseReels.blocksRaycasts;
            ultraLogoWasVisible = gameLogoObject != null && gameLogoObject.activeSelf;
            ultraMiniReelsHome = ((RectTransform)ultraMiniReelView.transform).anchoredPosition;
            ultraWheelScreenHome = ultraWheelScreen.anchoredPosition;
            ultraBaseReelsHome = ((RectTransform)ultraBaseReels.transform).anchoredPosition;
            ultraPopupHomeScale = UltraPopupRoot.localScale;
            ultraBaseReels.alpha = 0f;
            ultraBaseReels.blocksRaycasts = false;
            if (gameLogoObject != null) gameLogoObject.SetActive(false);
        }

        HideScatterWheelPopup();
        ultraWheelPayout.SetActive(false);
        ultraMiniReelView.ShowPrompt();
    }

    internal void ShowUltraMiniReelPrompt()
    {
        ultraMiniReelPrompt.SetActive(true);
        OpenUltraPopup();
        SetBetControlsEnabled(false);
        SetButtonActive(spinButton, spinButtonPortrait, false);
        SetButtonActive(wheelSpinButton, wheelSpinButtonPortrait, true);
        SetUltraWheelStartInteractable(true);
    }

    internal void StartUltraMiniReels()
    {
        HideUltraPopup();
        SetUltraWheelStartInteractable(false);
        ultraMiniReelView.StartRolling();
    }

    internal IEnumerator PresentUltraMiniReelLanding(IReadOnlyList<int> selectedWheels)
    {
        yield return ultraMiniReelView.Land(selectedWheels);

        var miniReels = (RectTransform)ultraMiniReelView.transform;
        float slideDistance = UltraWheelSlideDistance;
        ultraWheelScreen.anchoredPosition = ultraWheelScreenHome + Vector2.down * slideDistance;

        ultraWheelTransition = DOTween.Sequence();
        if (ultraMiniReelShakeDuration > 0f)
        {
            ultraWheelTransition.Append(miniReels.DOShakeAnchorPos(ultraMiniReelShakeDuration,
                new Vector2(14f, 4f), vibrato: 15, snapping: false));
        }
        ultraWheelTransition.Append(miniReels.DOAnchorPosY(ultraMiniReelsHome.y - slideDistance, ultraWheelSlideDuration)
            .SetEase(Ease.InQuad));
        ultraWheelTransition.AppendCallback(() =>
        {
            miniReels.gameObject.SetActive(false);
            ultraWheelScreen.gameObject.SetActive(true);
        });
        ultraWheelTransition.Append(ultraWheelScreen.DOAnchorPos(ultraWheelScreenHome, ultraWheelSlideDuration)
            .SetEase(Ease.OutQuad));
        yield return ultraWheelTransition.WaitForCompletion();
        ultraWheelTransition = null;
    }

    internal void SetUltraWheelStartInteractable(bool interactable)
    {
        SetButtonInteractable(wheelSpinButton, wheelSpinButtonPortrait, interactable);
    }

    internal IEnumerator ShowUltraWheelPayout(IReadOnlyDictionary<int, double> prizes, double winAmount)
    {
        UpdateWinDisplay(winAmount);
        for (int i = 0; i < ultraWheelPayoutIcons.Length; i++)
        {
            bool selected = prizes.TryGetValue(i, out double value);
            var payoutIcon = ultraWheelPayoutIcons[i];
            payoutIcon.icon.SetActive(true);
            SpriteNumberText.Set(payoutIcon.wedgeValueText, selected
                ? value.ToString("0.################", CultureInfo.InvariantCulture)
                : string.Empty);
        }

        SetButtonActive(wheelSpinButton, wheelSpinButtonPortrait, false);
        SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, true);
        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, false);
        var counter = new WinAmountCounter(ultraWheelTotalWinText, winAmount, "0.00#");
        ultraWheelPayout.SetActive(true);
        Tween opening = OpenUltraPopup();

        if (ultraWheelCountUpDuration > 0f)
        {
            ultraWheelCountUp = counter.CreateTween(ultraWheelCountUpDuration);
            if (winAmount > 0) AudioManager.Instance?.BindCountUpSound(ultraWheelCountUp);
            yield return ultraWheelCountUp.WaitForCompletion();
            ultraWheelCountUp = null;
        }

        counter.ShowFinal();
        if (opening != null && opening.IsActive()) yield return opening.WaitForCompletion();
    }

    internal IEnumerator ReturnFromUltraWheels()
    {
        var baseReels = (RectTransform)ultraBaseReels.transform;
        baseReels.anchoredPosition = ultraBaseReelsHome + Vector2.down * UltraWheelSlideDistance;

        ultraWheelTransition = DOTween.Sequence();
        ultraWheelTransition.Append(ultraWheelScreen.DOAnchorPosY(
            ultraWheelScreenHome.y - UltraWheelSlideDistance, ultraWheelsSlideDownDuration).SetEase(Ease.InQuad));
        ultraWheelTransition.AppendCallback(() =>
        {
            ultraWheelScreen.gameObject.SetActive(false);
            ultraBaseReels.alpha = ultraBaseReelAlpha;
        });
        ultraWheelTransition.Append(baseReels.DOAnchorPos(ultraBaseReelsHome, ultraBaseReelsSlideUpDuration)
            .SetEase(Ease.OutQuad));
        yield return ultraWheelTransition.WaitForCompletion();
        ultraWheelTransition = null;

        if (gameLogoObject != null) gameLogoObject.SetActive(ultraLogoWasVisible);
    }

    internal IEnumerator AnimateUltraWheelTake()
    {
        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, false);
        Tween closing = AnimateUltraPopupScale(Vector3.zero, ultraPopupShrinkDuration, Ease.InCubic);
        if (closing != null && closing.IsActive()) yield return closing.WaitForCompletion();
    }

    internal void EnableUltraWheelTake()
    {
        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, true);
    }

    private Transform UltraPopupRoot => ultraWheelPopupContent.transform.parent;
    private float UltraWheelSlideDistance => ultraWheelScreen.rect.height + Mathf.Abs(ultraWheelScreenHome.y);

    private Tween OpenUltraPopup()
    {
        UltraPopupRoot.localScale = Vector3.zero;
        ultraWheelPopupContent.SetActive(true);
        UltraPopupRoot.gameObject.SetActive(true);
        return AnimateUltraPopupScale(ultraPopupHomeScale, ultraPopupGrowDuration, Ease.OutCubic);
    }

    private Tween AnimateUltraPopupScale(Vector3 targetScale, float duration, Ease ease)
    {
        ultraPopupScaleTween?.Kill();
        ultraPopupScaleTween = null;
        if (duration <= 0f)
        {
            UltraPopupRoot.localScale = targetScale;
            return null;
        }

        ultraPopupScaleTween = UltraPopupRoot.DOScale(targetScale, duration).SetEase(ease);
        return ultraPopupScaleTween;
    }

    private void HideUltraPopup()
    {
        ultraPopupScaleTween?.Kill();
        ultraPopupScaleTween = null;
        // The popup may already be destroyed when OnDisable runs during scene unload.
        Transform popupRoot = ultraWheelPopupContent != null ? UltraPopupRoot : null;
        if (popupRoot != null) popupRoot.gameObject.SetActive(false);
        if (ultraMiniReelPrompt != null) ultraMiniReelPrompt.SetActive(false);
        if (ultraWheelPayout != null) ultraWheelPayout.SetActive(false);
        if (ultraWheelPopupContent != null) ultraWheelPopupContent.SetActive(false);
        if (popupRoot != null) popupRoot.localScale = ultraPopupHomeScale;
    }

    internal void CloseUltraWheelViews()
    {
        AudioManager.Instance?.EndUltraWheelAudio();
        HideUltraWheelIntroTitle();
        if (!ultraViewsOpen) return;

        ultraViewsOpen = false;
        ultraWheelTransition?.Kill();
        ultraWheelTransition = null;
        ultraWheelCountUp?.Kill();
        ultraWheelCountUp = null;
        SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false);
        HideUltraPopup();
        if (ultraMiniReelView != null)
        {
            ultraMiniReelView.gameObject.SetActive(false);
            ((RectTransform)ultraMiniReelView.transform).anchoredPosition = ultraMiniReelsHome;
        }

        if (ultraWheelScreen != null)
        {
            ultraWheelScreen.gameObject.SetActive(false);
            ultraWheelScreen.anchoredPosition = ultraWheelScreenHome;
        }

        if (ultraBaseReels != null)
        {
            ultraBaseReels.alpha = ultraBaseReelAlpha;
            ultraBaseReels.blocksRaycasts = ultraBaseReelsBlockedRaycasts;
            ((RectTransform)ultraBaseReels.transform).anchoredPosition = ultraBaseReelsHome;
        }

        if (gameLogoObject != null) gameLogoObject.SetActive(ultraLogoWasVisible);
        SetButtonActive(wheelSpinButton, wheelSpinButtonPortrait, false);
    }

    internal void OnSpinStopping(SpinResult result = null)
    {
        UpdateBalanceDisplay();
        if (result != null)
        {
            UpdateWinDisplay(result.winAmount);
        }
    }

    internal void OnSpinCompleted(SpinResult result = null)
    {
        if (result != null)
        {
            double displayWin = result.scatterWheel?.triggered == true ? result.grandTotalWin : result.winAmount;
            UpdateWinDisplay(displayWin);
        }
        UpdateBalanceDisplay();

        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);

            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        }
    }

    internal void DisableControlsDuringWinAnimation()
    {
        SetBetControlsEnabled(false);
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
    }

    #endregion

    #region Spin Button

    public void OnSpinButtonPressed()
    {
        if (gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayAutoplayStop();
            gameManager.RequestStop();
            return;
        }

        if (!gameManager.IsSpinning())
        {
            gameManager.RequestSpin();
        }
    }

    private void OnStopButtonPressed()
    {
        if (gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayButton();
            gameManager.RequestStop();
            return;
        }

        if (gameManager.IsSpinning())
        {
            // Rapid-stop cooldown: prevent the player from spamming the stop button
            if (Time.unscaledTime - lastRapidStopTime < rapidStopCooldown)
                return;

            if (!gameManager.RequestStop()) return;

            lastRapidStopTime = Time.unscaledTime;
            AudioManager.Instance?.PlaySpinStop();
        }
    }

    internal void DisableSpinButtonDuringStop()
    {
        if (gameManager.isAutoPlaying)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        }
        else
        {
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, true);
            SetButtonInteractable(stopButton, stopButtonPortrait, false);
        }
    }

    internal void SetSpinStopButtonStates(bool isSpinningState, bool isInteractable)
    {
        if (gameManager.isAutoPlaying)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, isInteractable);
        }
        else
        {
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            
            if (isSpinningState)
            {
                SetButtonActive(spinButton, spinButtonPortrait, false);
                SetButtonActive(stopButton, stopButtonPortrait, true);
                SetButtonInteractable(stopButton, stopButtonPortrait, isInteractable);
            }
            else
            {
                SetButtonActive(stopButton, stopButtonPortrait, false);
                SetButtonActive(spinButton, spinButtonPortrait, true);
                SetButtonInteractable(spinButton, spinButtonPortrait, isInteractable);
            }
        }
    }

    #endregion

    #region Bet Controls

    internal void UpdateBetDisplay()
    {
        if (gameManager.gameConfig == null) return;

        double totalPay = gameManager.GetTotalPay();

        string displayedPay = gameManager.gameConfig.gngFeatures != null
            ? totalPay.ToString("0.00#", CultureInfo.InvariantCulture)
            : FormatAmount(totalPay);
        if (betAmountText) betAmountText.text = displayedPay;
        if (betAmountTextPortrait) betAmountTextPortrait.text = "TOTAL PAY : " + displayedPay;

        UpdateBetButtonStates();
        UpdateGameRulesDynamicTexts();
    }

    private void UpdateBetButtonStates()
    {
        SetButtonInteractable(betMinusButton, betMinusButtonPortrait, true);
        SetButtonInteractable(betPlusButton, betPlusButtonPortrait, true);
    }

    #endregion

    #region Auto Play Panel

    public void OnSpinButtonHeld()
    {
        if (gameManager.currentState == GameState.Idle && !gameManager.isAutoPlaying)
        {
            OpenAutoPlayPanel();
        }
    }

    private void OpenAutoPlayPanel()
    {
        AudioManager.Instance?.PlayAutoplayPanelOpen();
        if (isSettingsPanelOpen)
            CloseSettingsPanelImmediate();

        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, true);
        if (autoPlayPanelRect)
        {
            autoPlayPanelRect.anchoredPosition = new Vector2(autoPlayPanelRect.anchoredPosition.x, -600f);
            autoPlayPanelRect.DOAnchorPosY(0f, 0.35f).SetEase(Ease.OutCubic);
        }
        if (autoPlayPanelRectPortrait)
        {
            autoPlayPanelRectPortrait.anchoredPosition = new Vector2(autoPlayPanelRectPortrait.anchoredPosition.x, -600f);
            autoPlayPanelRectPortrait.DOAnchorPosY(0f, 0.35f).SetEase(Ease.OutCubic);
        }
    }

    private void CloseAutoPlayPanel()
    {
        AudioManager.Instance?.PlayButton();

        if (autoPlayPanelRect)
        {
            autoPlayPanelRect.DOAnchorPosY(-600f, 0.35f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                if (autoPlayPanel) autoPlayPanel.SetActive(false);
            });
        }
        else
        {
            if (autoPlayPanel) autoPlayPanel.SetActive(false);
        }

        if (autoPlayPanelRectPortrait)
        {
            autoPlayPanelRectPortrait.DOAnchorPosY(-600f, 0.35f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                if (autoPlayPanelPortrait) autoPlayPanelPortrait.SetActive(false);
            });
        }
        else
        {
            if (autoPlayPanelPortrait) autoPlayPanelPortrait.SetActive(false);
        }
    }

    private void StartAutoplayWithRounds(int rounds)
    {
        CloseAutoPlayPanel();
        gameManager.StartAutoPlay(rounds);
    }

    internal void OnAutoPlayStarted()
    {
        UpdateAutoPlayCount();
        SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        SetBetControlsEnabled(false);
    }

    internal void OnAutoPlayStopped()
    {
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);

        bool isRoundActive = gameManager.IsSpinning() || gameManager.lastResult != null;

        if (!isRoundActive)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        }
        else if (isRoundActive)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        }
    }

    internal void UpdateAutoPlayCount()
    {
        string displayStr = "";
        if (gameManager.autoPlayTotalRounds == -1 || gameManager.autoPlayRemainingRounds < 0)
        {
            displayStr = "∞";
        }
        else
        {
            displayStr = $"{gameManager.autoPlayRemainingRounds}";
        }

        SetTMPText(autoSpinRemainingText, autoSpinRemainingTextPortrait, displayStr);
    }

    #endregion

    #region Spin Speed Universal Toggle Logic

    public void SetSpeedMode(SpinSpeed speed)
    {
        gameManager.SetSpinSpeed(speed);
        UpdateSpeedButtonsVisibility(speed);
    }

    private void UpdateSpeedButtonsVisibility(SpinSpeed speed)
    {
        SetButtonActive(normalSpeedButton, normalSpeedButtonPortrait, speed == SpinSpeed.Normal);
        SetButtonActive(turboSpeedButton, turboSpeedButtonPortrait, speed == SpinSpeed.Turbo);
        SetButtonActive(quickSpeedButton, quickSpeedButtonPortrait, speed == SpinSpeed.QuickSpin);
    }

    #endregion

    #region Sound Panel

    private void OpenSoundPanel()
    {
        AudioManager.Instance?.PlayButton();
        if (soundPanel == null) return;
        soundPanel.SetActive(true);
        if (soundPanelRect != null)
        {
            AnimatePopupOpen(soundPanelRect);
        }
        if (musicSlider && AudioManager.Instance != null)
        {
            musicSlider.value = AudioManager.Instance.MusicVolume;
        }
        if (sfxSlider && AudioManager.Instance != null)
        {
            sfxSlider.value = AudioManager.Instance.SfxVolume;
        }
    }

    private void CloseSoundPanel()
    {
        if (soundPanel == null || !soundPanel.activeSelf) return;
        AudioManager.Instance?.PlayButton();
        if (soundPanelRect != null)
        {
            AnimatePopupClose(soundPanelRect, () =>
            {
                soundPanel.SetActive(false);
            });
        }
        else
        {
            soundPanel.SetActive(false);
        }
    }

    private void OnMusicSliderChanged(float val)
    {
        AudioManager.Instance?.SetMusicVolume(val);
    }

    private void OnSfxSliderChanged(float val)
    {
        AudioManager.Instance?.SetSfxVolume(val);
    }

    #endregion

    #region Settings Panel

    private void OpenSettingsPanel()
    {
        if ((autoPlayPanel && autoPlayPanel.activeSelf) || (autoPlayPanelPortrait && autoPlayPanelPortrait.activeSelf))
            CloseAutoPlayPanelImmediate();

        isSettingsPanelOpen = true;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, false);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, true);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, true);

        if (settingsPanel)
        {
            settingsPanel.SetActive(true);
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanel.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(1f, 0.35f);
        }

        if (settingsPanelPortrait)
        {
            settingsPanelPortrait.SetActive(true);
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanelPortrait.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(1f, 0.35f);
        }
    }

    private void CloseSettingsPanel()
    {
        isSettingsPanelOpen = false;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        if (settingsPanel)
        {
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanel.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(0f, 0.35f).OnComplete(() =>
            {
                settingsPanel.SetActive(false);
            });
        }

        if (settingsPanelPortrait)
        {
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanelPortrait.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(0f, 0.35f).OnComplete(() =>
            {
                settingsPanelPortrait.SetActive(false);
            });
        }
    }

    private void CloseSettingsPanelImmediate()
    {
        isSettingsPanelOpen = false;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        if (settingsPanel)
        {
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.DOKill();
                cg.alpha = 0f;
            }
            settingsPanel.SetActive(false);
        }

        if (settingsPanelPortrait)
        {
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.DOKill();
                cg.alpha = 0f;
            }
            settingsPanelPortrait.SetActive(false);
        }
    }

    private void CloseAutoPlayPanelImmediate()
    {
        if (autoPlayPanelRect) autoPlayPanelRect.localScale = Vector3.one;
        if (autoPlayPanelRectPortrait) autoPlayPanelRectPortrait.localScale = Vector3.one;
        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, false);
    }

    #endregion

    #region Game Rules Panel

    private void OpenGameRulesPanel()
    {
        AudioManager.Instance?.PlayButton();
        if (isSettingsPanelOpen)
        {
            CloseSettingsPanelImmediate();
        }
        ShowGameRulesPanel();
    }

    private void ShowGameRulesPanel()
    {
        if (gameRulesPanel == null) return;
        UpdateGngPaytablePayouts();
        UpdateScatterWheelPaytable();
        gameRulesPanel.SetActive(true);
    }

    private void CloseGameRulesPanel()
    {
        if (gameRulesPanel == null) return;
        gameRulesPanel.SetActive(false);
    }

    #endregion

    #region Guide Panel

    private void OpenGuidePanel()
    {
        AudioManager.Instance?.PlayButton();
        if (isSettingsPanelOpen)
        {
            CloseSettingsPanelImmediate();
        }
        ShowGuidePanel();
    }

    private void ShowGuidePanel()
    {
        if (guidePanel == null) return;
        guidePanel.SetActive(true);
    }

    private void CloseGuidePanel()
    {
        if (guidePanel == null) return;
        guidePanel.SetActive(false);
    }

    #endregion

    #region Expand / Shrink

    private void InitializeExpandShrink()
    {
        SetExpandShrinkButtons(isExpanded: false);
    }

    private void OnExpand()
    {
        isExpanded = true;
        jsFunctCalls?.RequestExpandGame();
        SetExpandShrinkButtons(isExpanded: true);
    }

    private void OnShrink()
    {
        isExpanded = false;
        jsFunctCalls?.RequestShrinkGame();
        SetExpandShrinkButtons(isExpanded: false);
    }

    private void SetExpandShrinkButtons(bool isExpanded)
    {
        SetButtonActive(expandButton, expandButtonPortrait, !isExpanded);
        SetButtonActive(shrinkButton, shrinkButtonPortrait, isExpanded);
    }

    private void RegisterFullscreenListener()
    {
        jsFunctCalls?.RegisterFullscreenListener(gameObject.name);
    }

    internal void OnFullscreenChanged(string isFullscreen)
    {
        bool newExpandedState = isFullscreen == "1";
        Debug.Log($"[UI] OnFullscreenChanged callback: isFullscreen={isFullscreen}, newState={newExpandedState}");

        if (isExpanded != newExpandedState)
        {
            isExpanded = newExpandedState;
            SetExpandShrinkButtons(isExpanded);
            Debug.Log($"[UI] Button states synced to fullscreen: {(isExpanded ? "EXPANDED" : "SHRINK")}");
        }
    }
    
    #endregion

    #region Popup Animations (Generic)

    private void AnimatePopupOpen(RectTransform popupRect)
    {
        if (!popupRect) return;
        popupRect.localScale = Vector3.zero;
        popupRect.DOScale(1.4f, 0.3f).SetEase(Ease.OutBack);
    }

    private void AnimatePopupClose(RectTransform popupRect, System.Action onComplete)
    {
        if (!popupRect) return;

        Sequence closeSeq = DOTween.Sequence();
        closeSeq.Append(popupRect.DOScale(1.1f, 0.1f));
        closeSeq.Append(popupRect.DOScale(0f, 0.2f).SetEase(Ease.InBack));
        closeSeq.OnComplete(() =>
        {
            popupRect.localScale = new Vector3(1.4f, 1.4f, 1.4f);
            onComplete?.Invoke();
        });
    }

    #endregion

    #region Display Updates

    internal void UpdatePingDisplay(int pingMs)
    {
        SetTMPText(pingText, pingTextPortrait, $"{pingMs} ms");
    }

    internal void UpdatePingDisplay(string content)
    {
        SetTMPText(pingText, pingTextPortrait, content);
    }

    internal void UpdateJackpotDisplay(JackpotValues values)
    {
        if (values == null) return;

        SetTMPText(grandJackpotText, grandJackpotTextPortrait, FormatJackpotValue(values.grandJackpot));
        SetTMPText(majorJackpotText, majorJackpotTextPortrait, FormatJackpotValue(values.majorJackpot));
        SetTMPText(minorJackpotText, minorJackpotTextPortrait, FormatJackpotValue(values.minorJackpot));
        SetTMPText(miniJackpotText, miniJackpotTextPortrait, FormatJackpotValue(values.miniJackpot));
    }

    private string FormatJackpotValue(string val)
    {
        if (string.IsNullOrEmpty(val)) return "$0.00";
        return val.StartsWith("$") ? val : "$" + val;
    }

    internal void UpdateBalanceDisplay()
    {
        SetTMPText(balanceText, balanceTextPortrait, "BALANCE : " + FormatAmount(gameManager.playerData.balance));
    }

    private void UpdateWinDisplay(double amount)
    {
        currentWinDisplayValue = amount;
        if (winAmountText) winAmountText.text = FormatAmount(amount);
        if (winAmountTextPortrait) winAmountTextPortrait.text = "WIN " + FormatAmount(amount);

        bool showWinText = amount > 0;

        if (showWinText)
        {
            SetGameObjectActive(goodLuckObject, goodLuckObjectPortrait, false);
            SetGameObjectActive(winTextObject, winTextObjectPortrait, true);
        }
        else
        {
            SetGameObjectActive(goodLuckObject, goodLuckObjectPortrait, true);
            SetGameObjectActive(winTextObject, winTextObjectPortrait, false);
        }
    }

    private void AnimateBalanceUpdate(double newBalance, double startBalance = -1f, float durationOverride = -1f)
    {
        if (balanceTween != null) balanceTween.Kill();
        hasOptimisticBalance = false;
        SetTMPText(balanceText, balanceTextPortrait, "BALANCE : " + FormatAmount(newBalance));
    }

    private void AnimateWinUpdate(double targetWin, float duration = 0.8f)
    {
        if (winTween != null) winTween.Kill();
        UpdateWinDisplay(targetWin);
    }

    #endregion

    #region Helper Methods

    private string FormatAmount(double amount)
    {
        return amount.ToString("0.###");
    }

    private void SetBetControlsEnabled(bool enabled)
    {
        SetButtonInteractable(betPlusButton, betPlusButtonPortrait, enabled);
        SetButtonInteractable(betMinusButton, betMinusButtonPortrait, enabled);
    }

    #endregion

    #region Dynamic Game Rules Updates

    private void UpdateScatterWheelPaytable()
    {
        if (scatterPaytableWheels == null) return;

        var wheels = gameManager?.gameConfig?.gngFeatures?.scatterWheel?.wheels;
        for (int reelIndex = 0; reelIndex < scatterPaytableWheels.Length; reelIndex++)
        {
            var labels = scatterPaytableWheels[reelIndex]?.segments;
            if (labels == null) continue;

            var values = wheels?.Find(wheel => wheel?.reelIndex == reelIndex)?.segments;
            for (int segmentIndex = 0; segmentIndex < labels.Length; segmentIndex++)
            {
                var label = labels[segmentIndex];
                if (label == null) continue;

                if (values == null || segmentIndex >= values.Count)
                {
                    label.text = "–";
                    continue;
                }

                double value = values[segmentIndex];
                if (label.spriteAsset != null && value >= 0 && !double.IsInfinity(value))
                    SpriteNumberText.Set(label, value.ToString("0.################", CultureInfo.InvariantCulture));
                else
                    label.text = value.ToString(CultureInfo.InvariantCulture);
            }
        }
    }

    private void UpdateGngPaytablePayouts()
    {
        var config = gameManager?.gameConfig;
        if (config?.gngFeatures == null || gameManager.currentBetAmount <= 0) return;

        double lineBet = gameManager.currentBetAmount;
        if (gngSymbolPayoutTexts != null && config.symbols != null)
        {
            for (int symbolId = 0; symbolId < gngSymbolPayoutTexts.Length; symbolId++)
            {
                var symbol = config.symbols.Find(entry => entry.id == symbolId);
                SetPaytablePayouts(gngSymbolPayoutTexts[symbolId], symbol?.multipliers, lineBet);
            }
        }

        // SymbolInfo is already sorted highest match first. Mixed Eyes comes from init in ascending order.
        SetPaytablePayouts(gngMixedEyesPayoutText, config.gngFeatures.mixedSevens?.payout, lineBet, ascending: true);
    }

    private static void SetPaytablePayouts(TMP_Text label, IReadOnlyList<double> multipliers, double lineBet, bool ascending = false)
    {
        if (label == null) return;
        if (multipliers == null || multipliers.Count == 0)
        {
            label.text = string.Empty;
            return;
        }

        var amounts = new string[multipliers.Count];
        for (int row = 0; row < amounts.Length; row++)
        {
            int index = ascending ? amounts.Length - 1 - row : row;
            amounts[row] = (multipliers[index] * lineBet).ToString("0.00#", CultureInfo.InvariantCulture);
        }
        label.text = string.Join("\n", amounts);
    }

    private void UpdateGameRulesDynamicTexts()
    {
        if (gameManager.gameConfig == null) return;

        if (totalLineCountText != null)
        {
            totalLineCountText.text = gameManager.gameConfig.paylineCount.ToString();
        }

    }

    #endregion

    #region Cleanup

    private void OnDestroy()
    {
        if (balanceTween != null) balanceTween.Kill();
        if (winTween != null) winTween.Kill();
        DOTween.KillAll();
    }

    #endregion

    #region Connection Popup Management

    private void OnExitButtonPressed()
    {
        if (popupManager != null)
        {
            popupManager.ShowExitGamePopup();
        }
        else if (gameManager != null)
        {
            gameManager.ExitGame();
        }
    }

    #endregion

    #region Ultra Wheel Controls

    private void OnWheelSpinClicked()
    {
        if (gameManager.TryRequestUltraMiniSpin()) return;

        AudioManager.Instance?.PlayButton();
        gameManager.TryRequestUltraWheelSpin();
    }

    private void OnUniversalWinTakeButtonClicked()
    {
        AudioManager.Instance?.PlayButton();
        gameManager.TryTakeUltraWheel();
    }

    #endregion
}
