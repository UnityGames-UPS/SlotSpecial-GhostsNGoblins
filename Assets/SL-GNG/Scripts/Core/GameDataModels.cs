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

    public List<ServerLineWin> lineWins;
    public List<ServerWildTransform> wildTransforms;
    public ServerScatterWheelResult scatterWheel;
    public ServerUltraWheelResult ultraWheel;
    public List<int> curiosityColumns;

    public double winAmount;
    public double grandTotalWin;
    public double netReturnRatio;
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
    public int wildSymbolId = 9;

    public double creditDivisor = 25;  // Credit divisor sent in initData

}

[Serializable]
public class SymbolInfo
{
    public int id;
    public string name;
    public List<double> multipliers;
    public string group;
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
    public PlayerData playerData;
}

[Serializable]
public class WinLine
{
    public int lineId;
    public int symbolId;
    public List<int> positions;  // Flat list: [row * 5 + col]
    public double winAmount;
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
        if (features?.HasGngFeatures != true)
        {
            throw new JsonSerializationException("Init must contain GNG feature settings.");
        }

        if (gameData.lines == null || gameData.lines.Count != gameData.totalLines ||
            gameData.lines.Any(line => line == null || line.Count != 5 || line.Any(row => row < 0 || row > 2)))
        {
            throw new JsonSerializationException("Invalid paylines for the GNG 5x3 reel grid.");
        }

        var config = new GameConfig
        {
            reelCount = 5,
            rowCount = 3,
            symbolCount = serverSymbols.Count,
            paylineCount = gameData.totalLines,
            paylines = gameData.lines,
            availableBets = gameData.bets,
            totalBets = gameData.totalBets?.Count == gameData.bets.Count &&
                        gameData.totalBets.All(bet => bet > 0 && !double.IsInfinity(bet))
                        ? gameData.totalBets : null,
            creditDivisor = gameData.creditDivisor > 0 ? gameData.creditDivisor : 25,
            gngFeatures = features,
            wildSymbolId = features.wild?.symbolId ?? 9,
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
        double winAmountVal = serverResponse.payload.winAmount;
        double totalPay = (gameConfig != null && gameConfig.creditDivisor > 0) ? betAmount * gameConfig.creditDivisor : betAmount * 25;
        var scatterWheel = serverResponse.payload.scatterWheel;
        double scatterWin = scatterWheel?.triggered == true ? scatterWheel.winInCash : 0;
        double newBalance = serverResponse.player?.balance ?? CalculateNewBalance(currentBalance, totalPay, winAmountVal + scatterWin);

        double grandTotalWinVal = serverResponse.payload.grandTotalWin > 0
            ? serverResponse.payload.grandTotalWin
            : winAmountVal + scatterWin;

        var result = new SpinResult
        {
            resultMatrix = ConvertReelsToMatrix(serverResponse.matrix),
            winAmount = winAmountVal,
            grandTotalWin = grandTotalWinVal,
            winLines = ConvertPaylineWins(serverResponse.payload.lineWins, gameConfig),
            wildMultipliersByPosition = ConvertWildTransforms(serverResponse.payload.wildTransforms, gameConfig),
            scatterWheel = scatterWheel,
            ultraWheel = serverResponse.payload.ultraWheel,
            curiosityColumns = serverResponse.payload.curiosityColumns,

            playerData = new PlayerData
            {
                balance = newBalance,
                currentBetIndex = 0
            }
        };

        return result;
    }

    private static List<List<int>> ConvertReelsToMatrix(List<List<string>> sourceReels)
    {
        if (sourceReels == null || sourceReels.Count == 0)
        {
            throw new JsonSerializationException("Spin result must contain a GNG reel matrix.");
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

    private static double CalculateNewBalance(double currentBalance, double totalPay, double winAmount)
    {
        return currentBalance + winAmount;
    }
}

#endregion
