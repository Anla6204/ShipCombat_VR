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
    /// Lấy danh sách quyền (Roles).
    /// </summary>
    /// <remarks>
    /// Danh sách các Role có sẵn trong hệ thống để dùng cho dropdown phân quyền.
    /// </remarks>
    [HttpGet("roles")]
    public IActionResult GetRoles()
    {
        var roles = _adminService.GetRoles();
        return Ok(roles);
    }
}
