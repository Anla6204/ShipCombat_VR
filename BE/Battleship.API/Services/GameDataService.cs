using Battleship.API.DTOs;
using Battleship.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Battleship.API.Services;

public interface IGameDataService
{
    Task<List<GameLevelResponse>> GetAllLevelsAsync();
    Task<LevelConfigResponse?> GetLevelConfigAsync(int levelId);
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
}
