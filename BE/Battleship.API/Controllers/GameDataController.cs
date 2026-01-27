using Battleship.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Battleship.API.Controllers;

[ApiController]
[Route("api/game")]
public class GameDataController : ControllerBase
{
    private readonly IGameDataService _gameDataService;

    public GameDataController(IGameDataService gameDataService)
    {
        _gameDataService = gameDataService;
    }

    /// <summary>
    /// Lấy danh sách tất cả các Level
    /// </summary>
    [HttpGet("levels")]
    public async Task<IActionResult> GetLevels()
    {
        var levels = await _gameDataService.GetAllLevelsAsync();
        return Ok(levels);
    }

    /// <summary>
    /// Lấy cấu hình chi tiết của một Level (bao gồm danh sách tàu)
    /// </summary>
    [HttpGet("config/{levelId}")]
    public async Task<IActionResult> GetLevelConfig(int levelId)
    {
        var config = await _gameDataService.GetLevelConfigAsync(levelId);

        if (config == null)
        {
            return NotFound(new { message = "Level không tồn tại." });
        }

        return Ok(config);
    }
}
