using Battleship.API.DTOs;
using Battleship.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Battleship.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Đăng ký tài khoản mới.
    /// </summary>
    /// <remarks>
    /// Tạo tài khoản User mới. Role mặc định là "Player" và trạng thái là Active.
    /// </remarks>
    /// <param name="request">Thông tin đăng ký (Username, Password, Email)</param>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username và Password là bắt buộc." });
        }

        var result = await _authService.RegisterAsync(request);

        if (result == null)
        {
            return Conflict(new { message = "Username đã tồn tại." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Đăng nhập.
    /// </summary>
    /// <remarks>
    /// Xác thực User và trả về JWT Token. Nếu tài khoản bị khóa sẽ trả về lỗi 403.
    /// </remarks>
    /// <param name="request">Thông tin đăng nhập (Username, Password)</param>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username và Password là bắt buộc." });
        }

        try 
        {
            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return Unauthorized(new { message = "Username hoặc Password không đúng." });
            }

            return Ok(result);
        }
        catch (Exception ex) when (ex.Message == "ACCOUNT_LOCKED")
        {
            return StatusCode(403, new { message = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Admin." });
        }
    }
}
