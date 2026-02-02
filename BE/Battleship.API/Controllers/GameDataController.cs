using Battleship.API.DTOs;
using Battleship.API.Services;
using Microsoft.AspNetCore.Authorization;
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

    /// <summary>
    /// Tạo Level mới (Admin only).
    /// </summary>
    [HttpPost("levels")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> CreateLevel([FromBody] CreateLevelRequest request)
    {
        var level = await _gameDataService.CreateLevelAsync(request);
        return CreatedAtAction(nameof(GetLevelConfig), new { levelId = level.LevelId }, level);
    }

    /// <summary>
    /// Sửa cấu hình cơ bản của Level (Admin only).
    /// </summary>
    [HttpPut("levels/{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> UpdateLevel(int id, [FromBody] UpdateLevelRequest request)
    {
        var level = await _gameDataService.UpdateLevelAsync(id, request);
        if (level == null)
        {
            return NotFound(new { message = "Level không tồn tại." });
        }
        return Ok(level);
    }

    /// <summary>
    /// Cấu hình Tàu cho từng Level (Admin only).
    /// </summary>
    [HttpPost("levels/{id}/ships")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> ConfigureLevelShips(int id, [FromBody] List<LevelShipConfigRequestItem> configs)
    {
        var result = await _gameDataService.ConfigureLevelShipsAsync(id, configs);
        if (!result)
        {
            return NotFound(new { message = "Level không tồn tại." });
        }
        return Ok(new { message = "Cập nhật cấu hình tàu thành công." });
    }

    /// <summary>
    /// Lấy danh sách Loại Tàu (Ship Types).
    /// </summary>
    /// <remarks>
    /// Công khai, dùng để hiển thị thông tin tàu hoặc giới thiệu game.
    /// </remarks>
    [HttpGet("shiptypes")]
    public async Task<IActionResult> GetShipTypes()
    {
        var types = await _gameDataService.GetShipTypesAsync();
        return Ok(types);
    }

    /// <summary>
    /// Tạo một loại tàu mới (Admin only).
    /// </summary>
    [HttpPost("shiptypes")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> CreateShipType([FromBody] CreateShipTypeRequest request)
    {
        var shipType = await _gameDataService.CreateShipTypeAsync(request);
        return Ok(shipType);
    }
}
