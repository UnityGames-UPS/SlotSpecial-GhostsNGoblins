using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

#region Server Communication Models

[Serializable]
public class InitData
{
    public string id = "initData";
    public ServerGameData gameData;
    public ServerFeatures features;
    public ServerUIData uiData;
    public ServerPlayer player;
    public JackpotData jackpotData;
}

[Serializable]
public class JackpotData
{
    public JackpotValues values;//jackpotfeature

}

[Serializable]
public class JackpotValues
{
    public string miniJackpot;
    public string minorJackpot;
    public string majorJackpot;
    public string grandJackpot;
}

[Serializable]
public class JackpotSyncData
{
    public string gameId;
    public JackpotValues values;
}

[Serializable]
public class ServerGameData
{
    public List<List<int>> lines;
    public List<double> bets;
    public List<double> totalBets;
    public double creditDivisor = 25;
    public int totalLines;
}

[Serializable]
public class ServerFeatures
{
    public USpinFeature uSpin;
    public MoneyBagFeature moneyBag;
    public FreeGamesFeature freeGames;
    public int betMultiplier;
    public int maxWinMultiplier;
    public int minWinMultiplier;

    public WildFeature wild;
    public TempleRichesFeature templeRiches;
    public MixedSevensFeature mixedSevens;
    public ScatterWheelFeature scatterWheel;
    public UltraWheelFeature ultraWheel;

    internal bool HasGngFeatures => wild != null || templeRiches != null || mixedSevens != null ||
                                    scatterWheel != null || ultraWheel != null;
}

[Serializable]
public class WildFeature
{
    public int symbolId;
    public List<int> multipliers;
    public int maxCombinedMultiplier;
}

[Serializable]
public class TempleRichesFeature
{
    public int symbolId;
    public int multiplier;
    public List<int> substitutesFor;
}

[Serializable]
public class MixedSevensFeature
{
    public List<int> symbolIds;
    public int minMatch;
    public List<double> payout;
}

[Serializable]
public class ScatterWheelFeature
{
    public bool enabled;
    public int symbolId;
    public int minTrigger;
    public List<ScatterWheelConfig> wheels;
}

[Serializable]
public class ScatterWheelConfig
{
    public int reelIndex;
    public List<double> segments;
}

[Serializable]
public class UltraWheelFeature
{
    public bool enabled;
    public int symbolId;
    public List<int> triggerReels;
    public List<int> bonusStops;
    public List<UltraWheelConfig> wheels;
    public JToken activeState;
}

[Serializable]
public class UltraWheelConfig
{
    public List<double> segments;
}

[Serializable]
public class USpinFeature
{
    public bool enabled;
    public int minTrigger;
    public int symbolId;
    public List<USpinSegment> segments;
}

[Serializable]
public class USpinSegment
{
    public int sliceIndex;
    public string type;
    public double multiplier;
    public int freeGames;
}

[Serializable]
public class MoneyBagFeature
{
    public bool enabled;
    public int minTrigger;
    public int symbolId;
    public int bagCount;
}

[Serializable]
public class FreeGamesFeature
{
    public bool enabled;
    public double payMultiplier;
    public int maxTotalFreeGames;
}

[Serializable]
public class ExtraSpinsData
{
    [JsonProperty("2")] public int _2; // Keep for safety/compatibility with UI
    [JsonProperty("3")] public int _3;
    [JsonProperty("4")] public int _4;
    [JsonProperty("5")] public int _5;
}

[Serializable]
public class ServerUIData
{
    public PaylineData paylines;
}

[Serializable]
public class PaylineData
{
    public List<ServerSymbolInfo> symbols;
}

[Serializable]
public class ServerSymbolInfo
{
    public int id;
    public string name;
    public string group;
    public List<double> multiplier; // Keep for fallback compatibility
    public List<double> payout;
    public string description;
    public int minMatch;
}


[Serializable]
public class ServerPlayer
{
    public double balance;
}

