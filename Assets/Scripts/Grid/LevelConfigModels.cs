using System;
using System.Collections.Generic;

[Serializable]
public class LevelConfig
{
    public int levelId;
    public string levelName;
    public int boardSize;
    public int timeLimit;
    public int eloMin;
    public int eloMax;
    public int eloPoints;
    public List<ShipConfig> ships;
}

[Serializable]
public class ShipConfig
{
    public int shipTypeId;
    public string shipName;
    public int size;
    public string modelCode;
    public string shapePattern;
    public int quantity;
}
