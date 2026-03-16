using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShipCombatVR.VRLink.Core
{
    [Serializable]
    public class GameStateResponse
    {
        [JsonPropertyName("matchId")] public int matchId { get; set; }
        [JsonPropertyName("levelId")] public int levelId { get; set; }
        [JsonPropertyName("status")] public string status { get; set; }
        [JsonPropertyName("turnPlayerId")] public int turnPlayerId { get; set; }
        [JsonPropertyName("turnCount")] public int turnCount { get; set; }
        [JsonPropertyName("yourPlayerId")] public int yourPlayerId { get; set; }
        [JsonPropertyName("myBoard")] public BoardState myBoard { get; set; }
        [JsonPropertyName("opponentBoard")] public BoardState opponentBoard { get; set; }
        [JsonPropertyName("winnerId")] public int? winnerId { get; set; }
        [JsonPropertyName("isOpponentUsingVr")] public bool isOpponentUsingVr { get; set; }
    }

    [Serializable]
    public class BoardState
    {
        [JsonPropertyName("playerId")] public int playerId { get; set; }
        [JsonPropertyName("displayName")] public string displayName { get; set; }
        [JsonPropertyName("remainingShips")] public int remainingShips { get; set; }
        [JsonPropertyName("grid")] public List<GridCell> grid { get; set; }
        [JsonPropertyName("placedShips")] public List<PlacedShipDto> placedShips { get; set; }
    }

    [Serializable]
    public class PlacedShipDto
    {
        [JsonPropertyName("modelCode")] public string modelCode { get; set; }
        [JsonPropertyName("x")] public int x { get; set; }
        [JsonPropertyName("y")] public int y { get; set; }
        [JsonPropertyName("rotation")] public int rotation { get; set; }
        [JsonPropertyName("isSunk")] public bool isSunk { get; set; }
    }

    [Serializable]
    public class GridCell
    {
        [JsonPropertyName("x")] public int x { get; set; }
        [JsonPropertyName("y")] public int y { get; set; }
        [JsonPropertyName("status")] public string status { get; set; }
    }
}