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
    /// Lấy danh sách tất cả các Level.
    /// </summary>
    /// <remarks>
    /// Trả về danh sách các Game Level có sẵn (VD: Level 1, Level 2, Tutorial).
    /// </remarks>
    [HttpGet("levels")]
    public async Task<IActionResult> GetLevels()
    {
        var levels = await _gameDataService.GetAllLevelsAsync();
        return Ok(levels);
    }

    /// <summary>
    /// Lấy cấu hình chi tiết của một Level.
    /// </summary>
    /// <remarks>
    /// Trả về thông tin chi tiết bao gồm thời gian giới hạn, kích thước bàn cờ và danh sách các loại tàu cần xếp.
    /// </remarks>
    /// <param name="levelId">ID của level</param>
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