// ============================================================================
// FIXED: Server Response Models - Must match actual server JSON structure
// ============================================================================

[Serializable]
public class ServerSpinResponse
{
    public string id = "ResultData";
    public bool success;
    public List<List<string>> matrix; // Root level matrix sent by server
    public ServerPlayerBalance player;
    public ServerPayload payload;
}

[Serializable]
public class ServerPlayerBalance
{
    public double? balance; // Nullable because server sends null
}

[Serializable]
public class ServerPayload
{
    public List<List<string>> reels;        // Keep for fallback compatibility
    public double totalWin;                  // Keep for fallback compatibility
    public int scatterCount;
    public bool scatterTriggered;
    public bool isRoundOver;                 // True when free spin round is over
    public double totalRoundWin;             // Total round win (at payload level when isRoundOver)

    public List<ServerLineWin> lineWins;
    public List<ServerWildTransform> wildTransforms;
    public ServerScatterWheelResult scatterWheel;
    public ServerUltraWheelResult ultraWheel;
    public List<int> curiosityColumns;

    // CNY fields
    public double winAmount;
    public double grandTotalWin;
    public double netReturnRatio;
    public List<ServerWaysWin> waysWins;
    public ServerUSpinResult uSpin;
    public ServerMoneyBagResult moneyBag;
    public ServerFreeGamesResult freeGames;
}

[Serializable]
public class ServerLineWin
{
    public int lineIndex;
    public int symbolId;
    public List<ServerPosition> matchedPositions;
    public double winInCash;
}

[Serializable]
public class ServerWaysWin
{
    public int symbolId;
    public int matchCount;
    public int waysCount;
    public List<ServerPosition> matchedPositions;
    public double basePayout;
    public double appliedMultiplier;
    public double winInCredits;
    public double winInCash;
    public string winType;
}

[Serializable]
public class ServerPosition
{
    public int row;
    public int col;
}

[Serializable]
public class ServerWildTransform : ServerPosition
{
    public int multiplier;
}

[Serializable]
public class ServerScatterWheelResult
{
    public bool triggered;
    public int count;
    public List<ServerPosition> positions;
    public List<ServerScatterWheelSpin> spins;
    public double winInCash;
}

[Serializable]
public class ServerUltraWheelResult
{
    public bool triggered;
    public bool active;
    public string stage;
    public List<ServerPosition> positions;
    public List<int> bonusStop;
    public List<int> wheelIndex;
    public List<int> sliceIndex;
    public List<double> wheelMultiplier;
    public double? winInCash;

    public bool StartsBonus => triggered && active && stage == "BONUS_STOP";
    public bool HasWheelSelection => active && stage == "WHEEL_SPIN";
    public bool HasWheelPayout => !active && stage == "COMPLETED";
}

[Serializable]
public class ServerScatterWheelSpin : ServerPosition
{
    public int wheelIndex;
    public int wheel;
    public int sliceIndex;
    public double? wheelMultiplier;
    public double? credits;
    public double winInCash;

    public double WedgeValue => wheelMultiplier ?? credits ?? 0;
}

[Serializable]
public class ServerUSpinResult
{
    public bool triggered;
    public ServerUSpinResultDetail result;
}

[Serializable]
public class ServerUSpinResultDetail
{
    public int sliceIndex;
    public string type;
    public double multiplierAwarded;
    public int freeGamesAwarded;
    public double winInCash;
}

[Serializable]
public class ServerMoneyBagResult
{
    public bool triggered;
    public ServerMoneyBagResultDetail result;
}

[Serializable]
public class ServerMoneyBagResultDetail
{
    public int pickedIndex;
    public List<int> revealed;
    public int creditsAwarded;
    public double winInCash;
}

[Serializable]
public class ServerFreeGamesResult
{
    public bool triggered;
    public int totalAwarded;
    public int played;
    public double totalFreeGamesWin;
}

