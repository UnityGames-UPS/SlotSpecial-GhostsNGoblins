using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] internal SocketIOManager socketManager;
    [SerializeField] internal UIManager uiManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private SlotView slotView;
    [SerializeField, Tooltip("GNG Ultra Wheel controllers in backend wheel order.")]
    private WheelSpinController[] ultraWheelControllers;

    [Header("Ultra Wheel Stops")]
    [SerializeField, Min(0f), Tooltip("Minimum seconds from Start until the first selected Ultra Wheel finishes stopping.")]
    private float ultraWheelMinimumSpinTime = 1.15f;
    [SerializeField, Min(0.01f), Tooltip("Seconds between Ultra Wheel stops, in descending wheel order.")]
    private float ultraWheelStopInterval = 0.50f;
    [SerializeField, Min(0.05f), Tooltip("Seconds each selected wheel takes to slow down onto its winning wedge.")]
    private float ultraWheelSlowdownDuration = 1.50f;

    [Header("Spin Settings")]
    [SerializeField] private float normalSpinDuration = 3.5f;
    [SerializeField] private float turboSpinDuration = 2.0f;
    [SerializeField] private float quickSpinCycleDuration = 0.8f;

    [Header("Win Settings")]
    [SerializeField, Min(0f), Tooltip("Seconds from the start of a GNG win to balance settlement and control unlock or the next Autoplay spin.")]
    private float winSettlementDelay = 3f;

    internal GameConfig gameConfig;
    internal PlayerData playerData;
    internal SpinResult lastResult;
    internal bool HasPendingUltraWheelBonus => lastResult?.ultraWheel?.StartsBonus == true;

    internal GameState currentState;
    internal SpinSpeed currentSpinSpeed;

    internal int currentBetIndex;
    internal double currentBetAmount;

    internal bool isAutoPlaying;
    internal int autoPlayTotalRounds;
    internal int autoPlayRemainingRounds;


    internal bool isInitialized;
    internal bool initializationFailed;

    private Coroutine spinCoroutine;
    private Coroutine gngLossCoroutine;
    private Coroutine scatterWheelCoroutine;
    private Coroutine ultraWheelCoroutine;
    private ServerUltraWheelResult ultraWheelSelection;
    private double? ultraWheelFinalBalance;
    private double ultraWheelCashWin;
    private float ultraWheelSpinStartedAt;
    private bool stopRequested;

    #region Initialization

    private void Start()
    {
        currentState = GameState.Initializing;
        currentSpinSpeed = SpinSpeed.Normal;
        isInitialized = false;
        initializationFailed = false;
    }

    internal void OnInitDataReceived(GameConfig config, PlayerData player, List<List<int>> initialMatrix)
    {
        isInitialized = false;
        currentState = GameState.Initializing;
        gameConfig = config;
        playerData = player;
        currentBetIndex = playerData.currentBetIndex;
        UpdateBetAmount();

        if (initialMatrix != null && slotView != null)
        {
            slotView.SetInitialMatrix(initialMatrix);
        }

        InitializeUltraWheelLabels(config.gngFeatures?.ultraWheel);
        uiManager.OnGameInitialized();

        initializationFailed = false;
        isInitialized = true;
        currentState = GameState.Idle;
    }

    private void InitializeUltraWheelLabels(UltraWheelFeature feature)
    {
        if (feature?.enabled != true) return;

        if (feature.wheels == null || ultraWheelControllers == null ||
            ultraWheelControllers.Length != feature.wheels.Count)
        {
            throw new System.InvalidOperationException("Ultra Wheel data and scene controller counts differ.");
        }

        for (int i = 0; i < ultraWheelControllers.Length; i++)
        {
            var controller = ultraWheelControllers[i];
            if (controller == null)
            {
                throw new System.InvalidOperationException($"Ultra Wheel {i + 1} has no scene controller.");
            }

            controller.ApplyUltraWheelPrizes(feature.wheels[i]?.segments);
        }
    }

    #endregion

    #region Bet Management

    internal void IncreaseBet()
    {
        if (currentState != GameState.Idle || isAutoPlaying) return;
        if (gameConfig == null || gameConfig.availableBets == null || gameConfig.availableBets.Count == 0) return;

        int maxIndex = gameConfig.availableBets.Count - 1;
        int nextIndex = currentBetIndex + 1;
        if (nextIndex > maxIndex)
        {
            nextIndex = 0;
        }

        if (nextIndex == maxIndex)
        {
            AudioManager.Instance?.PlayMaxBetReached();
        }
        else
        {
            AudioManager.Instance?.PlayButton();
        }

        SetBetIndex(nextIndex);
    }

    internal void DecreaseBet()
    {
        if (currentState != GameState.Idle || isAutoPlaying) return;
        if (gameConfig == null || gameConfig.availableBets == null || gameConfig.availableBets.Count == 0) return;

        int maxIndex = gameConfig.availableBets.Count - 1;
        int nextIndex = currentBetIndex - 1;
        if (nextIndex < 0)
        {
            nextIndex = maxIndex;
        }

        if (nextIndex == maxIndex)
        {
            AudioManager.Instance?.PlayMaxBetReached();
        }
        else
        {
            AudioManager.Instance?.PlayButton();
        }

        SetBetIndex(nextIndex);
    }

    internal void SetBetIndex(int index)
    {
        currentBetIndex = index;
        UpdateBetAmount();
        uiManager.UpdateBetDisplay();
        if (slotView != null) slotView.OnBetChanged();
    }

    private void UpdateBetAmount()
    {
        currentBetAmount = gameConfig.availableBets[currentBetIndex];
    }

    #endregion

    #region Spin Control
    
    internal void RequestSpin()
    {
        if (currentState != GameState.Idle) return;
        if (!socketManager.isConnected) return;

        double totalPay = GetTotalPay();
        if (playerData.balance < totalPay)
        {
            if (popupManager != null)
            {
                popupManager.ShowInsufficientFundsError();
            }
            return;
        }

        StartSpin();
    }

    internal bool RequestStop()
    {
        if (isAutoPlaying)
        {
            if (currentState == GameState.Stopping)
                slotView?.TrySkipCuriosity();

            StopAutoPlay();
            return true;
        }

        if (currentState == GameState.Spinning && !stopRequested)
        {
            stopRequested = true;
        }
        else if (currentState != GameState.Stopping || slotView?.TrySkipCuriosity() != true)
        {
            return false;
        }

        uiManager.DisableSpinButtonDuringStop();
        return true;
    }

    private void StartSpin()
    {
        if (lastResult != null)
        {
            ProcessSpinResult();
        }

        lastResult = null;
        currentState = GameState.Spinning;
        stopRequested = false;

        playerData.balance = System.Math.Max(0, playerData.balance - GetTotalPay());

        uiManager.OnSpinStarted();

        if (slotView != null)
        {
            slotView.StartSpin();
        }

        socketManager.SendSpinRequest(currentBetIndex);

        if (spinCoroutine != null)
            StopCoroutine(spinCoroutine);
        spinCoroutine = StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        float spinDuration = GetSpinDuration();
        float elapsed = 0f;

        while (elapsed < spinDuration && !stopRequested)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Player pressed Stop manually — hold for 0.5s so the reels keep
        // spinning briefly before snapping, giving clear visual feedback.
        if (stopRequested)
        {
            yield return new WaitForSeconds(0.5f);
        }

        while (lastResult == null)
        {
            yield return null;
        }

        currentState = GameState.Stopping;

        if (slotView != null && lastResult.resultMatrix != null)
        {
            if (currentSpinSpeed == SpinSpeed.QuickSpin || stopRequested)
            {
                slotView.QuickStop(lastResult.resultMatrix);

                // Wait for the snap animation to settle before processing result
                float quickStopWaitTime = 0.5f;
                yield return new WaitForSeconds(quickStopWaitTime);

                if (slotView.IsSpinning())
                {
                    yield return new WaitUntil(() => !slotView.IsSpinning());
                }

                OnReelsStoppedComplete();
            }
            else
            {
                slotView.StopSpin(lastResult.resultMatrix, OnReelsStoppedComplete, lastResult.curiosityColumns);
            }
        }
        else
        {
            OnReelsStoppedComplete();
        }
    }

    private void OnReelsStoppedComplete()
    {
        bool startsUltraWheel = HasPendingUltraWheelBonus;
        if (startsUltraWheel && isAutoPlaying) StopAutoPlay();

        if (lastResult?.scatterWheel?.triggered == true)
        {
            currentState = GameState.ShowingWin;
            uiManager.DisableControlsDuringWinAnimation();
            scatterWheelCoroutine = StartCoroutine(PresentScatterWheel(lastResult));
            return;
        }

        if (startsUltraWheel)
        {
            BeginUltraWheel(lastResult.ultraWheel);
            return;
        }

        var result = lastResult;
        if (result == null) return;

        if (result.winAmount > 0)
        {
            currentState = GameState.ShowingWin;
            float duration = PresentGngLineWin(result);
            StartCoroutine(SettleGngWin(result, duration));
        }
        else
        {
            CompleteGngLoss(result);
        }
    }

    private IEnumerator PresentScatterWheel(SpinResult result)
    {
        if (slotView != null)
        {
            yield return slotView.ShowScatterWheels(result.scatterWheel.spins);
        }

        yield return uiManager.ShowScatterWheelPopup(result.scatterWheel.winInCash);

        if (result.ultraWheel?.StartsBonus == true)
        {
            scatterWheelCoroutine = null;
            BeginUltraWheel(result.ultraWheel);
            yield break;
        }

        if (result.winAmount > 0)
        {
            float lineWinDuration = PresentGngLineWin(result, allowAutoplayStop: false);
            if (lineWinDuration > 0f)
            {
                yield return new WaitForSeconds(lineWinDuration);
            }
        }
        else
        {
            slotView?.ClearFeatureWinOverlays();
        }

        scatterWheelCoroutine = null;
        if (currentState == GameState.ShowingWin && lastResult == result)
        {
            ProcessSpinResult();
        }
    }

    private void BeginUltraWheel(ServerUltraWheelResult trigger)
    {
        currentState = GameState.UltraWheelIntro;
        uiManager.DisableControlsDuringWinAnimation();
        ultraWheelSelection = null;
        ultraWheelFinalBalance = null;
        ultraWheelCoroutine = StartCoroutine(PresentUltraWheelTrigger(trigger));
    }

    private IEnumerator PresentUltraWheelTrigger(ServerUltraWheelResult trigger)
    {
        if (slotView != null)
        {
            yield return slotView.ShowUltraWheelTrigger(trigger.positions);
        }

        yield return uiManager.PresentUltraWheelIntroTitle();
        currentState = GameState.UltraWheelAwaitingMiniSpin;
        uiManager.ShowUltraMiniReelPrompt();
        ultraWheelCoroutine = null;
    }

    internal bool TryRequestUltraMiniSpin()
    {
        if (currentState != GameState.UltraWheelAwaitingMiniSpin) return false;
        if (!socketManager.isConnected) return true;

        currentState = GameState.UltraWheelMiniReels;
        AudioManager.Instance?.PlaySpinStart();
        uiManager.StartUltraMiniReels();
        ultraWheelCoroutine = StartCoroutine(FinishUltraMiniReels());
        socketManager.SendUltraWheelBonusRequest();
        return true;
    }

    internal void OnUltraWheelBonusResult(ServerUltraWheelResult result, double? serverBalance, double grandTotalWin)
    {
        if (currentState == GameState.UltraWheelSpinning && ultraWheelFinalBalance == null && result.HasWheelPayout)
        {
            ReceiveUltraWheelPayout(result, serverBalance, grandTotalWin);
            return;
        }

        if (currentState != GameState.UltraWheelMiniReels || ultraWheelSelection != null || !result.HasWheelSelection)
            return;

        if (!IsValidUltraWheelSelection(result.bonusStop))
        {
            AudioManager.Instance?.StopRoundSounds();
            popupManager?.ShowServerError("The server returned an invalid Ultra Wheel selection.");
            return;
        }
        ultraWheelSelection = result;
    }

    private static bool IsValidUltraWheelSelection(IReadOnlyList<int> selection)
    {
        if (selection == null || selection.Count == 0 || selection.Count > 3) return false;

        var selectedWheels = new HashSet<int>();
        foreach (int value in selection)
        {
            if (value < 1 || value > 3 || !selectedWheels.Add(value)) return false;
        }
        return true;
    }

    internal bool RejectUltraMiniSpin()
    {
        if (currentState != GameState.UltraWheelMiniReels || ultraWheelSelection != null) return false;

        if (ultraWheelCoroutine != null) StopCoroutine(ultraWheelCoroutine);
        ultraWheelCoroutine = null;
        currentState = GameState.UltraWheelAwaitingMiniSpin;
        uiManager.ShowUltraMiniReelLayout();
        uiManager.ShowUltraMiniReelPrompt();
        return true;
    }

    private IEnumerator FinishUltraMiniReels()
    {
        yield return new WaitUntil(() => ultraWheelSelection != null);
        yield return uiManager.PresentUltraMiniReelLanding(ultraWheelSelection.bonusStop);
        currentState = GameState.UltraWheelAwaitingWheelSpin;
        uiManager.SetUltraWheelStartInteractable(true);
        ultraWheelCoroutine = null;
    }

    internal bool TryRequestUltraWheelSpin()
    {
        if (currentState != GameState.UltraWheelAwaitingWheelSpin) return false;
        if (!socketManager.isConnected) return true;

        currentState = GameState.UltraWheelSpinning;
        uiManager.SetUltraWheelStartInteractable(false);
        AudioManager.Instance?.StartSpinLoop(this);
        ultraWheelSpinStartedAt = Time.time;
        foreach (int wheel in ultraWheelSelection.bonusStop)
        {
            ultraWheelControllers[wheel - 1].StartUltraSpin();
        }
        socketManager.SendUltraWheelBonusRequest();
        return true;
    }

    internal bool RejectUltraWheelSpin()
    {
        if (currentState != GameState.UltraWheelSpinning || ultraWheelFinalBalance != null) return false;

        AudioManager.Instance?.StopSpinLoop(this);
        foreach (int wheel in ultraWheelSelection.bonusStop)
        {
            ultraWheelControllers[wheel - 1].ResetUltraSpin();
        }
        currentState = GameState.UltraWheelAwaitingWheelSpin;
        uiManager.SetUltraWheelStartInteractable(true);
        return true;
    }

    private void ReceiveUltraWheelPayout(ServerUltraWheelResult result, double? serverBalance, double grandTotalWin)
    {
        if (!(result.winInCash is double winCash) || winCash < 0 || double.IsNaN(winCash) || double.IsInfinity(winCash) ||
            !(serverBalance is double balance) || double.IsNaN(balance) || double.IsInfinity(balance) ||
            !TryGetUltraWheelStops(result, out var stops))
        {
            AudioManager.Instance?.StopSpinLoop(this);
            popupManager?.ShowServerError("The server returned an invalid Ultra Wheel payout.");
            return;
        }

        ultraWheelFinalBalance = balance;
        ultraWheelCashWin = winCash;
        double roundWin = GetUltraRoundWin(lastResult, winCash);
        if (grandTotalWin > 0 && System.Math.Abs(grandTotalWin - winCash) > 0.000001 &&
            System.Math.Abs(grandTotalWin - roundWin) > 0.000001)
        {
            Debug.LogWarning("[Ultra Wheel] The reported total differs from the bonus payout and the combined round payout.");
        }
        ultraWheelCoroutine = StartCoroutine(PresentUltraWheelStops(stops));
    }

    private bool TryGetUltraWheelStops(ServerUltraWheelResult result,
        out List<(int wheelIndex, int visualSegment, double wedgeValue)> stops)
    {
        stops = new List<(int wheelIndex, int visualSegment, double wedgeValue)>();
        var selectedWheels = new HashSet<int>(ultraWheelSelection.bonusStop);
        int count = selectedWheels.Count;
        if (result.wheelIndex?.Count != count || result.sliceIndex?.Count != count ||
            result.wheelMultiplier?.Count != count) return false;

        for (int i = 0; i < count; i++)
        {
            int index = result.wheelIndex[i];
            if (index < 0 || index >= ultraWheelControllers.Length || !selectedWheels.Remove(index + 1))
                return false;

            double wedgeValue = result.wheelMultiplier[i];
            int visualSegment = ultraWheelControllers[index].FindUltraVisualSegment(result.sliceIndex[i]);
            if (visualSegment < 0 || wedgeValue < 0 || double.IsNaN(wedgeValue) || double.IsInfinity(wedgeValue))
                return false;

            stops.Add((index, visualSegment, wedgeValue));
        }
        stops.Sort((a, b) => b.wheelIndex.CompareTo(a.wheelIndex));
        return true;
    }

    private IEnumerator PresentUltraWheelStops(List<(int wheelIndex, int visualSegment, double wedgeValue)> stops)
    {
        float slowdown = Mathf.Max(0.05f, ultraWheelSlowdownDuration);
        float rollRemaining = ultraWheelMinimumSpinTime - slowdown - (Time.time - ultraWheelSpinStartedAt);
        if (rollRemaining > 0f) yield return new WaitForSeconds(rollRemaining);

        var prizes = new Dictionary<int, double>();
        int remainingStops = stops.Count;
        for (int i = 0; i < stops.Count; i++)
        {
            if (i > 0) yield return new WaitForSeconds(Mathf.Max(0.01f, ultraWheelStopInterval));

            var stop = stops[i];
            prizes.Add(stop.wheelIndex, stop.wedgeValue);
            ultraWheelControllers[stop.wheelIndex].LandUltraSpin(stop.visualSegment, slowdown, () => remainingStops--);
        }
        yield return new WaitUntil(() => remainingStops == 0);

        AudioManager.Instance?.StopSpinLoop(this);
        currentState = GameState.UltraWheelShowingPayout;
        yield return uiManager.ShowUltraWheelPayout(prizes, ultraWheelCashWin);
        yield return uiManager.ReturnFromUltraWheels();
        currentState = GameState.UltraWheelAwaitingTake;
        uiManager.EnableUltraWheelTake();
        ultraWheelCoroutine = null;
    }

    internal bool TryTakeUltraWheel()
    {
        if (currentState != GameState.UltraWheelAwaitingTake || ultraWheelFinalBalance == null) return false;

        AudioManager.Instance?.EndUltraWheelAudio();
        currentState = GameState.ShowingWin;
        ultraWheelCoroutine = StartCoroutine(FinishUltraWheelPayout(lastResult, ultraWheelFinalBalance.Value));
        return true;
    }

    private IEnumerator FinishUltraWheelPayout(SpinResult result, double serverBalance)
    {
        yield return uiManager.AnimateUltraWheelTake();

        uiManager.CloseUltraWheelViews();
        result.playerData.balance = serverBalance;
        result.grandTotalWin = GetUltraRoundWin(result, ultraWheelCashWin);
        ultraWheelFinalBalance = null;
        ultraWheelSelection = null;
        ultraWheelCoroutine = null;

        if (result.winAmount > 0)
        {
            float duration = PresentGngLineWin(result, allowAutoplayStop: false);
            StartCoroutine(SettleGngWin(result, duration));
        }
        else
        {
            ProcessSpinResult();
        }
    }

    private static double GetUltraRoundWin(SpinResult result, double ultraWin)
    {
        double scatterWin = result.scatterWheel?.triggered == true ? result.scatterWheel.winInCash : 0;
        return result.winAmount + scatterWin + ultraWin;
    }

    private void CompleteGngLoss(SpinResult result)
    {
        if (currentState != GameState.Stopping || gngLossCoroutine != null) return;

        if (!isAutoPlaying)
        {
            ProcessSpinResult();
            return;
        }

        playerData = result.playerData;
        uiManager.OnSpinStopping(result);
        gngLossCoroutine = StartCoroutine(SettleGngLossAfterDelay(result));
    }

    private IEnumerator SettleGngLossAfterDelay(SpinResult result)
    {
        yield return new WaitForSeconds(GetNextRoundDelay());

        gngLossCoroutine = null;
        if (currentState == GameState.Stopping && lastResult == result)
        {
            ProcessSpinResult();
        }
    }

    private float PresentGngLineWin(SpinResult result, bool allowAutoplayStop = true)
    {
        uiManager.OnGngWinPresentationStarted(result.winAmount, allowAutoplayStop);
        float duration = slotView != null
            ? slotView.ShowGngWin(result.winLines, result.winAmount, result.wildMultipliersByPosition)
            : 0f;
        return Mathf.Max(winSettlementDelay, duration);
    }

    private IEnumerator SettleGngWin(SpinResult result, float duration)
    {
        if (duration > 0f)
        {
            yield return new WaitForSeconds(duration);
        }

        if (currentState == GameState.ShowingWin && lastResult == result)
        {
            ProcessSpinResult();
        }
    }

    private float GetNextRoundDelay() => currentSpinSpeed == SpinSpeed.QuickSpin ? 0.3f : 0.5f;

    private float GetSpinDuration()
    {
        return currentSpinSpeed switch
        {
            SpinSpeed.Normal => normalSpinDuration,
            SpinSpeed.Turbo => turboSpinDuration,
            SpinSpeed.QuickSpin => quickSpinCycleDuration,
            _ => normalSpinDuration
        };
    }

    internal void OnSpinResultReceived(SpinResult result)
    {
        lastResult = result;
    }

    private void ProcessSpinResult()
    {
        playerData = lastResult.playerData;

        // The Ultra Wheel round already displayed each win as it was presented.
        uiManager.OnSpinCompleted(HasPendingUltraWheelBonus ? null : lastResult);

        lastResult = null;

        if (isAutoPlaying)
        {
            if (autoPlayTotalRounds != -1)
            {
                autoPlayRemainingRounds--;
            }

            uiManager.UpdateAutoPlayCount();

            if (autoPlayTotalRounds != -1 && autoPlayRemainingRounds <= 0)
            {
                currentState = GameState.Idle;
                StopAutoPlay();
            }
            else
            {
                // Before requesting the next spin, verify the player can still afford it.
                // If not, stop autoplay (restores all UI) then show the popup.
                double totalPay = GetTotalPay();
                if (playerData.balance < totalPay)
                {
                    currentState = GameState.Idle;
                    StopAutoPlay();
                    if (popupManager != null) popupManager.ShowInsufficientFundsError();
                }
                else
                {
                    currentState = GameState.Idle;
                    RequestSpin();
                }
            }
        }
        else
        {
            currentState = GameState.Idle;
        }
    }

    #endregion

    #region Spin Speed Control

    internal void SetSpinSpeed(SpinSpeed speed)
    {
        currentSpinSpeed = speed;
    }

    #endregion



    #region Auto Play

    internal void StartAutoPlay(int rounds)
    {
        if (currentState != GameState.Idle) return;

        // Check balance BEFORE locking any UI — if insufficient, show popup and bail.
        double totalPay = GetTotalPay();
        if (playerData.balance < totalPay)
        {
            if (popupManager != null) popupManager.ShowInsufficientFundsError();
            return;
        }

        isAutoPlaying = true;
        autoPlayTotalRounds = rounds;
        autoPlayRemainingRounds = rounds;

        uiManager.OnAutoPlayStarted();
        RequestSpin();
    }

    internal void StopAutoPlay()
    {
        isAutoPlaying = false;
        autoPlayRemainingRounds = 0;

        uiManager.OnAutoPlayStopped();
    }

    #endregion

    #region Connection Events

    internal void OnDisconnected()
    {
        AudioManager.Instance?.StopRoundSounds();
        if (spinCoroutine != null)
        {
            StopCoroutine(spinCoroutine);
            spinCoroutine = null;
        }

        if (gngLossCoroutine != null)
        {
            StopCoroutine(gngLossCoroutine);
            gngLossCoroutine = null;
            lastResult = null;
        }

        if (scatterWheelCoroutine != null)
        {
            StopCoroutine(scatterWheelCoroutine);
            scatterWheelCoroutine = null;
            uiManager.HideScatterWheelPopup();
            slotView?.ClearFeatureWinOverlays();
        }

        if (HasPendingUltraWheelBonus)
        {
            if (ultraWheelCoroutine != null) StopCoroutine(ultraWheelCoroutine);
            ultraWheelCoroutine = null;
            ultraWheelSelection = null;
            ultraWheelFinalBalance = null;
            uiManager.CloseUltraWheelViews();
            slotView?.ClearFeatureWinOverlays();
            lastResult = null;
        }

        if (isAutoPlaying)
        {
            StopAutoPlay();
        }

        currentState = GameState.Idle;
        // Note: The disconnection popup is shown by SocketIOManager.OnSocketDisconnected()
        // to avoid duplicates. GameManager only cleans up state here.
    }

    private void OnDisable()
    {
        AudioManager.Instance?.StopSpinLoop(this);
    }

    internal void ExitGame()
    {
        socketManager.CloseSocket();

    }

    #endregion

    #region Helper Methods

    internal double GetTotalPay()
    {
        var totalBets = gameConfig?.totalBets;
        if (totalBets != null && currentBetIndex >= 0 && currentBetIndex < totalBets.Count)
        {
            return totalBets[currentBetIndex];
        }

        double divisor = (gameConfig != null && gameConfig.creditDivisor > 0) ? gameConfig.creditDivisor : 25;
        return currentBetAmount * divisor;
    }

    internal bool CanAffordBet()
    {
        double totalPay = GetTotalPay();
        return playerData.balance >= totalPay;
    }

    internal bool IsSpinning()
    {
        return currentState == GameState.Spinning || currentState == GameState.Stopping;
    }

    #endregion
}
