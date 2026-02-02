namespace Battleship.API.DTOs;

public record RegisterRequest(
    string Username,
    string Password,
    string Email
);

public record LoginRequest(
    string Username,
    string Password
);

public record AuthResponse(
    int UserId,
    string Username,
    string Role,
    string Token
);