// ============================================================================
// Client-Side Spin Request
// ============================================================================

[Serializable]
public class SpinRequest
{
    public string type = "SPIN";
    public SpinPayload payload;
}

[Serializable]
public class SpinPayload
{
    public int betIndex;
    public bool isFreeSpin;
}

[Serializable]
public class JackpotOpenRequest
{
    public string type = "JACKPOT_OPEN";
    public JackpotOpenPayload payload = new JackpotOpenPayload();
}

[Serializable]
public class JackpotOpenPayload
{
  public string tier;
}


#endregion

#region Game Configuration (Client Side Converted)

[Serializable]
public class GameConfig
{
    public int reelCount = 5;
    public int rowCount = 3;
    public int symbolCount = 13;
    public int paylineCount = 243;
    public List<List<int>> paylines;
    public List<double> availableBets;
    public List<double> totalBets;
    public List<SymbolInfo> symbols;
    public ServerFeatures gngFeatures;

    // Wild configuration
    public int wildSymbolId = 10;      // Base wild (10)

    // Scatter configuration
    public int scatterSymbolId = 11;   // USpin is ID 11

    public int betMultiplier = 1;      // CNY is cash-bet based, multiplier default is 1
    public double creditDivisor = 25;  // Credit divisor sent in initData
    public int maxWinMultiplier = 10000;
    public int minWinMultiplier = 10;
    public int initialFreeSpins = 12;
    public ExtraSpinsData extraSpinsData; // Keep to avoid compilation error in UI

    // uSpin
    public List<USpinSegment> uSpinSegments;
}

[Serializable]
public class SymbolInfo
{
    public int id;
    public string name;
    public List<double> multipliers;
    public string group;
    public bool isWild;
    public bool isScatter;
    public int wildMultiplier = 1;
    public int minMatch;
}

#endregion

#region Player & Game State (Client Side)

[Serializable]
public class PlayerData
{
    public double balance;
    public int currentBetIndex;
}

[Serializable]
public class SpinResult
{
    public List<List<int>> resultMatrix;  // Client uses int matrix
    public double winAmount;
    public double grandTotalWin;
    public List<WinLine> winLines;
    public Dictionary<int, int> wildMultipliersByPosition;
    public ServerUltraWheelResult ultraWheel;
    public ServerScatterWheelResult scatterWheel;
    public List<int> curiosityColumns; // Backend reel numbers are 1-based.
    public bool usesGngPaylines;
    public PlayerData playerData;
    public FreeSpinData freeSpinData;
    public ScatterData scatterData;
    public OverlayScatterData overlayScatterData; // Keep for safety/UI compilation
    public Dictionary<string, int> stickyWilds;  // Keep for safety/UI compilation

    // Server-authoritative free spin state
    public int serverSpinsRemaining;
    public int serverSpinsUsed;
    public int serverTotalSpins;
    public double serverTotalRoundWin;
    public bool isRoundOver;
    
    // Server-authoritative wheel data
    public USpinResultData uSpinData;
    public MoneyBagResultData moneyBagData;

    public double GetMoneyBagWin()
    {
        return (moneyBagData != null && moneyBagData.triggered) ? moneyBagData.winInCash : 0;
    }

    public double GetUSpinCashWin()
    {
        return (uSpinData != null && uSpinData.triggered && uSpinData.type == "MULTIPLIER") ? uSpinData.winInCash : 0;
    }

    public double GetTotalFeatureDeferredWins()
    {
        return GetMoneyBagWin() + GetUSpinCashWin();
    }
}

[Serializable]
public class WinLine
{
    public int lineId;
    public int symbolId;
    public List<int> positions;  // Flat list: [row * 5 + col]
    public double winAmount;
}

[Serializable]
public class FreeSpinData
{
    public bool isTriggered;
    public int spinsAwarded;
    public int remainingSpins;
    public bool isBought;
}

[Serializable]
public class ScatterData
{
    public bool isTriggered;
    public int scatterCount;
    public double winAmount;
}

