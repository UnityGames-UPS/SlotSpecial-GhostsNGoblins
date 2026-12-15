using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UltraWheelMiniReelView : MonoBehaviour
{
    [Serializable]
    private sealed class ReelColumn
    {
        public RectTransform strip;

        [Tooltip("Images ordered top, center, bottom.")]
        public Image[] symbols = new Image[3];

        internal Vector2 restPosition;
        internal int[] promptSymbols;
        internal float pitch;
        internal Image incoming;
        internal Coroutine roll;
        internal Tween movement;
        internal int landingSymbol = -1;
        internal SkeletonGraphic landingAnimation;
    }

    [Serializable]
    private sealed class SymbolStyle
    {
        public Sprite sprite;

        [Tooltip("Size of this symbol's image in canvas units, including the sprite's transparent padding.")]
        public Vector2 displaySize;

        [Tooltip("Looping Spine prefab for the landed symbol. Leave empty to show the static sprite.")]
        public SkeletonGraphic landingAnimationPrefab;
    }

    [Header("Mini Reels")]
    [SerializeField, Tooltip("Reel columns ordered left to right.")]
    private ReelColumn[] reels = new ReelColumn[3];

    [Header("Bonus Symbols")]
    [SerializeField, Tooltip("Bonus stop 1.")]
    private SymbolStyle green = new SymbolStyle();
    [SerializeField, Tooltip("Bonus stop 2.")]
    private SymbolStyle blue = new SymbolStyle();
    [SerializeField, Tooltip("Bonus stop 3.")]
    private SymbolStyle red = new SymbolStyle();

    [Header("Spin")]
    [SerializeField, Min(0f), Tooltip("Minimum seconds the mini reels spin before they can land.")]
    private float minimumSpinDuration = 1f;
    [SerializeField, Min(0.01f), Tooltip("Seconds for a mini reel to scroll by one symbol.")]
    private float symbolStepDuration = 0.12f;
    [SerializeField, Min(0f), Tooltip("Seconds between mini reels starting their landing animation.")]
    private float reelStopStagger = 0.15f;

    [Header("Landing")]
    [SerializeField, Min(0f), Tooltip("Seconds to hold landed symbols and loop their Spine animations before the wheel transition.")]
    private float landedSymbolHoldDuration = 1f;

    private float spinStartedAt;

    private void Awake()
    {
        foreach (var reel in reels)
        {
            reel.restPosition = reel.strip.anchoredPosition;
            reel.pitch = reel.symbols[0].rectTransform.anchoredPosition.y -
                         reel.symbols[1].rectTransform.anchoredPosition.y;
            reel.promptSymbols = Array.ConvertAll(reel.symbols, image => GetSymbolId(image.sprite));
        }
    }

    internal void ShowPrompt()
    {
        gameObject.SetActive(true);
        StopReels();
        for (int column = 0; column < reels.Length; column++)
        {
            var reel = reels[column];
            for (int row = 0; row < reel.symbols.Length; row++)
            {
                SetSymbol(column, row, reel.promptSymbols[row]);
            }
        }
    }

    internal void StartRolling()
    {
        AudioManager.Instance?.StartSpinLoop(this);
        spinStartedAt = Time.time;
        foreach (var reel in reels)
        {
            if (reel.incoming == null)
            {
                reel.incoming = Instantiate(reel.symbols[0], reel.strip, false);
                reel.incoming.name = "Incoming Symbol";
                reel.incoming.rectTransform.anchoredPosition =
                    reel.symbols[0].rectTransform.anchoredPosition + Vector2.up * reel.pitch;
            }

            reel.roll = StartCoroutine(RollReel(reel));
        }
    }

    internal IEnumerator Land(IReadOnlyList<int> selection)
    {
        int[] centerSymbols = PlaceCenterSymbols(selection);
        float spinRemaining = minimumSpinDuration - (Time.time - spinStartedAt);
        if (spinRemaining > 0f) yield return new WaitForSeconds(spinRemaining);

        for (int col = 0; col < reels.Length; col++)
        {
            if (col > 0 && reelStopStagger > 0f) yield return new WaitForSeconds(reelStopStagger);
            reels[col].landingSymbol = centerSymbols[col];
        }

        yield return new WaitUntil(() => Array.TrueForAll(reels, reel => reel.roll == null));
        AudioManager.Instance?.StopSpinLoop(this);
        yield return HoldLandedSymbols(centerSymbols);

        foreach (var reel in reels)
        {
            ClearLandingAnimation(reel);
            foreach (var image in reel.symbols) SetImage(image, 0);
        }
    }

    private int[] PlaceCenterSymbols(IReadOnlyList<int> selection)
    {
        var symbols = new int[reels.Length];
        var availableColumns = new List<int> { 0, 1, 2 };
        for (int i = 0; i < selection.Count; i++)
        {
            int slot = selection.Count == reels.Length ? 0 : UnityEngine.Random.Range(0, availableColumns.Count);
            symbols[availableColumns[slot]] = selection[i];
            availableColumns.RemoveAt(slot);
        }
        return symbols;
    }

    private IEnumerator RollReel(ReelColumn reel)
    {
        bool blank = true;
        float stepTime = Mathf.Max(0.01f, symbolStepDuration);
        while (reel.landingSymbol < 0)
        {
            yield return ShiftReel(reel, blank ? 0 : UnityEngine.Random.Range(1, 4), stepTime, Ease.Linear);
            blank = !blank;
        }

        // Feed a blank on each side of the selected symbol so it finishes alone in the center.
        yield return ShiftReel(reel, 0, stepTime, Ease.Linear);
        yield return ShiftReel(reel, reel.landingSymbol, stepTime, Ease.Linear);
        yield return ShiftReel(reel, 0, stepTime * 2f, Ease.OutQuad);
        AudioManager.Instance?.PlayReelStop();
        reel.roll = null;
    }

    private IEnumerator ShiftReel(ReelColumn reel, int incomingSymbol, float duration, Ease ease)
    {
        SetImage(reel.incoming, incomingSymbol);
        reel.movement = reel.strip.DOAnchorPosY(reel.restPosition.y - reel.pitch, duration).SetEase(ease);
        yield return reel.movement.WaitForCompletion();
        reel.movement = null;

        SetImage(reel.symbols[2], GetSymbolId(reel.symbols[1].sprite));
        SetImage(reel.symbols[1], GetSymbolId(reel.symbols[0].sprite));
        SetImage(reel.symbols[0], incomingSymbol);
        SetImage(reel.incoming, 0);
        reel.strip.anchoredPosition = reel.restPosition;
    }

    private IEnumerator HoldLandedSymbols(int[] centerSymbols)
    {
        if (landedSymbolHoldDuration <= 0f) yield break;

        for (int col = 0; col < reels.Length; col++)
        {
            var style = GetStyle(centerSymbols[col]);
            if (style == null || style.landingAnimationPrefab == null) continue;

            var reel = reels[col];
            var center = reel.symbols[1];
            var animation = Instantiate(style.landingAnimationPrefab, center.rectTransform, false);
            var track = animation.AnimationState?.GetCurrent(0);
            if (track == null)
            {
                animation.gameObject.SetActive(false);
                Destroy(animation.gameObject);
                continue;
            }

            track.Loop = true;
            reel.landingAnimation = animation;
            center.enabled = false;
        }

        yield return new WaitForSeconds(landedSymbolHoldDuration);
    }

    private void ClearLandingAnimation(ReelColumn reel)
    {
        if (reel.landingAnimation == null) return;

        reel.landingAnimation.gameObject.SetActive(false);
        Destroy(reel.landingAnimation.gameObject);
        reel.landingAnimation = null;

        var center = reel.symbols[1];
        center.enabled = center.sprite != null;
    }

    private void OnDisable()
    {
        StopReels();
    }

    private void StopReels()
    {
        AudioManager.Instance?.StopSpinLoop(this);
        foreach (var reel in reels)
        {
            if (reel.roll != null) StopCoroutine(reel.roll);
            reel.roll = null;
            reel.movement?.Kill();
            reel.movement = null;
            reel.landingSymbol = -1;
            ClearLandingAnimation(reel);
            reel.strip.anchoredPosition = reel.restPosition;
            if (reel.incoming != null) SetImage(reel.incoming, 0);
        }
    }

    internal void SetSymbol(int column, int row, int symbolId)
    {
        SetImage(reels[column].symbols[row], symbolId);
    }

    private void SetImage(Image image, int symbolId)
    {
        var style = GetStyle(symbolId);
        image.sprite = style?.sprite;
        image.enabled = image.sprite != null;
        if (style != null) image.rectTransform.sizeDelta = style.displaySize;
    }

    private SymbolStyle GetStyle(int symbolId)
    {
        return symbolId switch
        {
            1 => green,
            2 => blue,
            3 => red,
            _ => null
        };
    }

    private int GetSymbolId(Sprite sprite)
    {
        if (sprite == null) return 0;
        if (sprite == green.sprite) return 1;
        if (sprite == blue.sprite) return 2;
        return sprite == red.sprite ? 3 : 0;
    }
}
