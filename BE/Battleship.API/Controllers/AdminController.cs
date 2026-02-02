using Battleship.API.DTOs;
using Battleship.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Battleship.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin,SuperAdmin")] // Cho phép cả 2 role truy cập, logic chi tiết xử lý bên trong Service
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    /// <summary>
    /// Update User Role (Admin/SuperAdmin).
    /// </summary>
    /// <remarks>
    /// Thay đổi quyền hạn của user. SuperAdmin có toàn quyền (trừ tự sát/tạo SuperAdmin khác). Admin chỉ được thăng cấp Player.
    /// </remarks>
    /// <param name="id">ID của user cần sửa</param>
    /// <param name="request">Role mới</param>
    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleRequest request)
    {
        // Get Actor Info
        var actorId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var actorRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)!.Value;

        try 
        {
            var result = await _adminService.UpdateUserRoleAsync(id, request.Role, actorId, actorRole);
            if (!result)
            {
                return NotFound(new { message = "User không tồn tại." });
            }
            return Ok(new { message = $"Cập nhật role thành công. Role mới: {request.Role}" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Cập nhật trạng thái User (Khóa/Mở khóa).
    /// </summary>
    /// <remarks>
    /// Gửi true để mở khóa (Active), false để khóa (Ban).
    /// </remarks>
    /// <param name="id">ID của user cần sửa</param>
    /// <param name="request">Trạng thái mới</param>
    [HttpPut("users/{id}/status")]
    public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UpdateUserStatusRequest request)
    {
        // Get Actor Info
        var actorId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var actorRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)!.Value;

        try
        {
            var result = await _adminService.UpdateUserStatusAsync(id, request.IsActive, actorId, actorRole);
            if (!result)
            {
                return NotFound(new { message = "User không tồn tại." });
            }
            var status = request.IsActive ? "Active" : "Banned";
            return Ok(new { message = $"Cập nhật trạng thái thành công. Trạng thái mới: {status}" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy danh sách Users (có phân trang &amp; tìm kiếm).
    /// </summary>
    /// <remarks>
    /// Trả về danh sách user với thông tin cơ bản. Hỗ trợ tìm kiếm theo username hoặc email.
    /// </remarks>
    /// <param name="page">Trang hiện tại (Mặc định: 1)</param>
    /// <param name="size">Số lượng user mỗi trang (Mặc định: 20)</param>
    /// <param name="keyword">Từ khóa tìm kiếm (Username hoặc Email)</param>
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
    /// Xem chi tiết User.
    /// </summary>
    /// <remarks>
    /// Lấy thông tin chi tiết bao gồm stats game (Elo, thắng/thua).
    /// </remarks>
    /// <param name="id">ID của user</param>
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
    /// Tạo Level mới.
    /// </summary>
    /// <remarks>
    /// Tạo một Game Level mới với cấu hình cơ bản.
    /// </remarks>
    /// <param name="request">Thông tin level mới</param>
    [HttpPost("levels")]
    public async Task<IActionResult> CreateLevel([FromBody] CreateLevelRequest request)
    {
        var level = await _adminService.CreateLevelAsync(request);
        return CreatedAtAction(nameof(GameDataController.GetLevelConfig), "GameData", new { levelId = level.LevelId }, level);
    }

    /// <summary>
    /// Sửa cấu hình cơ bản của Level.
    /// </summary>
    /// <remarks>
    /// Cập nhật BoardSize hoặc TimeLimit cho một Level.
    /// </remarks>
    /// <param name="id">ID của level cần sửa</param>
    /// <param name="request">Thông tin cần cập nhật</param>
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
    /// Cấu hình Tàu cho từng Level.
    /// </summary>
    /// <remarks>
    /// Gán danh sách tàu cho phép sử dụng trong một Level. Xóa cấu hình cũ và thay thế bằng danh sách mới.
    /// </remarks>
    /// <param name="id">ID của level</param>
    /// <param name="configs">Danh sách tàu và số lượng</param>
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
    /// Quản lý Loại Tàu (Ship Types).
    /// </summary>
    /// <remarks>
    /// Lấy danh sách tất cả các loại tàu có trong hệ thống để tham khảo ID khi cấu hình level.
    /// </remarks>
    [HttpGet("shiptypes")]
    public async Task<IActionResult> GetShipTypes()
    {
        var types = await _adminService.GetShipTypesAsync();
        return Ok(types);
    }
}