[Serializable]
public class OverlayScatterData
{
    public bool isTriggered;
    public int count;
    public int extraSpins;
    public List<List<int>> positions;
}

[Serializable]
public class USpinResultData
{
    public bool triggered;
    public int sliceIndex;
    public string type;
    public double multiplierAwarded;
    public int freeGamesAwarded;
    public double winInCash;
}

[Serializable]
public class MoneyBagResultData
{
    public bool triggered;
    public int pickedIndex;
    public List<int> revealed;
    public int creditsAwarded;
    public double winInCash;
}

#endregion

#region Platform Communication

[Serializable]
public class AuthData
{
    public string token;
    public string socketURL;
    public string nameSpace;
}

#endregion

#region Enums

public enum GameState
{
    Initializing,
    Idle,
    Spinning,
    Stopping,
    ShowingWin,
    FreeSpinMode,
    UltraWheelIntro,
    UltraWheelAwaitingMiniSpin,
    UltraWheelMiniReels,
    UltraWheelAwaitingWheelSpin,
    UltraWheelSpinning,
    UltraWheelShowingPayout,
    UltraWheelAwaitingTake
}

public enum SpinSpeed
{
    Normal,
    Turbo,
    QuickSpin
}

public enum WinPopupType
{
    RegularWin,         // Normal credit win (multiplier < 500x)
    BigWin,             // Big win (multiplier >= 500x)
    FreeSpinTrigger,    // Free spins awarded from wheel
    MoneyBagCollect,    // Money bag feature collect
    FreeSpinComplete    // All free spins completed
}

#endregion

#region Helper Classes for Conversion

/// <summary>
/// Converts server data to client GameConfig
/// </summary>
public static class InitDataConverter
{
    internal static GameConfig ConvertToGameConfig(InitData serverData)
    {
        var gameData = serverData?.gameData;
        var serverSymbols = serverData?.uiData?.paylines?.symbols;
        if (gameData?.bets == null || gameData.bets.Count == 0 || serverSymbols == null)
        {
            throw new JsonSerializationException("Init must contain bet options and symbol data.");
        }

        var features = serverData.features;
        bool hasGngFeatures = features?.HasGngFeatures == true;
        if (hasGngFeatures &&
            (gameData.lines == null || gameData.lines.Count != gameData.totalLines ||
             gameData.lines.Any(line => line == null || line.Count != 5 || line.Any(row => row < 0 || row > 2))))
        {
            throw new JsonSerializationException("Invalid paylines for the GNG 5x3 reel grid.");
        }

        var config = new GameConfig
        {
            reelCount = 5,
            rowCount = hasGngFeatures ? 3 : (gameData.totalLines == 1024 ? 4 : 3),
            symbolCount = serverSymbols.Count,
            paylineCount = gameData.totalLines,
            paylines = gameData.lines,
            availableBets = gameData.bets,
            totalBets = gameData.totalBets?.Count == gameData.bets.Count &&
                        gameData.totalBets.All(bet => bet > 0 && !double.IsInfinity(bet))
                        ? gameData.totalBets : null,
            creditDivisor = gameData.creditDivisor > 0 ? gameData.creditDivisor : 25,
            gngFeatures = hasGngFeatures ? features : null,
            symbols = new List<SymbolInfo>()
        };

        foreach (var serverSymbol in serverSymbols)
        {
            var symbolInfo = new SymbolInfo
            {
                id = serverSymbol.id,
                name = serverSymbol.name,
                multipliers = new List<double>(),
                group = serverSymbol.group,
                isWild = features?.wild != null ? serverSymbol.id == features.wild.symbolId :
                    serverSymbol.name.ToLower().Contains("wild"),
                isScatter = hasGngFeatures
                    ? serverSymbol.id == features.scatterWheel?.symbolId || serverSymbol.id == features.ultraWheel?.symbolId
                    : serverSymbol.name.ToLower().Contains("scatter") ||
                      serverSymbol.name.ToLower().Contains("uspin") ||
                      serverSymbol.name.ToLower().Contains("moneybag"),
                minMatch = serverSymbol.minMatch
            };

            // Store raw payout values for info page
            if (serverSymbol.payout != null)
            {
                for (int i = serverSymbol.payout.Count - 1; i >= 0; i--)
                {
                    symbolInfo.multipliers.Add(serverSymbol.payout[i]);
                }
            }
            config.symbols.Add(symbolInfo);

            if (symbolInfo.isWild)
            {
                config.wildSymbolId = symbolInfo.id;
            }
            if (!hasGngFeatures && symbolInfo.isScatter && symbolInfo.name.ToLower().Contains("uspin"))
            {
                config.scatterSymbolId = symbolInfo.id;
            }
        }

        if (features?.scatterWheel != null)
        {
            config.scatterSymbolId = features.scatterWheel.symbolId;
        }

        if (features != null)
        {
            config.betMultiplier = serverData.features.betMultiplier > 0 ? serverData.features.betMultiplier : 1;
            config.maxWinMultiplier = serverData.features.maxWinMultiplier;
            config.minWinMultiplier = serverData.features.minWinMultiplier;

            if (serverData.features.freeGames != null)
            {
                config.initialFreeSpins = serverData.features.freeGames.maxTotalFreeGames;
            }

            if (serverData.features.uSpin != null && serverData.features.uSpin.segments != null)
            {
                config.uSpinSegments = serverData.features.uSpin.segments;
            }
        }

        return config;
    }

