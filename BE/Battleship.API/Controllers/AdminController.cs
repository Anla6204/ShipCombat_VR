using Battleship.API.DTOs;
using Battleship.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Battleship.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    /// <summary>
    /// Update User Role (Admin only)
    /// </summary>
    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleRequest request)
    {
        var result = await _adminService.UpdateUserRoleAsync(id, request.Role);
        if (!result)
        {
            return NotFound(new { message = "User không tồn tại." });
        }
        return Ok(new { message = $"Cập nhật role thành công. Role mới: {request.Role}" });
    }

    /// <summary>
    /// Lấy danh sách Users (có phân trang & tìm kiếm)
    /// </summary>
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int size = 20, [FromQuery] string? keyword = null)
    {
        var result = await _adminService.GetUsersAsync(page, size, keyword);
        return Ok(new
        {
            Data = result.Users,
            TotalCount = result.TotalCount,
            Page = page,
            Size = size,
            TotalPages = (int)Math.Ceiling((double)result.TotalCount / size)
        });
    }

    /// <summary>
    /// Xem chi tiết User
    /// </summary>
    [HttpGet("users/{id}")]
    public async Task<IActionResult> GetUserDetail(int id)
    {
        var user = await _adminService.GetUserDetailAsync(id);
        if (user == null)
        {
            return NotFound(new { message = "User không tồn tại." });
        }
        return Ok(user);
    }

    /// <summary>
    /// Tạo Level mới
    /// </summary>
    [HttpPost("levels")]
    public async Task<IActionResult> CreateLevel([FromBody] CreateLevelRequest request)
    {
        var level = await _adminService.CreateLevelAsync(request);
        return CreatedAtAction(nameof(GameDataController.GetLevelConfig), "GameData", new { levelId = level.LevelId }, level);
    }

    /// <summary>
    /// Sửa cấu hình cơ bản của Level
    /// </summary>
    [HttpPut("levels/{id}")]
    public async Task<IActionResult> UpdateLevel(int id, [FromBody] UpdateLevelRequest request)
    {
        var level = await _adminService.UpdateLevelAsync(id, request);
        if (level == null)
        {
            return NotFound(new { message = "Level không tồn tại." });
        }
        return Ok(level);
    }

    /// <summary>
    /// Cấu hình Tàu cho từng Level
    /// </summary>
    [HttpPost("levels/{id}/ships")]
    public async Task<IActionResult> ConfigureLevelShips(int id, [FromBody] List<LevelShipConfigRequestItem> configs)
    {
        var result = await _adminService.ConfigureLevelShipsAsync(id, configs);
        if (!result)
        {
            return NotFound(new { message = "Level không tồn tại." });
        }
        return Ok(new { message = "Cập nhật cấu hình tàu thành công." });
    }

    /// <summary>
    /// Quản lý Loại Tàu (Ship Types)
    /// </summary>
    [HttpGet("shiptypes")]
    public async Task<IActionResult> GetShipTypes()
    {
        var types = await _adminService.GetShipTypesAsync();
        return Ok(types);
    }
}
