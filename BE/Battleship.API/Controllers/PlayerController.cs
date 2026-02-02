using Battleship.API.DTOs;
using Battleship.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Battleship.API.Controllers;

[ApiController]
[Route("api/player")]
[Authorize] // Yêu cầu JWT Token
public class PlayerController : ControllerBase
{
    private readonly IPlayerService _playerService;

    public PlayerController(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    /// <summary>
    /// Tạo Player mới trong một Group (Server).
    /// </summary>
    /// <remarks>
    /// Mỗi User cần tạo một Player (Nhân vật) riêng cho từng Group (Server) mà họ muốn chơi.
    /// </remarks>
    /// <param name="request">Thông tin tạo Player (GroupId, DisplayName)</param>
    [HttpPost("create")]
    public async Task<IActionResult> CreatePlayer([FromBody] CreatePlayerRequest request)
    {
        // Lấy UserId từ JWT Token
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized(new { message = "Token không hợp lệ." });
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return BadRequest(new { message = "DisplayName là bắt buộc." });
        }

        var result = await _playerService.CreatePlayerAsync(userId, request);

        if (result == null)
        {
            return BadRequest(new { message = "Không thể tạo Player. Có thể User hoặc Group không tồn tại, hoặc Player đã tồn tại trong Group này." });
        }

        return Ok(result);
    }
}
