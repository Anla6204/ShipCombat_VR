namespace Battleship.API.DTOs;

public record GameLevelResponse(
    int LevelId,
    string LevelName,
    int BoardSize,
    int TimeLimit
);

public record ShipConfigResponse(
    int ShipTypeId,
    string ShipName,
    int Size,
    string? ModelCode,
    int Quantity
);

public record LevelConfigResponse(
    int LevelId,
    string LevelName,
    int BoardSize,
    int TimeLimit,
    List<ShipConfigResponse> Ships
);
