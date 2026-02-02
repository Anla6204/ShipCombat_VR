using Battleship.API.DTOs;
using Battleship.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Battleship.API.Services;

public interface IAdminService
{
    Task<(List<UserDto> Users, int TotalCount)> GetUsersAsync(int page, int size, string? keyword);
    Task<UserDetailDto?> GetUserDetailAsync(int userId);
    Task<GameLevel> CreateLevelAsync(CreateLevelRequest request);
    Task<GameLevel?> UpdateLevelAsync(int levelId, UpdateLevelRequest request);
    Task<bool> ConfigureLevelShipsAsync(int levelId, List<LevelShipConfigRequestItem> configs);
    Task<bool> UpdateUserRoleAsync(int userId, string newRole);
    Task<bool> UpdateUserStatusAsync(int userId, bool isActive);
    Task<List<ShipTypeDto>> GetShipTypesAsync();
}

public class AdminService : IAdminService
{
    private readonly BattleshipDbContext _context;

    public AdminService(BattleshipDbContext context)
    {
        _context = context;
    }

    public async Task<(List<UserDto> Users, int TotalCount)> GetUsersAsync(int page, int size, string? keyword)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.ToLower();
            query = query.Where(u => u.Username.ToLower().Contains(keyword) || 
                                     (u.Email != null && u.Email.ToLower().Contains(keyword)));
        }

        var totalCount = await query.CountAsync();

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(u => new UserDto(
                u.UserId,
                u.Username,
                u.Email,
                u.Role,
                u.IsActive,
                u.CreatedAt
            ))
            .ToListAsync();

        return (users, totalCount);
    }

    public async Task<UserDetailDto?> GetUserDetailAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Players)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
        {
            return null;
        }

        var player = user.Players.FirstOrDefault();
        int wins = 0;
        int losses = 0;
        int totalGames = 0;
        double winRate = 0;

        if (player != null)
        {
            // Tính toán stats từ bảng Games
            // Wins: Game mà player này là Winner
            wins = await _context.Games.CountAsync(g => g.WinnerId == player.PlayerId);

            // Games: Game mà player này tham gia
            totalGames = await _context.Games.CountAsync(g => g.Player1Id == player.PlayerId || g.Player2Id == player.PlayerId);
            
            losses = totalGames - wins; // Đơn giản hóa, thực tế có thể có hòa hoặc chưa xong

            if (totalGames > 0)
            {
                winRate = (double)wins / totalGames * 100;
            }
        }

        return new UserDetailDto(
            user.UserId,
            user.Username,
            user.Email,
            user.Role,
            user.IsActive,
            user.CreatedAt,
            player?.PlayerId,
            player?.DisplayName,
            player?.CurrentElo ?? 0,
            player?.ExpPoints ?? 0,
            totalGames,
            wins,
            losses,
            Math.Round(winRate, 2)
        );
    }

    public async Task<GameLevel> CreateLevelAsync(CreateLevelRequest request)
    {
        var level = new GameLevel
        {
            LevelName = request.LevelName,
            BoardSize = request.BoardSize,
            TimeLimit = request.TimeLimit
        };

        _context.GameLevels.Add(level);
        await _context.SaveChangesAsync();
        return level;
    }

    public async Task<GameLevel?> UpdateLevelAsync(int levelId, UpdateLevelRequest request)
    {
        var level = await _context.GameLevels.FindAsync(levelId);
        if (level == null) return null;

        level.BoardSize = request.BoardSize;
        level.TimeLimit = request.TimeLimit;

        await _context.SaveChangesAsync();
        return level;
    }

    public async Task<bool> ConfigureLevelShipsAsync(int levelId, List<LevelShipConfigRequestItem> configs)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Kiểm tra Level tồn tại
            var levelExists = await _context.GameLevels.AnyAsync(l => l.LevelId == levelId);
            if (!levelExists) return false;

            // 2. Xóa config cũ
            var oldConfigs = await _context.LevelShipConfigs.Where(c => c.LevelId == levelId).ToListAsync();
            _context.LevelShipConfigs.RemoveRange(oldConfigs);
            await _context.SaveChangesAsync();

            // 3. Thêm config mới
            var newConfigs = configs.Select(c => new LevelShipConfig
            {
                LevelId = levelId,
                ShipTypeId = c.ShipTypeId,
                Quantity = c.Quantity
            }).ToList();

            _context.LevelShipConfigs.AddRange(newConfigs);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw; // Re-throw để Controller xử lý hoặc log
        }
    }

    public async Task<List<ShipTypeDto>> GetShipTypesAsync()
    {
        return await _context.ShipTypes
            .Select(s => new ShipTypeDto(
                s.ShipTypeId,
                s.ShipName,
                s.Size,
                s.ModelCode
            ))
            .ToListAsync();
    }
    public async Task<bool> UpdateUserRoleAsync(int userId, string newRole)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        user.Role = newRole;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateUserStatusAsync(int userId, bool isActive)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        user.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }
}
