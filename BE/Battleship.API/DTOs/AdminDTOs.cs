namespace Battleship.API.DTOs;

public record UserDto(
    int UserId,
    string Username,
    string? Email,
    string? Role,
    DateTime? CreatedAt
);

public record UserDetailDto(
    int UserId,
    string Username,
    string? Email,
    string? Role,
    DateTime? CreatedAt,
    int? PlayerId,
    string? DisplayName,
    int CurrentElo,
    int ExpPoints,
    int TotalGames,
    int Wins,
    int Losses,
    double WinRate
) : UserDto(UserId, Username, Email, Role, CreatedAt);

public record CreateLevelRequest(
    string LevelName,
    int BoardSize,
    int TimeLimit
);

public record UpdateLevelRequest(
    int BoardSize,
    int TimeLimit
);

public record LevelShipConfigRequestItem(
    int ShipTypeId,
    int Quantity
);

public record UpdateUserRoleRequest(
    string Role
);

public record ShipTypeDto(
    int ShipTypeId,
    string ShipName,
    int Size,
    string? ModelCode
);
