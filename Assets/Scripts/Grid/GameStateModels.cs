using System;
using System.Collections.Generic;

[Serializable]
public class GameStateResponse
{
    public int matchId;
    public int levelId;
    public string status;
    public int turnPlayerId;
    public int yourPlayerId;
    public BoardState myBoard;
    public BoardState opponentBoard;
    public int? winnerId;
    public bool isOpponentUsingVr;
}

[Serializable]
public class BoardState
{
    public int playerId;
    public string displayName;
    public int remainingShips;
    public List<GridCell> grid;
    public List<PlacedShipDto> placedShips;
}

[Serializable]
public class PlacedShipDto
{
    public string modelCode; 
    public int x;
    public int y;
    public int rotation;
    public bool isSunk;
}

[Serializable]
public class GridCell
{
    public int x;
    public int y;
    public string status; // "Ship", "Hit", "Miss", "Sunk"
}

[Serializable]
public class ShotResult
{
    public int x;
    public int y;
    public string result;
    public int playerId;
}

[Serializable]
public class FireRequest { public int x; public int y; }
