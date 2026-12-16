using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Spine.Unity;

public class SlotView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Symbol Sprites - Assign by Name")]
    [SerializeField] private Sprite spriteOrangeEye;         // ID: 0
    [SerializeField] private Sprite spriteBlueEye;           // ID: 1
    [SerializeField] private Sprite spritePurpleEye;         // ID: 2
    [SerializeField] private Sprite spriteGreenEye;          // ID: 3
    [SerializeField] private Sprite spriteRedEye;            // ID: 4
    [SerializeField] private Sprite spriteMummy;             // ID: 5
    [SerializeField] private Sprite spriteGhost;             // ID: 6
    [SerializeField] private Sprite spriteFrankenstein;      // ID: 7
    [SerializeField] private Sprite spriteBat;               // ID: 8
    [SerializeField] private Sprite spriteWild;              // ID: 9
    [SerializeField] private Sprite spriteTempleRiches;      // ID: 10
    [SerializeField] private Sprite spriteScatterWheel;      // ID: 11
    [SerializeField] private Sprite spriteUltraWheel;        // ID: 12

    // Internal array built from named sprites
    private Sprite[] symbolSprites;

    [Header("Symbol Win Animations")]
    [SerializeField] private List<Sprite> orangeEyeWinFrames;
    [SerializeField] private List<Sprite> blueEyeWinFrames;
    [SerializeField] private List<Sprite> purpleEyeWinFrames;
    [SerializeField] private List<Sprite> greenEyeWinFrames;
    [SerializeField] private List<Sprite> redEyeWinFrames;
    [SerializeField] private List<Sprite> ghostWinFrames;
    [SerializeField] private List<Sprite> templeRichesWinFrames;

    [Header("Spine Symbol Win Animations")]
    [SerializeField] private SkeletonGraphic mummyWinAnimationPrefab;
    [SerializeField] private SkeletonGraphic frankensteinWinAnimationPrefab;
    [SerializeField] private SkeletonGraphic batWinAnimationPrefab;
    [SerializeField] private SkeletonGraphic ultraWheelTriggerAnimationPrefab;

    [Header("Win Animation Sprite Arrays")]
    [Tooltip("Animation sprite arrays for symbols. USpin = ID 11")]
    [SerializeField] private List<Sprite> animSpritesUSpin;           // ID: 11

    // Internal array of animation sprite lists
    private List<Sprite>[] animationSpriteArrays;

    [Header("Wild Multiplier Animations")]
    [SerializeField, Tooltip("Looping 2x Wild sprite frames, in playback order.")]
    private List<Sprite> wild2xFrames;
    [SerializeField, Tooltip("Looping 3x Wild sprite frames, in playback order.")]
    private List<Sprite> wild3xFrames;
    [SerializeField, Tooltip("Looping 4x Wild sprite frames, in playback order.")]
    private List<Sprite> wild4xFrames;
    [SerializeField, Tooltip("Looping 5x Wild sprite frames, in playback order.")]
    private List<Sprite> wild5xFrames;

    [Header("Ultra Wheel Trigger")]
    [SerializeField, Min(0f), Tooltip("Seconds to animate the Ultra Wheel trigger symbols and their win boxes before the bonus intro.")]
    private float ultraWheelTriggerDuration = 1f;

    [Header("Scatter Wheel")]
    [SerializeField] private ScatterWheelView scatterWheelPrefab;
    [SerializeField, Tooltip("Scatter symbol intro frames in playback order.")]
    private List<Sprite> scatterIntroFrames;
    [SerializeField, Min(1f), Tooltip("Frames per second for the one-shot Scatter symbol intro.")]
    private float scatterIntroFps = 24f;
    [SerializeField, Min(0f), Tooltip("Seconds for the symbol and wheel crossfades.")]
    private float scatterFadeDuration = 0.20f;
    [SerializeField, Min(0f), Tooltip("Seconds from each wheel's own start until its numbers appear.")]
    private float scatterNumberRevealDelay = 0.50f;
    [SerializeField, Min(1f), Tooltip("Target scale relative to each wheel prefab's starting size. 1.15 is 115%.")]
    private float scatterWheelTargetScale = 1.15f;
    [SerializeField, Min(0f), Tooltip("Seconds for a wheel to grow after its numbers appear.")]
    private float scatterWheelGrowDuration = 0.25f;
    [SerializeField, Min(0.01f), Tooltip("Seconds reserved for each wheel to slow down before landing.")]
    private float scatterMinimumSlowdownDuration = 0.60f;
    [SerializeField, Min(0.01f), Tooltip("Seconds between consecutive wheel starts and between consecutive wheel stops.")]
    private float scatterStopInterval = 0.35f;
    [SerializeField, Min(0), Tooltip("Extra full revolutions before landing.")]
    private int scatterExtraTurns = 2;
    [SerializeField, Min(0f), Tooltip("Seconds for the winning number to fly to the wheel center.")]
    private float scatterPrizeTravelDuration = 0.35f;
    [SerializeField, Min(0f), Tooltip("Seconds for one half of the prize text opacity pulse.")]
    private float scatterPrizePulseDuration = 0.35f;

    [Header("Reel Containers")]
    [SerializeField] private Transform[] reelTransforms;

    [Header("Reel Images - 7 images per reel")]
    [SerializeField] private List<ReelImages> reelImagesList;

    [Header("Spin Settings")]
    [SerializeField] private float symbolHeight = 100f;
    [SerializeField] private float spinSpeed = 2000f;
    [SerializeField] private float reelStartStagger = 0.08f;
    [SerializeField] private float reelStopStagger = 0.12f;

    [Header("Animation Settings - Casino Style")]
    [SerializeField] private float anticipationUpDistance = 20f;
    [SerializeField] private float anticipationUpDuration = 0.12f;

    [Header("Win Animation Settings")]
    [SerializeField] private float winPopDuration = 0.4f;
    [SerializeField] private int winPopRepeat = 3;


    [Header("Curiosity Reels")]
    [SerializeField, Min(0f), Tooltip("Extra seconds for each marked reel to spin in Normal and Turbo.")]
    private float curiosityExtraSpinTime = 1f;
    [SerializeField, Tooltip("Stationary Spine outlines indexed by reel, left to right.")]
    private SkeletonGraphic[] curiosityReelEffects = new SkeletonGraphic[5];

    [Header("Stop Animation Settings")]
    [SerializeField] private float stopOvershootDistance = 50f;
    [SerializeField] private float stopOvershootDuration = 0.20f;
    [SerializeField] private float stopSettleDuration = 0.30f;

    [Header("Quick Spin Settings")]
    [SerializeField] private float quickStopStagger = 0.06f;
    [SerializeField] private float quickStopOvershoot = 20f;
    [SerializeField] private float quickStopDuration = 0.2f;
    [SerializeField] private int minSpinCyclesBeforeStop = 3;


    // TODO: Remove the unused winAnimationDuration field during legacy cleanup.
    // Review the remaining three fields when retiring the fallback win, free-spin,
    // and reel-stop animation paths that still reference them.
    [Header("Win Animation Settings")]
    [SerializeField] private float winAnimationDuration = 3.0f; // Total duration each win symbol animation plays
    [SerializeField] private float winSymbolLoopDuration = 1.5f;
    [SerializeField] private int winSymbolLoopCount = 3;
    [Tooltip("Delay between enabling winBox overlay and starting the ImageAnimation - for sync timing")]
    [SerializeField] private float winLineBoxToAnimationDelay = 0.05f;

    [Header("Phase 1 Total Win Presentation")]
    [SerializeField] private TMPro.TMP_Text phase1TotalWinText;
    [SerializeField, Min(0f), Tooltip("Seconds for the combined line-win count-up in manual spins and Autoplay.")]
    private float winCountUpDuration = 2.09f;

    [Header("WinLineText Pop-In")]
    [SerializeField, Min(0f), Tooltip("Scale when the combined win text first appears. 1 is normal size.")]
    private float winTextStartScale = 0f;
    [SerializeField, Min(0f), Tooltip("Scale at the end of the grow phase. 1.2 is 120% of normal size.")]
    private float winTextOvershootScale = 1.2f;
    [SerializeField, Min(0f), Tooltip("Scale after the animation settles. 1 is normal size.")]
    private float winTextSettledScale = 1f;
    [SerializeField, Min(0f), Tooltip("Seconds to grow from the start scale to the overshoot scale.")]
    private float winTextGrowDuration = 0.15f;
    [SerializeField, Min(0f), Tooltip("Seconds to move from the overshoot scale to the settled scale.")]
    private float winTextSettleDuration = 0.10f;

    [Header("Win Box Overlays — Col 0..4  (each has 3 rows: 0=top .. 2=bottom)")]
    [SerializeField] private ColumnOverlays[] winBoxColumns = new ColumnOverlays[5];

    [Header("Win Dimming")]
    [SerializeField, Tooltip("Reel cell covers ordered left to right, starting at the top row.")]
    private Image[] winDimCovers = new Image[15];
    [SerializeField, Range(0f, 1f), Tooltip("Opacity of the gray covers over non-winning cells.")]
    private float dimStrength = 0.75f;
    [SerializeField, Tooltip("Render layer for winning symbol animations above the gray covers.")]
    private RectTransform winSymbolOverlay;

    [Header("Win Animation Objects — Col 0..4  (each has 3 rows, contains ImageAnimation component)")]
    [Tooltip("GameObject references for win animations. Each should have an ImageAnimation component attached.")]
    [SerializeField] private ColumnOverlays[] winAnimationColumns = new ColumnOverlays[5];


    [Header("Symbol Info Card")]
    [SerializeField] private SymbolInfoCard symbolInfoCard;


    private float middlePosition = 0f;
    private float cycleDistance;


    private List<Tween> spinTweens = new List<Tween>();
    private List<Tween> winTweens = new List<Tween>();
    private List<int> reelCycleCount = new List<int>();
    private Coroutine winAnimationCoroutine;
    private readonly List<ScatterWheelView> activeScatterWheels = new List<ScatterWheelView>();
    private readonly List<SkeletonGraphic> activeSpineWinAnimations = new List<SkeletonGraphic>();
    private readonly Dictionary<RectTransform, (Transform parent, int siblingIndex, Vector3 anchoredPosition)> winAnimationParents =
        new Dictionary<RectTransform, (Transform parent, int siblingIndex, Vector3 anchoredPosition)>();


    internal List<List<int>> currentDisplayMatrix;

    private bool isSpinning;

    #region Initialization

    private void Awake()
    {
        BuildSymbolSpriteArray();
        InitializeReels();
    }

    private void Start()
    {
        if (symbolSprites == null || symbolSprites.Length == 0)
        {
            BuildSymbolSpriteArray();
        }
        DisableAllOverlays();
        SetupSymbolButtons();
    }

    private void DisableAllOverlays()
    {
        foreach (var outline in curiosityReelEffects)
        {
            if (outline != null) outline.gameObject.SetActive(false);
        }
        DisableColumns(winBoxColumns);
        DisableColumns(winAnimationColumns);
        UpdateWinDimming(null);
        HidePhase1TotalWinText();
        if (symbolInfoCard) symbolInfoCard.HideCard();
    }

    private void SetupSymbolButtons()
    {
        if (reelImagesList == null) return;
        for (int col = 0; col < reelImagesList.Count; col++)
        {
            var reel = reelImagesList[col];
            if (reel == null || reel.images == null) continue;
            int visibleStartIndex = 2;
            int rowCount = 3;
            for (int row = 0; row < rowCount; row++)
            {
                int imageIndex = visibleStartIndex + row;
                if (imageIndex < reel.images.Count && reel.images[imageIndex] != null)
                {
                    Image img = reel.images[imageIndex];
                    SymbolButtonHandler btnHandler = img.GetComponent<SymbolButtonHandler>();
                    if (btnHandler == null)
                    {
                        btnHandler = img.gameObject.AddComponent<SymbolButtonHandler>();
                    }
                    btnHandler.Init(col, row, this);
                }
            }
        }
    }

    internal void HideSymbolInfoCard()
    {
        if (symbolInfoCard != null) symbolInfoCard.HideCard();
    }

    internal void OnBetChanged()
    {
        if (symbolInfoCard != null && symbolInfoCard.gameObject.activeSelf)
        {
            symbolInfoCard.RefreshCard(gameManager);
        }
    }

    internal void OnSymbolClicked(int col, int row, RectTransform symbolRect)
    {
        if (isSpinning)
        {
            if (symbolInfoCard != null) symbolInfoCard.HideCard();
            return;
        }

        if (currentDisplayMatrix == null || col >= currentDisplayMatrix.Count || row >= currentDisplayMatrix[col].Count)
        {
            return;
        }

        int symbolId = currentDisplayMatrix[col][row];
        if (symbolInfoCard != null)
        {
            symbolInfoCard.ShowCard(symbolId, col, row, symbolRect, gameManager);
        }
    }

    private static void DisableColumns(ColumnOverlays[] cols)
    {
        if (cols == null) return;
        foreach (var col in cols)
            if (col?.rows != null)
                foreach (var go in col.rows)
                    if (go) go.SetActive(false);
    }

    private static GameObject WinBox(ColumnOverlays[] cols, int col, int row)
        => (col >= 0 && col < cols?.Length && cols[col]?.rows != null && row >= 0 && row < cols[col].rows.Length)
            ? cols[col].rows[row] : null;

    private void BuildSymbolSpriteArray()
    {
        // Build the symbol sprite array from named sprite fields
        symbolSprites = new Sprite[13];
        symbolSprites[0] = spriteOrangeEye;
        symbolSprites[1] = spriteBlueEye;
        symbolSprites[2] = spritePurpleEye;
        symbolSprites[3] = spriteGreenEye;
        symbolSprites[4] = spriteRedEye;
        symbolSprites[5] = spriteMummy;
        symbolSprites[6] = spriteGhost;
        symbolSprites[7] = spriteFrankenstein;
        symbolSprites[8] = spriteBat;
        symbolSprites[9] = spriteWild;
        symbolSprites[10] = spriteTempleRiches;
        symbolSprites[11] = spriteScatterWheel;
        symbolSprites[12] = spriteUltraWheel;

        // Validate
        for (int i = 0; i < symbolSprites.Length; i++)
        {
            if (symbolSprites[i] == null)
            {
                Debug.LogError($"[SlotView] Symbol sprite at index {i} is not assigned in inspector!");
            }
        }

        // Build the animation sprite arrays
        animationSpriteArrays = new List<Sprite>[13];
        animationSpriteArrays[0] = orangeEyeWinFrames;
        animationSpriteArrays[1] = blueEyeWinFrames;
        animationSpriteArrays[2] = purpleEyeWinFrames;
        animationSpriteArrays[3] = greenEyeWinFrames;
        animationSpriteArrays[4] = redEyeWinFrames;
        animationSpriteArrays[6] = ghostWinFrames;
        animationSpriteArrays[10] = templeRichesWinFrames;
        // Feature animations follow their symbol IDs.
        animationSpriteArrays[11] = animSpritesUSpin;
    }

    private void InitializeReels()
    {
        cycleDistance = symbolHeight;
        middlePosition = 0f;

        int rowCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;

        currentDisplayMatrix = new List<List<int>>();
        for (int col = 0; col < 5; col++)
        {
            var defaultCol = new List<int>();
            for (int r = 0; r < rowCount; r++)
            {
                defaultCol.Add(0);
            }
            currentDisplayMatrix.Add(defaultCol);
            reelCycleCount.Add(0);
        }
    }

    internal void SetInitialMatrix(List<List<int>> matrix)
    {
        if (matrix == null || matrix.Count != 5) return;

        int rowCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;

        for (int col = 0; col < 5; col++)
        {
            if (matrix[col].Count != rowCount) return;
        }

        currentDisplayMatrix = matrix;

        for (int col = 0; col < 5; col++)
        {
            SetReelSymbols(col, matrix[col], true);
        }
    }

    #endregion

    #region Symbol Display

    private void SetReelSymbols(int columnIndex, List<int> visibleSymbolIds, bool isInitial = false)
    {
        if (columnIndex >= reelImagesList.Count)
        {
            Debug.LogError($"SetReelSymbols: Invalid column index {columnIndex}, max is {reelImagesList.Count - 1}");
            return;
        }

        int rowCount = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;

        if (visibleSymbolIds == null || visibleSymbolIds.Count != rowCount)
        {
            Debug.LogError($"SetReelSymbols: Invalid visibleSymbolIds count {visibleSymbolIds?.Count}, expected {rowCount}");
            return;
        }

        var reel = reelImagesList[columnIndex];

        if (reel.images == null || reel.images.Count != 7)
        {
            Debug.LogError($"SetReelSymbols: Reel {columnIndex} has invalid image count {reel.images?.Count}, expected 7");
            return;
        }

        int visibleStartIndex = 2;
        for (int row = 0; row < rowCount; row++)
        {
            int imageIndex = visibleStartIndex + row;
            if (imageIndex < reel.images.Count)
            {
                int symbolId = visibleSymbolIds[row];
                reel.images[imageIndex].sprite = GetSymbolSprite(symbolId);
            }
        }

        for (int i = 0; i < visibleStartIndex; i++)
        {
            reel.images[i].sprite = GetSymbolSprite(Random.Range(0, 10));
        }

        for (int i = visibleStartIndex + rowCount; i < reel.images.Count; i++)
        {
            reel.images[i].sprite = GetSymbolSprite(Random.Range(0, 10));
        }

        if (isInitial && reelTransforms[columnIndex] != null)
        {
            reelTransforms[columnIndex].localPosition = new Vector3(
                reelTransforms[columnIndex].localPosition.x,
                middlePosition,
                0
            );
        }
    }

    private Sprite GetSymbolSprite(int symbolId)
    {
        if (symbolSprites == null || symbolSprites.Length == 0)
        {
            BuildSymbolSpriteArray();
        }

        if (symbolSprites == null || symbolSprites.Length == 0)
        {
            Debug.LogError("[SlotView] symbolSprites array is null or empty after BuildSymbolSpriteArray!");
            return null;
        }

        // Validate symbolId range (0-12)
        if (symbolId < 0 || symbolId >= symbolSprites.Length)
        {
            Debug.LogWarning($"[SlotView] Invalid symbolId {symbolId}, using default sprite 0. Total sprites: {symbolSprites.Length}");
            return symbolSprites[0];
        }

        if (symbolSprites[symbolId] == null)
        {
            Debug.LogError($"[SlotView] Symbol sprite for ID {symbolId} is null!");
            return symbolSprites[0];
        }

        return symbolSprites[symbolId];
    }

    #endregion

    #region Spin Animation

    internal void StartSpin()
    {
        if (isSpinning) return;

        if (symbolInfoCard != null) symbolInfoCard.HideCard();

        isSpinning = true;
        KillAllTweens();
        var audio = AudioManager.Instance;
        audio?.ResetLandingSoundCount();
        audio?.StartSpinLoop(this);

        DisableAllOverlays();

        for (int i = 0; i < reelCycleCount.Count; i++)
        {
            reelCycleCount[i] = 0;
        }

        for (int col = 0; col < 5; col++)
        {
            StartReelCycleWithDelay(col, col * reelStartStagger);
        }
    }

    private void StartReelCycleWithDelay(int columnIndex, float delay)
    {
        if (columnIndex >= reelTransforms.Length) return;

        Transform slotTransform = reelTransforms[columnIndex];

        Sequence startSequence = DOTween.Sequence();

        if (delay > 0)
        {
            startSequence.AppendInterval(delay);
        }

        startSequence.Append(
            slotTransform.DOLocalMoveY(middlePosition + anticipationUpDistance, anticipationUpDuration)
                .SetEase(Ease.OutQuad)
        );

        startSequence.Append(
            slotTransform.DOLocalMoveY(middlePosition, anticipationUpDuration * 0.5f)
                .SetEase(Ease.InQuad)
        );

        startSequence.OnComplete(() => {
            if (isSpinning)
            {
                StartReelCycle(columnIndex);
            }
        });

        startSequence.Play();

        if (spinTweens.Count <= columnIndex)
            spinTweens.Add(startSequence);
        else
            spinTweens[columnIndex] = startSequence;
    }

    private void StartReelCycle(int columnIndex)
    {
        if (columnIndex >= reelTransforms.Length) return;
        if (!isSpinning) return;

        Transform slotTransform = reelTransforms[columnIndex];

        slotTransform.localPosition = new Vector3(slotTransform.localPosition.x, middlePosition, 0);

        float currentSpeed = spinSpeed;

        float cycleDuration = symbolHeight / currentSpeed;

        Sequence cycleSequence = DOTween.Sequence();

        cycleSequence.Append(
            slotTransform.DOLocalMoveY(middlePosition - symbolHeight, cycleDuration)
                .SetEase(Ease.Linear)
        );

        cycleSequence.OnComplete(() => {
            if (isSpinning)
            {
                CycleReelSymbols(columnIndex);

                if (columnIndex < reelCycleCount.Count)
                {
                    reelCycleCount[columnIndex]++;
                }

                StartReelCycle(columnIndex);
            }
        });

        cycleSequence.Play();

        if (spinTweens.Count <= columnIndex)
            spinTweens.Add(cycleSequence);
        else
            spinTweens[columnIndex] = cycleSequence;
    }

    private void CycleReelSymbols(int columnIndex)
    {
        var reel = reelImagesList[columnIndex];
        if (reel.images == null || reel.images.Count != 7) return;

        for (int i = 6; i > 0; i--)
        {
            reel.images[i].sprite = reel.images[i - 1].sprite;
        }

        reel.images[0].sprite = GetSymbolSprite(Random.Range(0, 10));
    }

    #endregion

    #region Stop Spin

    internal void StopSpin(List<List<int>> resultMatrix, System.Action onComplete, List<int> curiosityColumns = null)
    {
        if (!isSpinning)
        {
            currentDisplayMatrix = resultMatrix;
            for (int col = 0; col < 5; col++)
            {
                SetReelSymbols(col, resultMatrix[col], false);
            }
            onComplete?.Invoke();
            return;
        }

        StartCoroutine(StopSpinSequence(resultMatrix, onComplete, false, curiosityColumns));
    }

    private IEnumerator StopSpinSequence(List<List<int>> resultMatrix, System.Action onComplete, bool isQuickStop,
        List<int> curiosityColumns = null)
    {
        currentDisplayMatrix = resultMatrix;

        while (true)
        {
            bool allReelsReady = true;
            for (int col = 0; col < 5; col++)
            {
                if (reelCycleCount[col] < minSpinCyclesBeforeStop)
                {
                    allReelsReady = false;
                    break;
                }
            }

            if (allReelsReady) break;
            yield return null;
        }

        const int reelCount = 5;
        float stagger = isQuickStop ? quickStopStagger : reelStopStagger;
        float curiosityTime = isQuickStop ? 0f : Mathf.Max(0f, curiosityExtraSpinTime);
        if (curiosityTime > 0f && curiosityColumns != null)
        {
            int firstColumn = reelCount;
            int lastColumn = -1;
            foreach (int reel in curiosityColumns)
            {
                if (reel < 1 || reel > reelCount) continue;
                firstColumn = Mathf.Min(firstColumn, reel - 1);
                lastColumn = Mathf.Max(lastColumn, reel - 1);
            }
            if (lastColumn >= 0)
            {
                float landingTime = lastColumn * stagger + curiosityTime + stopOvershootDuration + stopSettleDuration;
                AudioManager.Instance?.ScheduleTension(firstColumn * stagger, landingTime);
            }
        }

        int reelsRemaining = reelCount;
        for (int col = 0; col < reelCount; col++)
        {
            float delay = col * stagger;
            float extraSpinTime = curiosityColumns?.Contains(col + 1) == true ? curiosityTime : 0f;
            StartCoroutine(StopSingleReel(col, resultMatrix[col], delay, extraSpinTime, isQuickStop,
                () => reelsRemaining--));
            if (isQuickStop && col == 0)
            {
                var landedSymbols = new HashSet<int>();
                for (int reel = 0; reel < reelCount; reel++)
                {
                    landedSymbols.UnionWith(resultMatrix[reel]);
                }
                PlayLandingSounds(landedSymbols, reelNumber: null);
            }
        }

        yield return new WaitUntil(() => reelsRemaining == 0);
        isSpinning = false;
        AudioManager.Instance?.StopSpinLoop(this);
        AudioManager.Instance?.StopTension();

        onComplete?.Invoke();
    }

    private IEnumerator StopSingleReel(int columnIndex, List<int> targetSymbols, float delay, float extraSpinTime,
        bool isQuickStop, System.Action onComplete)
    {
        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }

        SkeletonGraphic outline = null;
        if (extraSpinTime > 0f)
        {
            outline = PlayCuriosityOutline(columnIndex, extraSpinTime);
            yield return new WaitForSeconds(extraSpinTime);
        }

        if (columnIndex < spinTweens.Count && spinTweens[columnIndex] != null)
        {
            spinTweens[columnIndex].Kill();
        }

        Transform slotTransform = reelTransforms[columnIndex];

        SetReelSymbols(columnIndex, targetSymbols, false);

        if (!isQuickStop)
            PlayLandingSounds(targetSymbols, columnIndex + 1);

        float currentY = slotTransform.localPosition.y;
        float targetY = middlePosition;
        float offset = (currentY - targetY) % cycleDistance;
        if (offset < 0) offset += cycleDistance;

        slotTransform.localPosition = new Vector3(
            slotTransform.localPosition.x,
            targetY + offset,
            0
        );

        float overshoot = isQuickStop ? quickStopOvershoot : stopOvershootDistance;
        float overshootDuration = isQuickStop ? quickStopDuration * 0.3f : stopOvershootDuration;
        float settleDuration = isQuickStop ? quickStopDuration * 0.7f : stopSettleDuration;
        Sequence stopSequence = DOTween.Sequence();
        stopSequence.Append(
            slotTransform.DOLocalMoveY(middlePosition - overshoot, overshootDuration)
                .SetEase(Ease.OutQuad)
        );
        stopSequence.Append(
            slotTransform.DOLocalMoveY(middlePosition, settleDuration)
                .SetEase(Ease.InOutQuad)
        );
        stopSequence.OnComplete(() =>
        {
            if (outline != null) outline.gameObject.SetActive(false);
            PlayStopAnimationsForColumn(columnIndex);
            onComplete?.Invoke();
        });
        spinTweens[columnIndex] = stopSequence;
    }

    private void PlayLandingSounds(ICollection<int> symbols, int? reelNumber)
    {
        var config = gameManager?.gameConfig;
        var scatter = config?.gngFeatures?.scatterWheel;
        var ultraWheel = config?.gngFeatures?.ultraWheel;
        int wildId = config?.gngFeatures?.wild?.symbolId ?? config?.wildSymbolId ?? 9;
        AudioManager.Instance?.PlayReelLanding(
            scatter?.enabled == true && symbols.Contains(scatter.symbolId),
            ultraWheel?.enabled == true && symbols.Contains(ultraWheel.symbolId),
            symbols.Contains(wildId),
            reelNumber);
    }

    private SkeletonGraphic PlayCuriosityOutline(int columnIndex, float duration)
    {
        if (columnIndex >= curiosityReelEffects.Length) return null;
        var outline = curiosityReelEffects[columnIndex];
        if (outline == null) return null;

        outline.Initialize(false);
        var skeleton = outline.Skeleton;
        var clip = skeleton?.Data.FindAnimation(outline.startingAnimation);
        if (clip == null || clip.Duration <= 0f) return null;

        outline.gameObject.SetActive(true);
        var state = outline.AnimationState;
        state.ClearTracks();
        skeleton.SetToSetupPose();
        state.SetAnimation(0, clip, false).TimeScale = clip.Duration / duration;
        return outline;
    }

    #endregion

    #region Quick Spin

    internal void QuickStop(List<List<int>> resultMatrix, System.Action onComplete = null)
    {
        if (!isSpinning)
        {
            currentDisplayMatrix = resultMatrix;
            for (int col = 0; col < 5; col++)
            {
                if (col < reelTransforms.Length)
                {
                    SetReelSymbols(col, resultMatrix[col], false);
                    reelTransforms[col].localPosition = new Vector3(
                        reelTransforms[col].localPosition.x,
                        middlePosition,
                        0
                    );
                    PlayStopAnimationsForColumn(col);
                }
            }
            
            onComplete?.Invoke();
            return;
        }

        StartCoroutine(StopSpinSequence(resultMatrix, onComplete, true));
    }

    #endregion

    #region Stop Symbol Animations

    private void PlayStopAnimationsForColumn(int col)
    {
        if (currentDisplayMatrix == null || col >= currentDisplayMatrix.Count) return;
        
        for (int row = 0; row < currentDisplayMatrix[col].Count; row++)
        {
            int symId = currentDisplayMatrix[col][row];
            int wildId = gameManager?.gameConfig != null ? gameManager.gameConfig.wildSymbolId : 10;
            bool isWild = (symId == wildId);
            
            if (isWild)
            {
                AnimateSymbolSingleLoop(col, row, 1);
            }
        }
    }

    internal void AnimateAllScatters(int loopCount)
    {
        if (currentDisplayMatrix == null) return;

        // Clear any individual hit animations before starting the collective one
        KillWinTweens();

        int actualScatterId = gameManager?.gameConfig != null ? gameManager.gameConfig.scatterSymbolId : -1;
        if (actualScatterId < 0) return;
        
        for (int col = 0; col < 5; col++)
        {
            for (int row = 0; row < currentDisplayMatrix[col].Count; row++)
            {
                if (currentDisplayMatrix[col][row] == actualScatterId)
                {
                    AnimateSymbolSingleLoop(col, row, loopCount);
                }
            }
        }
    }

    internal void AnimateUSpinWin(System.Action onComplete = null)
    {
        if (currentDisplayMatrix == null)
        {
            onComplete?.Invoke();
            return;
        }

        KillWinTweens();
        AudioManager.Instance?.PlayWinLinePhase1Start();

        List<ImageAnimation> activeUSpinAnims = new List<ImageAnimation>();
        int completedCount = 0;
        int targetLoops = 2; // Exactly 2 loops of full animation

        for (int col = 0; col < 5; col++)
        {
            if (col >= currentDisplayMatrix.Count) continue;
            for (int row = 0; row < currentDisplayMatrix[col].Count; row++)
            {
                if (currentDisplayMatrix[col][row] == 11) // USpin Symbol ID
                {
                    EnableWinBox(col, row);
                    
                    var animGO = WinBox(winAnimationColumns, col, row);
                    if (animGO != null)
                    {
                        ImageAnimation imageAnim = animGO.GetComponent<ImageAnimation>();
                        int imageIndex = 2 + row;
                        Image symbolImage = (col < reelImagesList.Count && reelImagesList[col].images != null && imageIndex < reelImagesList[col].images.Count)
                            ? reelImagesList[col].images[imageIndex]
                            : null;

                        if (imageAnim != null)
                        {
                            activeUSpinAnims.Add(imageAnim);

                            List<Sprite> animSprites = animationSpriteArrays[11];
                            imageAnim.textureArray = animSprites;
                            imageAnim.doLoopAnimation = true;

                            animGO.SetActive(true);
                            Image animRenderer = imageAnim.rendererDelegate != null ? imageAnim.rendererDelegate : animGO.GetComponent<Image>();
                            if (animRenderer != null)
                            {
                                animRenderer.DOKill();
                                Color c = animRenderer.color;
                                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
                            }
                            if (symbolImage != null)
                            {
                                symbolImage.DOKill();
                                symbolImage.DOFade(0f, 0.2f);
                            }

                            imageAnim.onLoopComplete = (loopCount) =>
                            {
                                if (loopCount >= targetLoops)
                                {
                                    imageAnim.onLoopComplete = null;
                                    imageAnim.StopAnimation();
                                    animGO.SetActive(false);

                                    if (symbolImage != null)
                                    {
                                        symbolImage.DOKill();
                                        symbolImage.DOFade(1f, 0.2f);
                                    }

                                    completedCount++;
                                    if (completedCount >= activeUSpinAnims.Count)
                                    {
                                        onComplete?.Invoke();
                                    }
                                }
                            };

                            imageAnim.StartAnimation();
                        }
                    }
                }
            }
        }

        if (activeUSpinAnims.Count == 0)
        {
            onComplete?.Invoke();
        }
    }

    internal void AnimateMoneyBagWin()
    {
        if (currentDisplayMatrix == null) return;

        KillWinTweens();
        AudioManager.Instance?.PlayWinLinePhase1Start();

        for (int col = 0; col < 5; col++)
        {
            if (col >= currentDisplayMatrix.Count) continue;
            for (int row = 0; row < currentDisplayMatrix[col].Count; row++)
            {
                if (currentDisplayMatrix[col][row] == 12) // MoneyBag Symbol ID
                {
                    EnableWinBox(col, row);
                }
            }
        }
    }

    private void AnimateSymbolSingleLoop(int column, int row, int loopCount = 1)
    {
        if (column >= reelImagesList.Count) return;

        var reel = reelImagesList[column];
        if (reel.images == null || reel.images.Count != 7) return;

        int imageIndex = 2 + row;
        if (imageIndex >= reel.images.Count) return;

        Image symbolImage = reel.images[imageIndex];
        if (symbolImage == null) return;

        var animGO = WinBox(winAnimationColumns, column, row);
        if (animGO == null) return;

        ImageAnimation imageAnim = animGO.GetComponent<ImageAnimation>();
        if (imageAnim == null) return;

        int symbolId = currentDisplayMatrix[column][row];
        if (symbolId < 0 || symbolId >= animationSpriteArrays.Length) return;

        List<Sprite> animSprites = animationSpriteArrays[symbolId];
        if (animSprites == null || animSprites.Count == 0) return;

        imageAnim.textureArray = animSprites;

        Color originalColor = new Color(symbolImage.color.r, symbolImage.color.g, symbolImage.color.b, 1f);

        Sequence seq = DOTween.Sequence();
        
        seq.AppendCallback(() => {
            animGO.SetActive(true);
            Image animRenderer = imageAnim.rendererDelegate;
            if (animRenderer != null)
            {
                animRenderer.DOKill();
                Color c = animRenderer.color;
                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
            }
            symbolImage.DOKill();
            symbolImage.DOFade(0f, 0.2f);
            
            imageAnim.StartAnimation();
        });

        seq.AppendInterval(winSymbolLoopDuration * loopCount);

        seq.AppendCallback(() => {
            Image animRenderer = imageAnim != null ? imageAnim.rendererDelegate : null;

            if (animRenderer != null)
            {
                animRenderer.DOKill();
                Color c = animRenderer.color;
                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
            }

            if (imageAnim != null) imageAnim.StopAnimation();
            if (animGO != null) animGO.SetActive(false);

            if (symbolImage != null)
            {
                symbolImage.DOKill();
                symbolImage.DOFade(originalColor.a, 0.2f);
            }
        });

        winTweens.Add(seq);
    }

    #endregion

    #region Win Line Animation

    internal IEnumerator ShowUltraWheelTrigger(IReadOnlyList<ServerPosition> positions)
    {
        KillWinTweens();
        var cells = new HashSet<int>();
        if (positions != null)
        {
            foreach (var position in positions)
            {
                if (position == null || position.col < 0 || position.col >= currentDisplayMatrix.Count)
                    continue;

                var column = currentDisplayMatrix[position.col];
                if (position.row >= 0 && position.row < column.Count && column[position.row] == 12)
                    cells.Add(position.row * 5 + position.col);
            }
        }

        yield return AnimateWinPositions(cells, loopUntilNextSpin: true);
        if (ultraWheelTriggerDuration > 0f)
        {
            yield return new WaitForSeconds(ultraWheelTriggerDuration);
        }
        KillWinTweens();
    }

    internal IEnumerator ShowScatterWheels(List<ServerScatterWheelSpin> spins)
    {
        KillWinTweens();
        if (spins == null || scatterWheelPrefab == null || winSymbolOverlay == null) yield break;

        var cells = new List<(ServerScatterWheelSpin spin, Image symbol, Image intro)>();
        var winningPositions = new HashSet<int>();
        bool hasIntro = scatterIntroFrames != null && scatterIntroFrames.Count > 0;
        foreach (var spin in spins)
        {
            if (!scatterWheelPrefab.CanShow(spin) || spin.col < 0 || spin.col >= reelImagesList.Count ||
                spin.row < 0 || spin.row >= 3) continue;

            var images = reelImagesList[spin.col].images;
            if (images == null || images.Count <= 2 + spin.row) continue;
            var symbol = images[2 + spin.row];
            if (symbol == null || !winningPositions.Add(spin.row * 5 + spin.col)) continue;

            var animObject = WinBox(winAnimationColumns, spin.col, spin.row);
            Image intro = hasIntro && animObject != null ? animObject.GetComponent<Image>() : null;
            cells.Add((spin, symbol, intro));
        }

        if (cells.Count == 0) yield break;
        cells.Sort((a, b) => a.spin.col == b.spin.col
            ? a.spin.row.CompareTo(b.spin.row)
            : a.spin.col.CompareTo(b.spin.col));

        var audio = AudioManager.Instance;
        float introStartTime = audio != null ? audio.ScatterWheelHitDuration : 0f;
        var presentation = DOTween.Sequence().Pause();
        presentation.InsertCallback(introStartTime, () =>
        {
            UpdateWinDimming(winningPositions);
            foreach (var cell in cells)
            {
                EnableWinBox(cell.spin.col, cell.spin.row);
                if (cell.intro == null) continue;

                MoveWinAnimationToOverlay(cell.intro.rectTransform);
                cell.intro.gameObject.SetActive(true);
                cell.intro.GetComponent<ImageAnimation>()?.StopAnimation();
                cell.intro.sprite = scatterIntroFrames[0];
                cell.intro.color = new Color(cell.intro.color.r, cell.intro.color.g, cell.intro.color.b,
                    scatterFadeDuration > 0f ? 0f : 1f);
                if (scatterFadeDuration <= 0f)
                    cell.symbol.color = new Color(cell.symbol.color.r, cell.symbol.color.g, cell.symbol.color.b, 0f);
            }
        });
        float introFps = Mathf.Max(1f, scatterIntroFps);
        float introDuration = hasIntro ? scatterIntroFrames.Count / introFps : 0f;
        if (hasIntro)
        {
            int frame = 0;
            presentation.Insert(introStartTime, DOVirtual.Float(0f, scatterIntroFrames.Count, introDuration, progress =>
            {
                int nextFrame = Mathf.Min((int)progress, scatterIntroFrames.Count - 1);
                if (nextFrame == frame) return;
                frame = nextFrame;
                foreach (var cell in cells)
                {
                    if (cell.intro != null) cell.intro.sprite = scatterIntroFrames[frame];
                }
            }).SetEase(Ease.Linear));
        }

        float revealTime = Mathf.Max(0f, scatterNumberRevealDelay);
        float growDuration = Mathf.Max(0f, scatterWheelGrowDuration);
        float slowdownDuration = Mathf.Max(0.01f, scatterMinimumSlowdownDuration);
        float phaseDuration = revealTime + growDuration + slowdownDuration;
        float spinDuration = audio != null ? audio.ScatterWheelSpinDuration : 0f;
        if (spinDuration <= 0f) spinDuration = phaseDuration;
        // Fit the requested phases into shorter clips while keeping a slowdown at the end.
        float phaseScale = Mathf.Min(1f, spinDuration / phaseDuration);
        revealTime *= phaseScale;
        growDuration *= phaseScale;
        float slowdownStartTime = spinDuration - slowdownDuration * phaseScale;
        float stopInterval = Mathf.Max(0.01f, scatterStopInterval);
        for (int i = 0; i < cells.Count; i++)
        {
            var cell = cells[i];
            var wheel = Instantiate(scatterWheelPrefab, winSymbolOverlay);
            wheel.transform.position = cell.symbol.rectTransform.TransformPoint(cell.symbol.rectTransform.rect.center);
            wheel.gameObject.SetActive(false);
            activeScatterWheels.Add(wheel);
            float wheelStartTime = introStartTime + introDuration + i * stopInterval;
            presentation.InsertCallback(wheelStartTime, () =>
            {
                wheel.gameObject.SetActive(true);
                audio?.PlayScatterWheelSpin();
            });
            presentation.Insert(wheelStartTime, wheel.CreateSpin(cell.spin, revealTime, slowdownStartTime, spinDuration, scatterExtraTurns,
                scatterFadeDuration, scatterPrizeTravelDuration, scatterPrizePulseDuration));
            presentation.Insert(wheelStartTime + revealTime,
                wheel.transform.DOScale(wheel.transform.localScale * scatterWheelTargetScale, growDuration).SetEase(Ease.OutQuad));

            cell.symbol.DOKill();
            if (cell.intro != null)
            {
                cell.intro.DOKill();
                if (scatterFadeDuration > 0f)
                {
                    float introFade = Mathf.Min(scatterFadeDuration, introDuration);
                    presentation.Insert(introStartTime, cell.intro.DOFade(1f, introFade));
                    presentation.Insert(introStartTime, cell.symbol.DOFade(0f, introFade));
                }
                presentation.Insert(wheelStartTime, cell.intro.DOFade(0f, Mathf.Min(scatterFadeDuration, spinDuration)));
            }
            else
            {
                presentation.Insert(wheelStartTime, cell.symbol.DOFade(0f, Mathf.Min(scatterFadeDuration, spinDuration)));
            }
        }

        presentation.OnComplete(() =>
        {
            foreach (var wheel in activeScatterWheels)
            {
                if (wheel != null) wheel.FinishPrizePulse();
            }
        });
        winTweens.Add(presentation);
        audio?.PlayScatterWheelHit();
        presentation.Play();
        yield return new WaitUntil(() => !presentation.IsActive() || presentation.IsComplete());
    }

    internal void ClearFeatureWinOverlays()
    {
        KillWinTweens();
    }

    internal float ShowGngWin(List<WinLine> winLines, double totalWinAmount, IReadOnlyDictionary<int, int> wildMultipliersByPosition)
    {
        KillWinTweens();
        var winningPositions = GetWinningPositions(winLines);
        UpdateWinDimming(winningPositions);

        int wildSymbolId = gameManager?.gameConfig?.gngFeatures?.wild?.symbolId ?? 9;
        bool includesWild = false;
        foreach (int position in winningPositions)
        {
            int col = position % 5;
            int row = position / 5;
            if (currentDisplayMatrix == null || col < 0 || col >= currentDisplayMatrix.Count ||
                row < 0 || row >= currentDisplayMatrix[col].Count || currentDisplayMatrix[col][row] != wildSymbolId)
                continue;

            includesWild = true;
            break;
        }

        var audio = AudioManager.Instance;
        bool hasBuiltInCountUpSound = !includesWild && audio != null && audio.SmallWinDuration > 0f;
        float countDuration = winCountUpDuration;
        audio?.PlayLineWin(includesWild);

        if (phase1TotalWinText != null)
        {
            AnimateTextScaleAppear(phase1TotalWinText.transform, winTextStartScale, winTextOvershootScale,
                winTextSettledScale, winTextGrowDuration, winTextSettleDuration);
            if (countDuration > 0f)
            {
                SetGngWinAmount(0);
                var countUp = DOVirtual.Float(0f, 1f, countDuration, progress =>
                    SetGngWinAmount(totalWinAmount * progress)).SetEase(Ease.Linear);
                if (!hasBuiltInCountUpSound) audio?.BindCountUpSound(countUp);
                winTweens.Add(countUp);
            }
            else
            {
                SetGngWinAmount(totalWinAmount);
            }
        }

        winAnimationCoroutine = StartCoroutine(AnimateWinPositions(winningPositions, loopUntilNextSpin: true,
            wildMultipliersByPosition: wildMultipliersByPosition));
        return Mathf.Max(countDuration, winTextGrowDuration + winTextSettleDuration);
    }

    private void SetGngWinAmount(double amount)
    {
        if (phase1TotalWinText.spriteAsset == null || amount < 0 || double.IsNaN(amount) || double.IsInfinity(amount))
        {
            phase1TotalWinText.text = amount.ToString("0.###");
            return;
        }

        const string digitSpacing = "<mspace=0.46em>";
        string digits = amount.ToString("0.###", CultureInfo.InvariantCulture);
        var label = new StringBuilder(digitSpacing);
        foreach (char digit in digits)
        {
            if (digit == '.')
            {
                label.Append("<mspace=0.24em><sprite index=10>").Append(digitSpacing);
            }
            else
            {
                label.Append("<sprite index=").Append(digit).Append('>');
            }
        }

        phase1TotalWinText.text = label.Append("</mspace>").ToString();
    }

    private void UpdateWinDimming(HashSet<int> winningPositions)
    {
        bool showDimming = winningPositions != null && winningPositions.Count > 0;
        for (int index = 0; index < winDimCovers.Length; index++)
        {
            var cover = winDimCovers[index];
            if (cover == null) continue;

            bool showCover = showDimming && !winningPositions.Contains(index);
            if (showCover)
            {
                Color color = cover.color;
                color.a = dimStrength;
                cover.color = color;
            }

            cover.gameObject.SetActive(showCover);
        }
    }

    internal void ShowWinLineAnimation(List<WinLine> winLines, System.Action onComplete)
    {
        if (winLines == null || winLines.Count == 0)
        {
            onComplete?.Invoke();
            return;
        }

        KillWinTweens();
        winAnimationCoroutine = StartCoroutine(PlayTwoPhaseWinLines(winLines, onComplete));
    }

    private static HashSet<int> GetWinningPositions(List<WinLine> winLines)
    {
        var positions = new HashSet<int>();
        foreach (var winLine in winLines)
        {
            if (winLine.positions != null)
            {
                positions.UnionWith(winLine.positions);
            }
        }
        return positions;
    }

    private IEnumerator PlayTwoPhaseWinLines(List<WinLine> winLines, System.Action onComplete)
    {
        // ==========================================
        // PHASE 1: Show all winning icons at once
        // ==========================================
        var allWinPositions = GetWinningPositions(winLines);

        Debug.Log($"[PlayTwoPhaseWinLines] Phase 1: Showing all {allWinPositions.Count} winning icons at once for {winLines.Count} win lines");

        // Calculate Phase 1 Total Win Amount
        double totalWinAmount = 0;
        foreach (var winLine in winLines)
        {
            totalWinAmount += winLine.winAmount;
        }
        if (totalWinAmount <= 0 && gameManager != null && gameManager.lastResult != null)
        {
            totalWinAmount = gameManager.lastResult.winAmount;
        }

        // Show Phase 1 Total Win Text with final win value
        ShowPhase1TotalWin(totalWinAmount);

        AudioManager.Instance?.PlayWinLinePhase1Start();

        // Animate all winning symbols and wait for their ImageAnimation loops to complete
        yield return StartCoroutine(AnimateWinPositions(allWinPositions));

        KillWinTweens(false);
        HideAllWinLineTexts();
        HidePhase1TotalWinText();

        // Invoke onComplete immediately after Phase 1 so game logic (Free Spins / Autoplay / Win complete) can proceed
        onComplete?.Invoke();

        // Skip Phase 2 if in Free Spins, Autoplay, or if a Special Feature (USpin, MoneyBag, Scatter trigger) was triggered
        bool hasSpecialFeature = (gameManager != null && gameManager.lastResult != null && (
            (gameManager.lastResult.uSpinData != null && gameManager.lastResult.uSpinData.triggered) ||
            (gameManager.lastResult.moneyBagData != null && gameManager.lastResult.moneyBagData.triggered) ||
            (gameManager.lastResult.freeSpinData != null && gameManager.lastResult.freeSpinData.isTriggered)
        ));

        bool skipPhase2 = (gameManager != null && (gameManager.isInFreeSpins || gameManager.isAutoPlaying)) || hasSpecialFeature;
        if (skipPhase2)
        {
            yield break;
        }

        // ==========================================
        // PHASE 2: Individual Win Line presentation loop
        // ==========================================
        while (true)
        {
            foreach (var winLine in winLines)
            {
                if (winLine.positions == null || winLine.positions.Count == 0) continue;

                KillWinTweens(false);
                HideAllWinLineTexts();

                // Show WinLineText on 1st icon of the active win line only if there are multiple win lines
                if (winLines.Count > 1)
                {
                    int firstFlatIndex = winLine.positions[0];
                    int firstRow = firstFlatIndex / 5;
                    int firstCol = firstFlatIndex % 5;
                    ShowWinLineTextOnIcon(firstCol, firstRow, winLine.winAmount);
                }

                // Animate win line symbols and wait for their ImageAnimation loops to complete
                yield return StartCoroutine(AnimateWinPositions(winLine.positions));
            }
        }
    }

    private IEnumerator AnimateWinPositions(IEnumerable<int> flatPositions, bool loopUntilNextSpin = false,
        IReadOnlyDictionary<int, int> wildMultipliersByPosition = null)
    {
        if (flatPositions == null) yield break;

        int rowLimit = (gameManager != null && gameManager.gameConfig != null) ? gameManager.gameConfig.rowCount : 3;
        int loopCountTarget = (gameManager != null && (gameManager.isInFreeSpins || gameManager.isAutoPlaying)) ? 1 : winSymbolLoopCount;
        int wildSymbolId = gameManager?.gameConfig?.gngFeatures?.wild?.symbolId ?? 9;

        List<ImageAnimation> activeAnims = new List<ImageAnimation>();
        int completedCount = 0;
        bool isCompleted = false;

        foreach (int flatIndex in flatPositions)
        {
            int row = flatIndex / 5;
            int col = flatIndex % 5;

            if (col < 0 || col >= 5 || row < 0 || row >= rowLimit) continue;

            EnableWinBox(col, row);

            if (col >= reelImagesList.Count) continue;
            var reel = reelImagesList[col];
            if (reel.images == null || reel.images.Count != 7) continue;

            int imageIndex = 2 + row;
            if (imageIndex >= reel.images.Count) continue;

            Image symbolImage = reel.images[imageIndex];
            if (symbolImage == null) continue;

            if (col >= currentDisplayMatrix.Count || row >= currentDisplayMatrix[col].Count) continue;
            int symbolId = currentDisplayMatrix[col][row];
            if (symbolId < 0 || symbolId >= animationSpriteArrays.Length) continue;

            if (loopUntilNextSpin && TryPlaySpineWinAnimation(symbolId, symbolImage)) continue;

            var animGO = WinBox(winAnimationColumns, col, row);
            if (animGO == null) continue;

            ImageAnimation imageAnim = animGO.GetComponent<ImageAnimation>();
            if (imageAnim == null) continue;

            List<Sprite> animSprites = wildMultipliersByPosition != null && symbolId == wildSymbolId &&
                wildMultipliersByPosition.TryGetValue(flatIndex, out int multiplier)
                ? GetWildMultiplierFrames(multiplier)
                : animationSpriteArrays[symbolId];
            if (animSprites == null || animSprites.Count == 0) continue;

            if (loopUntilNextSpin && winSymbolOverlay != null && animGO.transform is RectTransform animationRect)
            {
                MoveWinAnimationToOverlay(animationRect);
            }

            imageAnim.textureArray = animSprites;
            imageAnim.doLoopAnimation = true;

            animGO.SetActive(true);
            Image animRenderer = imageAnim.rendererDelegate != null ? imageAnim.rendererDelegate : animGO.GetComponent<Image>();
            if (animRenderer != null)
            {
                animRenderer.DOKill();
                Color c = animRenderer.color;
                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
            }

            symbolImage.DOKill();
            symbolImage.DOFade(0f, 0.2f);

            activeAnims.Add(imageAnim);

            if (loopUntilNextSpin) continue;

            imageAnim.onLoopComplete = (currentLoop) =>
            {
                if (currentLoop >= loopCountTarget)
                {
                    imageAnim.onLoopComplete = null;
                    imageAnim.StopAnimation();
                    if (animGO != null) animGO.SetActive(false);

                    if (symbolImage != null)
                    {
                        symbolImage.DOKill();
                        symbolImage.DOFade(1f, 0.2f);
                    }

                    completedCount++;
                    if (completedCount >= activeAnims.Count)
                    {
                        isCompleted = true;
                    }
                }
            };
        }

        if (!loopUntilNextSpin && winLineBoxToAnimationDelay > 0)
        {
            yield return new WaitForSeconds(winLineBoxToAnimationDelay);
        }

        foreach (var imageAnim in activeAnims)
        {
            imageAnim.StartAnimation();
        }

        if (loopUntilNextSpin) yield break;

        if (activeAnims.Count > 0)
        {
            yield return new WaitUntil(() => isCompleted);
        }
        else
        {
            yield return new WaitForSeconds(winSymbolLoopDuration);
        }
    }

    private bool TryPlaySpineWinAnimation(int symbolId, Image symbolImage)
    {
        var prefab = symbolId switch
        {
            5 => mummyWinAnimationPrefab,
            7 => frankensteinWinAnimationPrefab,
            8 => batWinAnimationPrefab,
            12 => ultraWheelTriggerAnimationPrefab,
            _ => null
        };
        if (prefab == null || winSymbolOverlay == null) return false;

        // Start in the cell's local space so the prefab follows its position and scale.
        var animation = Instantiate(prefab, symbolImage.rectTransform, false);
        var track = animation.AnimationState?.GetCurrent(0);
        if (track == null)
        {
            animation.gameObject.SetActive(false);
            Destroy(animation.gameObject);
            return false;
        }

        track.Loop = true;
        animation.rectTransform.SetParent(winSymbolOverlay, true);
        activeSpineWinAnimations.Add(animation);

        symbolImage.DOKill();
        winTweens.Add(symbolImage.DOFade(0f, 0.2f));
        return true;
    }

    private void MoveWinAnimationToOverlay(RectTransform animationRect)
    {
        winAnimationParents.Add(animationRect,
            (animationRect.parent, animationRect.GetSiblingIndex(), animationRect.anchoredPosition3D));
        animationRect.SetParent(winSymbolOverlay, true);
    }

    private List<Sprite> GetWildMultiplierFrames(int multiplier)
    {
        return multiplier switch
        {
            2 => wild2xFrames,
            3 => wild3xFrames,
            4 => wild4xFrames,
            5 => wild5xFrames,
            _ => null
        };
    }

    private void ShowWinLineTextOnIcon(int col, int row, double winAmount)
    {
        if (col < 0 || col >= reelImagesList.Count) return;
        var reel = reelImagesList[col];
        if (reel.images == null) return;
        int imageIndex = 2 + row;
        if (imageIndex >= reel.images.Count) return;

        Image symbolImage = reel.images[imageIndex];
        if (symbolImage == null) return;

        Transform textTransform = symbolImage.transform.Find("WinLineText");
        if (textTransform != null)
        {
            var tmpText = textTransform.GetComponent<TMPro.TMP_Text>();
            if (tmpText != null)
            {
                tmpText.text = winAmount.ToString("0.###");
            }
            AnimateTextScaleAppear(textTransform);
        }
    }

    private void HideAllWinLineTexts()
    {
        if (reelImagesList == null) return;
        foreach (var reel in reelImagesList)
        {
            if (reel.images != null)
            {
                foreach (var image in reel.images)
                {
                    if (image != null)
                    {
                        Transform textTransform = image.transform.Find("WinLineText");
                        if (textTransform != null)
                        {
                            textTransform.DOKill();
                            textTransform.localScale = Vector3.one;
                            textTransform.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }
    }

    private void ShowPhase1TotalWin(double totalWinAmount)
    {
        if (phase1TotalWinText != null)
        {
            phase1TotalWinText.text = totalWinAmount.ToString("0.###");
            AnimateTextScaleAppear(phase1TotalWinText.transform);
        }
    }

    private void HidePhase1TotalWinText()
    {
        if (phase1TotalWinText != null)
        {
            phase1TotalWinText.transform.DOKill();
            phase1TotalWinText.transform.localScale = Vector3.one;
            phase1TotalWinText.gameObject.SetActive(false);
        }
    }

    private void AnimateTextScaleAppear(Transform textTransform, float startScale = 0f, float popScale = 1.2f,
        float settledScale = 1f, float durationUp = 0.15f, float durationDown = 0.10f)
    {
        if (textTransform == null) return;
        textTransform.DOKill();
        textTransform.localScale = Vector3.one * startScale;
        textTransform.gameObject.SetActive(true);

        if (durationUp <= 0f && durationDown <= 0f)
        {
            textTransform.localScale = Vector3.one * settledScale;
            return;
        }

        Sequence seq = DOTween.Sequence();
        seq.Append(textTransform.DOScale(popScale, durationUp).SetEase(Ease.OutQuad));
        seq.Append(textTransform.DOScale(settledScale, durationDown).SetEase(Ease.InQuad));
        winTweens.Add(seq);
    }
    private void EnableWinBox(int col, int row)
    {
        var go = WinBox(winBoxColumns, col, row);
        if (go)
        {
            go.SetActive(true);
        }
        else
        {
            Debug.LogError($"[EnableWinBox] WinBox GameObject is NULL at col: {col}, row: {row}");
        }
    }

    private void DisableWinBox(int col, int row)
    {
        var go = WinBox(winBoxColumns, col, row);
        if (go) go.SetActive(false);
    }

    private void ResetSymbolScale(int col, int row)
    {
        if (col >= reelImagesList.Count) return;
        var reel = reelImagesList[col];
        if (reel.images == null) return;
        int imageIndex = 2 + row;
        if (imageIndex >= reel.images.Count) return;
        if (reel.images[imageIndex] != null)
        {
            reel.images[imageIndex].DOKill();
            reel.images[imageIndex].transform.localScale = Vector3.one;
            // Restore alpha to full opacity
            Color c = reel.images[imageIndex].color;
            reel.images[imageIndex].color = new Color(c.r, c.g, c.b, 1f);
        }

        // Also ensure the corresponding animation object is disabled
        var animGO = WinBox(winAnimationColumns, col, row);
        if (animGO != null)
        {
            ImageAnimation imageAnim = animGO.GetComponent<ImageAnimation>();
            if (imageAnim != null)
            {
                if (imageAnim.rendererDelegate != null) imageAnim.rendererDelegate.DOKill();
                imageAnim.StopAnimation();
            }
            animGO.SetActive(false);
        }
    }


    private void AnimateWinSymbol(int column, int row)
    {

        if (column >= reelImagesList.Count)
        {
            Debug.LogError($"[AnimateWinSymbol] Invalid column {column}, max is {reelImagesList.Count - 1}");
            return;
        }

        var reel = reelImagesList[column];
        if (reel.images == null || reel.images.Count != 7)
        {
            Debug.LogError($"[AnimateWinSymbol] Reel {column} has invalid images list");
            return;
        }

        int imageIndex = 2 + row;
        if (imageIndex >= reel.images.Count)
        {
            Debug.LogError($"[AnimateWinSymbol] Image index {imageIndex} out of range for reel {column}");
            return;
        }

        Image symbolImage = reel.images[imageIndex];
        if (symbolImage == null)
        {
            Debug.LogError($"[AnimateWinSymbol] Symbol image is NULL at col: {column}, row: {row}, imageIndex: {imageIndex}");
            return;
        }



        // Get the animation GameObject for this position
        var animGO = WinBox(winAnimationColumns, column, row);
        if (animGO == null)
        {
            Debug.LogError($"[AnimateWinSymbol] Animation GameObject is NULL at col: {column}, row: {row}");
            return;
        }

        // Get the ImageAnimation component
        ImageAnimation imageAnim = animGO.GetComponent<ImageAnimation>();
        if (imageAnim == null)
        {
            Debug.LogError($"[AnimateWinSymbol] ImageAnimation component not found on animation object at col: {column}, row: {row}");
            return;
        }

        // Get the current symbol ID at this position
        if (column >= currentDisplayMatrix.Count || row >= currentDisplayMatrix[column].Count)
        {
            Debug.LogError($"[AnimateWinSymbol] Invalid matrix position col: {column}, row: {row}");
            return;
        }

        int symbolId = currentDisplayMatrix[column][row];
        
        // Validate symbolId
        if (symbolId < 0 || symbolId >= animationSpriteArrays.Length)
        {
            Debug.LogError($"[AnimateWinSymbol] Invalid symbolId {symbolId} at col: {column}, row: {row}");
            return;
        }

        // Get the animation sprite array for this symbol
        List<Sprite> animSprites = animationSpriteArrays[symbolId];
        if (animSprites == null || animSprites.Count == 0)
        {
            // Expected for most symbols now
            return;
        }

        // Set the sprite array on the ImageAnimation component
        imageAnim.textureArray = animSprites;

        Color originalColor = new Color(symbolImage.color.r, symbolImage.color.g, symbolImage.color.b, 1f);

        Sequence seq = DOTween.Sequence();
        
        seq.AppendCallback(() => {
            animGO.SetActive(true);
            Image animRenderer = imageAnim.rendererDelegate;
            if (animRenderer != null)
            {
                animRenderer.DOKill();
                Color c = animRenderer.color;
                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
            }
            symbolImage.DOKill();
            symbolImage.DOFade(0f, 0.2f);
        });

        if (winLineBoxToAnimationDelay > 0)
        {
            seq.AppendInterval(winLineBoxToAnimationDelay);
        }

        seq.AppendCallback(() => {
            imageAnim.StartAnimation();
        });

        int loopCount = (gameManager != null && (gameManager.isInFreeSpins || gameManager.isAutoPlaying)) ? 1 : winSymbolLoopCount;
        seq.AppendInterval(winSymbolLoopDuration * loopCount);

        seq.AppendCallback(() => {
            Image animRenderer = imageAnim != null ? imageAnim.rendererDelegate : null;

            if (animRenderer != null)
            {
                animRenderer.DOKill();
                Color c = animRenderer.color;
                animRenderer.color = new Color(c.r, c.g, c.b, 1f);
            }

            if (imageAnim != null) imageAnim.StopAnimation();
            if (animGO != null) animGO.SetActive(false);

            if (symbolImage != null)
            {
                symbolImage.DOKill();
                symbolImage.DOFade(originalColor.a, 0.2f);
            }
        });

        winTweens.Add(seq);
    }

    private void KillWinTweens(bool stopCoroutine = true)
    {
        foreach (var tween in winTweens)
        {
            tween?.Kill();
        }
        winTweens.Clear();

        foreach (var wheel in activeScatterWheels)
        {
            if (wheel == null) continue;
            wheel.gameObject.SetActive(false);
            Destroy(wheel.gameObject);
        }
        activeScatterWheels.Clear();

        foreach (var animation in activeSpineWinAnimations)
        {
            if (animation == null) continue;
            animation.gameObject.SetActive(false);
            Destroy(animation.gameObject);
        }
        activeSpineWinAnimations.Clear();

        if (stopCoroutine && winAnimationCoroutine != null)
        {
            StopCoroutine(winAnimationCoroutine);
            winAnimationCoroutine = null;
        }

        // Stop all win animations and disable animation GameObjects
        if (winAnimationColumns != null)
        {
            foreach (var col in winAnimationColumns)
            {
                if (col?.rows != null)
                {
                    foreach (var animGO in col.rows)
                    {
                        if (animGO != null)
                        {
                            ImageAnimation imageAnim = animGO.GetComponent<ImageAnimation>();
                            if (imageAnim != null)
                            {
                                imageAnim.onLoopComplete = null;
                                if (imageAnim.rendererDelegate != null)
                                {
                                    imageAnim.rendererDelegate.DOKill();
                                    Color ac = imageAnim.rendererDelegate.color;
                                    imageAnim.rendererDelegate.color = new Color(ac.r, ac.g, ac.b, 1f);
                                }
                                imageAnim.StopAnimation();
                            }
                            if (animGO.activeSelf)
                            {
                                animGO.SetActive(false);
                            }
                        }
                    }
                }
            }
        }

        DisableColumns(winBoxColumns);
        UpdateWinDimming(null);
        HideAllWinLineTexts();
        HidePhase1TotalWinText();

        foreach (var entry in winAnimationParents)
        {
            var animationRect = entry.Key;
            if (animationRect == null || entry.Value.parent == null) continue;

            animationRect.SetParent(entry.Value.parent, true);
            animationRect.SetSiblingIndex(entry.Value.siblingIndex);
            animationRect.anchoredPosition3D = entry.Value.anchoredPosition;
        }
        winAnimationParents.Clear();

        // Restore all symbol image alphas to full opacity
        foreach (var reel in reelImagesList)
        {
            if (reel.images != null)
            {
                foreach (var image in reel.images)
                {
                    if (image != null)
                    {
                        image.DOKill();
                        image.transform.localScale = Vector3.one;
                        Color c = image.color;
                        image.color = new Color(c.r, c.g, c.b, 1f);
                    }
                }
            }
        }
    }

    #endregion


    
    internal List<List<int>> GetCurrentDisplayMatrix()
    {
        return currentDisplayMatrix;
    }

    internal bool IsSpinning()
    {
        return isSpinning;
    }


    private void KillAllTweens()
    {
        foreach (var tween in spinTweens)
        {
            tween?.Kill();
        }
        spinTweens.Clear();

        KillWinTweens();
    }

    #region Cleanup

    private void OnDestroy()
    {
        AudioManager.Instance?.StopSpinLoop(this);
        KillAllTweens();
    }

    #endregion
}

[System.Serializable]
public class ReelImages
{
    public List<Image> images = new List<Image>(16);
}


[System.Serializable]
public class ColumnOverlays
{
    [Tooltip("Row 0 = top, Row 1, Row 2 = bottom")]
    public GameObject[] rows = new GameObject[3];
}