    internal static PlayerData ConvertToPlayerData(ServerPlayer serverPlayer, int defaultBetIndex = 0)
    {
        if (serverPlayer == null)
        {
            throw new JsonSerializationException("Init must contain player data.");
        }

        return new PlayerData
        {
            balance = serverPlayer.balance,
            currentBetIndex = defaultBetIndex
        };
    }

    /// <summary>
    /// Converts server response to client SpinResult
    /// </summary>
    internal static SpinResult ConvertServerResponseToSpinResult(ServerSpinResponse serverResponse, double currentBalance, double betAmount, GameConfig gameConfig)
    {
        double winAmountVal = serverResponse.payload.winAmount > 0 ? serverResponse.payload.winAmount : serverResponse.payload.totalWin;
        double totalPay = (gameConfig != null && gameConfig.creditDivisor > 0) ? betAmount * gameConfig.creditDivisor : betAmount * 25;
        var scatterWheel = serverResponse.payload.scatterWheel;
        double scatterWin = scatterWheel?.triggered == true ? scatterWheel.winInCash : 0;
        double newBalance = serverResponse.player?.balance ?? CalculateNewBalance(currentBalance, totalPay, winAmountVal + scatterWin);

        int spinsRemaining = 0;
        int spinsUsed = 0;
        int totalSpins = 0;
        double totalRoundWin = 0;
        bool isRoundOver = false;

        if (serverResponse.payload.freeGames != null)
        {
            spinsRemaining = serverResponse.payload.freeGames.totalAwarded - serverResponse.payload.freeGames.played;
            spinsUsed = serverResponse.payload.freeGames.played;
            totalSpins = serverResponse.payload.freeGames.totalAwarded;
            totalRoundWin = serverResponse.payload.freeGames.totalFreeGamesWin;
            isRoundOver = serverResponse.payload.freeGames.played >= serverResponse.payload.freeGames.totalAwarded && serverResponse.payload.freeGames.totalAwarded > 0;
        }
        else
        {
            isRoundOver = serverResponse.payload.isRoundOver;
            totalRoundWin = serverResponse.payload.totalRoundWin;
        }

        double grandTotalWinVal = serverResponse.payload.grandTotalWin > 0 
            ? serverResponse.payload.grandTotalWin 
            : (winAmountVal + scatterWin + (serverResponse.payload.moneyBag != null && serverResponse.payload.moneyBag.result != null ? serverResponse.payload.moneyBag.result.winInCash : 0) + (serverResponse.payload.uSpin != null && serverResponse.payload.uSpin.result != null ? serverResponse.payload.uSpin.result.winInCash : 0));

        var result = new SpinResult
        {
            resultMatrix = ConvertReelsToMatrix(serverResponse.payload.reels, serverResponse.matrix, serverResponse.payload.waysWins, gameConfig),
            winAmount = winAmountVal,
            grandTotalWin = grandTotalWinVal,
            winLines = serverResponse.payload.lineWins != null
                ? ConvertPaylineWins(serverResponse.payload.lineWins, gameConfig)
                : ConvertWinningLines(serverResponse.payload.waysWins, gameConfig),
            wildMultipliersByPosition = ConvertWildTransforms(serverResponse.payload.wildTransforms, gameConfig),
            scatterWheel = scatterWheel,
            ultraWheel = serverResponse.payload.ultraWheel,
            curiosityColumns = serverResponse.payload.curiosityColumns,
            usesGngPaylines = serverResponse.payload.lineWins != null,

            playerData = new PlayerData
            {
                balance = newBalance,
                currentBetIndex = 0
            },

            freeSpinData = (serverResponse.payload.freeGames != null && serverResponse.payload.freeGames.triggered)
                ? new FreeSpinData
                {
                    isTriggered = true,
                    spinsAwarded = serverResponse.payload.freeGames.totalAwarded,
                    remainingSpins = serverResponse.payload.freeGames.totalAwarded - serverResponse.payload.freeGames.played,
                    isBought = false
                }
                : null,

            scatterData = serverResponse.payload.scatterTriggered
                ? new ScatterData
                {
                    isTriggered = true,
                    scatterCount = serverResponse.payload.scatterCount,
                    winAmount = 0
                }
                : null,

            overlayScatterData = null,
            stickyWilds = null,

            serverSpinsRemaining = spinsRemaining,
            serverSpinsUsed = spinsUsed,
            serverTotalSpins = totalSpins,
            serverTotalRoundWin = totalRoundWin,
            isRoundOver = isRoundOver,
            
            uSpinData = (serverResponse.payload.uSpin != null && serverResponse.payload.uSpin.triggered && serverResponse.payload.uSpin.result != null)
                ? new USpinResultData
                {
                    triggered = true,
                    sliceIndex = serverResponse.payload.uSpin.result.sliceIndex,
                    type = serverResponse.payload.uSpin.result.type,
                    multiplierAwarded = serverResponse.payload.uSpin.result.multiplierAwarded,
                    freeGamesAwarded = serverResponse.payload.uSpin.result.freeGamesAwarded,
                    winInCash = serverResponse.payload.uSpin.result.winInCash
                }
                : null,
                
            moneyBagData = (serverResponse.payload.moneyBag != null && serverResponse.payload.moneyBag.triggered && serverResponse.payload.moneyBag.result != null)
                ? new MoneyBagResultData
                {
                    triggered = true,
                    pickedIndex = serverResponse.payload.moneyBag.result.pickedIndex,
                    revealed = serverResponse.payload.moneyBag.result.revealed,
                    creditsAwarded = serverResponse.payload.moneyBag.result.creditsAwarded,
                    winInCash = serverResponse.payload.moneyBag.result.winInCash
                }
                : null
        };

        return result;
    }

