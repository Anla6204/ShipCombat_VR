namespace Battleship.API.DTOs;

public record CreatePlayerRequest(
    int GroupId,
    string DisplayName
);

public record PlayerResponse(
    int PlayerId,
    int UserId,
    int GroupId,
    string DisplayName,
    int CurrentElo,
    int ExpPoints
);
