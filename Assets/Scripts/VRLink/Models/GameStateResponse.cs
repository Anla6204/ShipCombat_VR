using System;
using System.Collections.Generic;

namespace ShipCombatVR.VRLink.Core
{
    [Serializable]
    public class GameStateResponse
    {
        public int matchId;
        public int currentPlayerId;
        public List<PlayerState> players;
        public bool isGameOver;
        public int winnerId;
    }

    [Serializable]
    public class PlayerState
    {
        public int playerId;
        public string username;
        public List<ShipData> ships;
        public List<ShotData> shots;
    }

    [Serializable]
    public class ShipData
    {
        public string type;
        public int size;
        public int x;
        public int y;
        public bool isHorizontal;
        public int health;
    }

    [Serializable]
    public class ShotData
    {
        public int x;
        public int y;
        public bool isHit;
    }
}