    private static List<List<int>> ConvertReelsToMatrix(List<List<string>> serverReels, List<List<string>> serverMatrix, List<ServerWaysWin> waysWins, GameConfig gameConfig)
    {
        var sourceReels = serverMatrix ?? serverReels;
        int rowCount = gameConfig != null ? gameConfig.rowCount : 3;

        if (sourceReels == null || sourceReels.Count == 0)
        {
            UnityEngine.Debug.LogError("Invalid server reels/matrix: sourceReels is null or empty");
            return GenerateDefaultMatrix(rowCount);
        }

        int totalRows = sourceReels.Count;
        int totalCols = sourceReels[0].Count;

        var matrix = new List<List<int>>();

        for (int col = 0; col < totalCols; col++)
        {
            var column = new List<int>();
            for (int row = 0; row < totalRows; row++)
            {
                if (col >= sourceReels[row].Count)
                {
                    UnityEngine.Debug.LogError($"Invalid server data at row {row}, col {col}");
                    column.Add(0);
                    continue;
                }

                string symbolStr = sourceReels[row][col];
                if (!int.TryParse(symbolStr, out int symbolId))
                {
                    UnityEngine.Debug.LogError($"Failed to parse symbol: {symbolStr}");
                    column.Add(0);
                    continue;
                }

                column.Add(symbolId);
            }
            matrix.Add(column);
        }

        return matrix;
    }

