using Battleship.API.DTOs;
using Battleship.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Battleship.API.Services;

public interface IPlayerService
{
    Task<PlayerResponse?> CreatePlayerAsync(int userId, CreatePlayerRequest request);
}

public class PlayerService : IPlayerService
{
    private readonly BattleshipDbContext _context;

    public PlayerService(BattleshipDbContext context)
    {
        _context = context;
    }

    public async Task<PlayerResponse?> CreatePlayerAsync(int userId, CreatePlayerRequest request)
    {
        // Kiểm tra User có tồn tại không
        var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);
        if (!userExists)
        {
            return null;
        }

        // Kiểm tra Group có tồn tại không
        var groupExists = await _context.Groups.AnyAsync(g => g.GroupId == request.GroupId);
        if (!groupExists)
        {
            return null;
        }

        // Kiểm tra duplicate: User đã có Player trong Group này chưa
        var existingPlayer = await _context.Players
            .FirstOrDefaultAsync(p => p.UserId == userId && p.GroupId == request.GroupId);

        if (existingPlayer != null)
        {
            return null; // Đã tồn tại Player trong Group này
        }

        // Tạo Player mới
        var player = new Player
        {
            UserId = userId,
            GroupId = request.GroupId,
            DisplayName = request.DisplayName,
            CurrentElo = 1000,
            ExpPoints = 0,
            CreatedAt = DateTime.UtcNow
        };

        _context.Players.Add(player);
        await _context.SaveChangesAsync();

        return new PlayerResponse(
            player.PlayerId,
            player.UserId,
            player.GroupId,
            player.DisplayName,
            player.CurrentElo ?? 1000,
            player.ExpPoints ?? 0
        );
    }
}
