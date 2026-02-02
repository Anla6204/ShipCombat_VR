using Battleship.API.DTOs;
using Battleship.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Battleship.API.Services;

public interface IGameDataService
{
    Task<List<GameLevelResponse>> GetAllLevelsAsync();
    Task<LevelConfigResponse?> GetLevelConfigAsync(int levelId);
    Task<GameLevel> CreateLevelAsync(CreateLevelRequest request);
    Task<GameLevel?> UpdateLevelAsync(int levelId, UpdateLevelRequest request);
    Task<bool> ConfigureLevelShipsAsync(int levelId, List<LevelShipConfigRequestItem> configs);
    Task<List<ShipTypeDto>> GetShipTypesAsync();
    Task<ShipType> CreateShipTypeAsync(CreateShipTypeRequest request);
}

public class GameDataService : IGameDataService
{
    private readonly BattleshipDbContext _context;

    public GameDataService(BattleshipDbContext context)
    {
        _context = context;
    }

    public async Task<List<GameLevelResponse>> GetAllLevelsAsync()
    {
        var levels = await _context.GameLevels
            .Select(l => new GameLevelResponse(
                l.LevelId,
                l.LevelName,
                l.BoardSize ?? 10,
                l.TimeLimit ?? 30
            ))
            .ToListAsync();

        return levels;
    }

    public async Task<LevelConfigResponse?> GetLevelConfigAsync(int levelId)
    {
        var level = await _context.GameLevels
            .FirstOrDefaultAsync(l => l.LevelId == levelId);

        if (level == null)
        {
            return null;
        }

        // Join với Level_Ship_Configs và ShipTypes
        var shipConfigs = await _context.LevelShipConfigs
            .Where(c => c.LevelId == levelId)
            .Include(c => c.ShipType)
            .Select(c => new ShipConfigResponse(
                c.ShipType.ShipTypeId,
                c.ShipType.ShipName,
                c.ShipType.Size,
                c.ShipType.ModelCode,
                c.Quantity ?? 1
            ))
            .ToListAsync();

        return new LevelConfigResponse(
            level.LevelId,
            level.LevelName,
            level.BoardSize ?? 10,
            level.TimeLimit ?? 30,
            shipConfigs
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

    public async Task<ShipType> CreateShipTypeAsync(CreateShipTypeRequest request)
    {
        var shipType = new ShipType
        {
            ShipName = request.ShipName,
            Size = request.Size,
            ModelCode = request.ModelCode
        };

        _context.ShipTypes.Add(shipType);
        await _context.SaveChangesAsync();
        return shipType;
    }
}