    private static List<List<int>> GenerateDefaultMatrix(int rowCount)
    {
        var matrix = new List<List<int>>();
        for (int col = 0; col < 5; col++)
        {
            var column = new List<int>();
            for (int row = 0; row < rowCount; row++)
            {
                column.Add(0);
            }
            matrix.Add(column);
        }
        return matrix;
    }

    private static Dictionary<int, int> ConvertWildTransforms(List<ServerWildTransform> serverTransforms, GameConfig gameConfig)
    {
        if (serverTransforms == null || serverTransforms.Count == 0) return null;

        int reelCount = gameConfig?.reelCount ?? 5;
        int rowCount = gameConfig?.rowCount ?? 3;
        var multipliers = new Dictionary<int, int>();
        foreach (var transform in serverTransforms)
        {
            if (transform == null || transform.row < 0 || transform.row >= rowCount ||
                transform.col < 0 || transform.col >= reelCount) continue;

            multipliers[transform.row * reelCount + transform.col] = transform.multiplier;
        }

        return multipliers;
    }

    private static List<WinLine> ConvertPaylineWins(List<ServerLineWin> serverLineWins, GameConfig gameConfig)
    {
        int reelCount = gameConfig?.reelCount ?? 5;
        int rowCount = gameConfig?.rowCount ?? 3;
        var winLines = new List<WinLine>(serverLineWins.Count);

        foreach (var lineWin in serverLineWins)
        {
            if (lineWin == null) continue;

            var flatPositions = new List<int>();
            if (lineWin.matchedPositions != null)
            {
                foreach (var position in lineWin.matchedPositions)
                {
                    if (position == null || position.row < 0 || position.row >= rowCount ||
                        position.col < 0 || position.col >= reelCount) continue;

                    flatPositions.Add(position.row * reelCount + position.col);
                }
            }

            winLines.Add(new WinLine
            {
                lineId = lineWin.lineIndex,
                symbolId = lineWin.symbolId,
                positions = flatPositions,
                winAmount = lineWin.winInCash
            });
        }

        return winLines;
    }

    private static List<WinLine> ConvertWinningLines(List<ServerWaysWin> serverWaysWins, GameConfig gameConfig)
    {
        var winLines = new List<WinLine>();
        if (serverWaysWins == null) return winLines;

        int index = 0;
        foreach (var waysWin in serverWaysWins)
        {
            var flatPositions = new List<int>();
            if (waysWin.matchedPositions != null)
            {
                foreach (var pos in waysWin.matchedPositions)
                {
                    int flatIndex = pos.row * 5 + pos.col;
                    flatPositions.Add(flatIndex);
                }
            }

            winLines.Add(new WinLine
            {
                lineId = index++,
                symbolId = waysWin.symbolId,
                positions = flatPositions,
                winAmount = waysWin.winInCash
            });
        }

        return winLines;
    }

    private static double CalculateNewBalance(double currentBalance, double totalPay, double winAmount)
    {
        return currentBalance + winAmount;
    }
}

#endregion
