using Battleship.API.DTOs;
using Battleship.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Battleship.API.Services;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}

public class AuthService : IAuthService
{
    private readonly BattleshipDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(BattleshipDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        // Kiểm tra username đã tồn tại
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return null; // Username đã tồn tại
        }

        // Hash password bằng BCrypt
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Username = request.Username,
            PasswordHash = passwordHash,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow,
            Role = "Player" // Mặc định role là Player
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Tạo JWT Token
        var token = GenerateJwtToken(user);

        return new AuthResponse(user.UserId, user.Username, user.Role, token);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        // Tìm user theo username
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            return null; // User không tồn tại
        }

        // Check if account is banned
        if (user.IsActive.HasValue && !user.IsActive.Value)
        {
             // Trả về Exception hoặc handle ở Controller. 
             // Best practice: return null here and handle specific error, or specific return type.
             // Given existing code returns null for both user not found and bad pass, I'll modify Controller to handle strict message.
             // However, Service returns AuthResponse?. I can't return string message easily.
             // I will throw an exception to distinguish.
             throw new Exception("ACCOUNT_LOCKED");
        }

        // Verify password
        // Nếu role null thì gán mặc định là Player để tránh lỗi null
        if (string.IsNullOrEmpty(user.Role)) 
        {
             user.Role = "Player";
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null; // Sai password
        }

        // Tạo JWT Token
        var token = GenerateJwtToken(user);

        return new AuthResponse(user.UserId, user.Username, user.Role, token);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var secretKey = jwtSettings["Key"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expiryInHours = int.Parse(jwtSettings["ExpiryInHours"]!);

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        
        // Add Role claim
        if (!string.IsNullOrEmpty(user.Role))
        {
            claims.Add(new Claim(ClaimTypes.Role, user.Role));
        }

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expiryInHours),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
