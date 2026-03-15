using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShipCombatVR.VRLink.Core
{
    [Serializable]
    public class GameStateResponse
    {
        [JsonPropertyName("matchId")]
        public int matchId { get; set; }

        [JsonPropertyName("status")]
        public string status { get; set; }

        [JsonPropertyName("turnPlayerId")]
        public int turnPlayerId { get; set; }

        [JsonPropertyName("turnCount")]
        public int turnCount { get; set; }

        [JsonPropertyName("yourPlayerId")]
        public int yourPlayerId { get; set; }

        [JsonPropertyName("myBoard")]
        public BoardData myBoard { get; set; }

        [JsonPropertyName("opponentBoard")]
        public BoardData opponentBoard { get; set; }

        [JsonPropertyName("winnerId")]
        public int? winnerId { get; set; }

        [JsonPropertyName("isOpponentUsingVr")]
        public bool isOpponentUsingVr { get; set; }
    }

    [Serializable]
    public class BoardData
    {
        [JsonPropertyName("ships")]
        public List<ShipData> ships { get; set; }

        [JsonPropertyName("shots")]
        public List<ShotData> shots { get; set; }
    }

    [Serializable]
    public class ShipData
    {
        [JsonPropertyName("type")]
        public string type { get; set; }

        [JsonPropertyName("size")]
        public int size { get; set; }

        [JsonPropertyName("x")]
        public int x { get; set; }

        [JsonPropertyName("y")]
        public int y { get; set; }

        [JsonPropertyName("isHorizontal")]
        public bool isHorizontal { get; set; }

        [JsonPropertyName("health")]
        public int health { get; set; }

        [JsonPropertyName("isSunk")]
        public bool isSunk { get; set; }
    }

    [Serializable]
    public class ShotData
    {
        [JsonPropertyName("x")]
        public int x { get; set; }

        [JsonPropertyName("y")]
        public int y { get; set; }

        [JsonPropertyName("isHit")]
        public bool isHit { get; set; }
    }
}
