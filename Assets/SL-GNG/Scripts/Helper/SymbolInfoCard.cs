using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SymbolInfoCard : MonoBehaviour
{
    [Header("UI Component References")]
    [SerializeField] private Image cardBgImage;
    [SerializeField] private TMP_Text infoText;

    [Header("Pointer Sprites")]
    [Tooltip("Sprite used when card is on the RIGHT side of symbol (1st & 2nd reel - pointer points left)")]
    [SerializeField] private Sprite rightSideCardSprite;
    [Tooltip("Sprite used when card is on the LEFT side of symbol (3rd, 4th, 5th reel - pointer points right)")]
    [SerializeField] private Sprite leftSideCardSprite;

    [Tooltip("Alternative inspector alias for pointer pointing left (used for right side placement)")]
    [SerializeField] private Sprite leftPointSprite;
    [Tooltip("Alternative inspector alias for pointer pointing right (used for left side placement)")]
    [SerializeField] private Sprite rightPointSprite;

    [Header("Layout & Auto-Close Settings")]
    [Tooltip("Horizontal spacing from symbol center")]
    [SerializeField] private float xSpacing = 160f;
    [Tooltip("Vertical offset adjustment")]
    [SerializeField] private float yOffset = 0f;
    [Tooltip("Auto close duration in seconds")]
    [SerializeField] private float autoCloseDuration = 1.5f;

    private RectTransform rectTransform;
    private int activeCol = -1;
    private int activeRow = -1;
    private int activeSymbolId = -1;
    private GameManager cachedGameManager;
    private Coroutine autoCloseCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private Sprite GetRightSideSprite()
    {
        if (rightSideCardSprite != null) return rightSideCardSprite;
        if (leftPointSprite != null) return leftPointSprite;
        return null;
    }

    private Sprite GetLeftSideSprite()
    {
        if (leftSideCardSprite != null) return leftSideCardSprite;
        if (rightPointSprite != null) return rightPointSprite;
        return null;
    }

    public void ShowCard(int symbolId, int colIndex, int rowIndex, RectTransform symbolRect, GameManager gameManager)
    {
        // Toggle hide if clicking the exact same symbol position while visible
        if (gameObject.activeSelf && activeCol == colIndex && activeRow == rowIndex)
        {
            HideCard();
            return;
        }

        // Cancel any active auto-close timer
        if (autoCloseCoroutine != null)
        {
            StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = null;
        }

        activeCol = colIndex;
        activeRow = rowIndex;
        activeSymbolId = symbolId;
        cachedGameManager = gameManager;

        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        // 1. Position Card based on Reel / Slot Column Index
        // Columns 0 & 1 (1st and 2nd slot): RIGHT side of symbol
        // Columns 2, 3, 4 (3rd, 4th, 5th slot): LEFT side of symbol
        Vector3 symbolWorldPos = symbolRect != null ? symbolRect.position : transform.position;
        Vector3 localPos = transform.parent != null ? transform.parent.InverseTransformPoint(symbolWorldPos) : symbolWorldPos;

        float offsetDir = (colIndex < 2) ? Mathf.Abs(xSpacing) : -Mathf.Abs(xSpacing);
        rectTransform.localPosition = new Vector3(localPos.x + offsetDir, localPos.y + yOffset, localPos.z);

        // 2. Change Sprite Based on Side
        if (cardBgImage != null)
        {
            Sprite targetSprite = (colIndex < 2) ? GetRightSideSprite() : GetLeftSideSprite();
            if (targetSprite != null)
            {
                cardBgImage.sprite = targetSprite;
            }
        }

        // 3. Setup Info Text Content & TextMeshPro Alignment Settings
        SetupCardContent(symbolId, gameManager);

        gameObject.SetActive(true);

        // 4. Start 1.5s Auto Close Timer
        autoCloseCoroutine = StartCoroutine(AutoCloseTimer(autoCloseDuration));
    }

    private IEnumerator AutoCloseTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        HideCard();
    }

    public void RefreshCard(GameManager gameManager = null)
    {
        if (!gameObject.activeSelf || activeSymbolId < 0) return;
        if (gameManager != null) cachedGameManager = gameManager;
        SetupCardContent(activeSymbolId, cachedGameManager);

        // Reset auto close timer on refresh
        if (autoCloseCoroutine != null)
        {
            StopCoroutine(autoCloseCoroutine);
        }
        autoCloseCoroutine = StartCoroutine(AutoCloseTimer(autoCloseDuration));
    }

    private void SetupCardContent(int symbolId, GameManager gameManager)
    {
        if (infoText == null) return;

        var config = gameManager?.gameConfig;
        var symbolInfo = config?.symbols?.Find(symbol => symbol.id == symbolId);
        if (config?.gngFeatures != null)
        {
            string description = GetGngDescription(symbolId, config);
            if (description != null)
            {
                infoText.alignment = TextAlignmentOptions.Center;
                infoText.enableWordWrapping = true;
                infoText.text = description;
                return;
            }
        }

        string symbolNameLower = symbolInfo != null ? (symbolInfo.name ?? "").ToLower() : "";

        // Check if special symbol: Wild (ID 10), USpin (ID 11), MoneyBag (ID 12)
        bool isWild = (symbolId == 10) || (symbolInfo != null && symbolInfo.isWild) || symbolNameLower.Contains("wild");
        bool isUSpin = (symbolId == 11) || symbolNameLower.Contains("uspin");
        bool isMoneyBag = (symbolId == 12) || symbolNameLower.Contains("moneybag") || symbolNameLower.Contains("money bag");

        if (config?.gngFeatures == null && (isWild || isUSpin || isMoneyBag))
        {
            // SPECIAL SYMBOL: Text alignment CENTER
            infoText.alignment = TextAlignmentOptions.Center;
            infoText.enableWordWrapping = true;
if (isUSpin)
{
    infoText.text = "3 U-Spin symbols trigger the Wheel Bonus feature.";
}
else if (isMoneyBag)
{
    infoText.text = "3 Money Bag symbols trigger the Money Bag Collect feature.";
}
else if (isWild)
{
    infoText.text = "Substitutes for all symbols except U-Spin and Money Bag.";
}
        }
        else
        {
            // NORMAL SYMBOL: Text alignment FLUSH
            infoText.alignment = TextAlignmentOptions.Flush;
            infoText.enableWordWrapping = false;

            double betFactor = 1.0;
            if (gameManager != null)
            {
                if (gameManager.currentBetAmount > 0)
                {
                    betFactor = gameManager.currentBetAmount;
                }
                else if (gameManager.gameConfig != null && gameManager.gameConfig.availableBets != null &&
                         gameManager.gameConfig.availableBets.Count > gameManager.currentBetIndex &&
                         gameManager.currentBetIndex >= 0)
                {
                    betFactor = gameManager.gameConfig.availableBets[gameManager.currentBetIndex];
                }
                else
                {
                    betFactor = gameManager.currentBetIndex + 1;
                }
            }

            if (symbolInfo != null && symbolInfo.multipliers != null && symbolInfo.multipliers.Count > 0)
            {
                List<string> lines = new List<string>();
                int currentMatch = 5;

                for (int m = 0; m < symbolInfo.multipliers.Count; m++)
                {
                    double payout = symbolInfo.multipliers[m] * betFactor;
                    lines.Add($"<color=#FFC700>X{currentMatch}</color>   {payout.ToString("0.###")}");
                    currentMatch--;
                }

                infoText.text = string.Join("\n", lines);
            }
            else
            {
                infoText.text = "";
            }
        }
    }

    private static string GetGngDescription(int symbolId, GameConfig config)
    {
        var features = config.gngFeatures;
        var wild = features.wild;
        if (wild?.symbolId == symbolId)
        {
            string boost = "Multiplies winning lines.";
            if (wild.multipliers?.Count > 0)
            {
                int min = wild.multipliers.Min();
                int max = wild.multipliers.Max();
                boost = min == max ? $"{min}× on wins." : $"{min}×–{max}× on wins.";
            }
            string limit = wild.maxCombinedMultiplier > 0 ? $"\n{wild.maxCombinedMultiplier}× max combined." : "";
            return $"{boost}{limit}\nReplaces Eyes and monsters.";
        }

        var temple = features.templeRiches;
        if (temple?.symbolId == symbolId)
        {
            var substitutes = temple.substitutesFor?
                .Select(id => config.symbols?.Find(symbol => symbol.id == id)?.name)
                .Where(name => !string.IsNullOrEmpty(name))
                .ToArray();
            string boost = temple.multiplier > 0 ? $"{temple.multiplier}× when used in a win." : "Multiplies winning lines.";
            return substitutes?.Length > 0 ? $"{boost}\nReplaces {string.Join(", ", substitutes)}." : boost;
        }

        var scatter = features.scatterWheel;
        if (scatter?.symbolId == symbolId)
        {
            return scatter.minTrigger > 0
                ? $"Land {scatter.minTrigger}+ Scatter symbols anywhere to spin the wheels."
                : "Scatter symbols can trigger the wheels.";
        }

        var ultra = features.ultraWheel;
        if (ultra?.symbolId == symbolId)
        {
            return ultra.triggerReels?.Count > 0
                ? $"Land one on each of reels {string.Join(", ", ultra.triggerReels.Select(index => index + 1))} to start the bonus."
                : "Ultra Wheel symbols can trigger the bonus.";
        }

        return null;
    }

    public void HideCard()
    {
        if (autoCloseCoroutine != null)
        {
            StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = null;
        }

        activeCol = -1;
        activeRow = -1;
        activeSymbolId = -1;

        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (autoCloseCoroutine != null)
        {
            StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = null;
        }
    }
}
