using Battleship.API.DTOs;
using Battleship.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Battleship.API.Services;

public interface IAdminService
{
    Task<(List<UserDto> Users, int TotalCount)> GetUsersAsync(int page, int size, string? keyword);
    Task<UserDetailDto?> GetUserDetailAsync(int userId);
    Task<bool> UpdateUserRoleAsync(int userId, string newRole, int actorId, string actorRole);
    Task<bool> UpdateUserStatusAsync(int userId, bool isActive, int actorId, string actorRole);
    List<RoleResponse> GetRoles();
}

public class AdminService : IAdminService
{
    private readonly BattleshipDbContext _context;

    public AdminService(BattleshipDbContext context)
    {
        _context = context;
    }

    public async Task<(List<UserDto> Users, int TotalCount)> GetUsersAsync(int page, int size, string? keyword)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.ToLower();
            query = query.Where(u => u.Username.ToLower().Contains(keyword) || 
                                     (u.Email != null && u.Email.ToLower().Contains(keyword)));
        }

        var totalCount = await query.CountAsync();

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(u => new UserDto(
                u.UserId,
                u.Username,
                u.Email,
                u.Role,
                u.IsActive,
                u.CreatedAt
            ))
            .ToListAsync();

        return (users, totalCount);
    }

    public async Task<UserDetailDto?> GetUserDetailAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Players)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
        {
            return null;
        }

        var player = user.Players.FirstOrDefault();
        int wins = 0;
        int losses = 0;
        int totalGames = 0;
        double winRate = 0;

        if (player != null)
        {
            // Tính toán stats từ bảng Games
            // Wins: Game mà player này là Winner
            wins = await _context.Games.CountAsync(g => g.WinnerId == player.PlayerId);

            // Games: Game mà player này tham gia
            totalGames = await _context.Games.CountAsync(g => g.Player1Id == player.PlayerId || g.Player2Id == player.PlayerId);
            
            losses = totalGames - wins; // Đơn giản hóa, thực tế có thể có hòa hoặc chưa xong

            if (totalGames > 0)
            {
                winRate = (double)wins / totalGames * 100;
            }
        }

        return new UserDetailDto(
            user.UserId,
            user.Username,
            user.Email,
            user.Role,
            user.IsActive,
            user.CreatedAt,
            player?.PlayerId,
            player?.DisplayName,
            player?.CurrentElo ?? 0,
            player?.ExpPoints ?? 0,
            totalGames,
            wins,
            losses,
            Math.Round(winRate, 2)
        );
    }

    public List<RoleResponse> GetRoles()
    {
        return new List<RoleResponse>
        {
            new RoleResponse("Player", "Người chơi bình thường"),
            new RoleResponse("Admin", "Được phép quản lý game"),
            new RoleResponse("SuperAdmin", "Quyền lực tối thượng")
        };
    }

    public async Task<bool> UpdateUserRoleAsync(int userId, string newRole, int actorId, string actorRole)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        // 1. Không ai được phép chỉnh sửa SuperAdmin
        if (user.Role == "SuperAdmin")
        {
            if (userId == actorId)
            {
                throw new UnauthorizedAccessException("SuperAdmin không thể tự giáng cấp.");
            }
            throw new UnauthorizedAccessException("Không thể thay đổi quyền của SuperAdmin.");
        }

        // 2. Không ai được phép gán role SuperAdmin cho người khác
        if (newRole == "SuperAdmin")
        {
            throw new UnauthorizedAccessException("Không thể gán quyền SuperAdmin.");
        }

        // 3. Logic phân quyền
        if (actorRole == "Admin")
        {
            // Admin không thể chỉnh sửa Admin khác ("Nước sông không phạm nước giếng")
            if (user.Role == "Admin")
            {
                 throw new UnauthorizedAccessException("Admin không thể thay đổi quyền của Admin khác.");
            }
            // Admin chỉ được phép nâng Player lên Admin, không được hạ Admin xuống Player
            // (Tuy nhiên check trên đã chặn Admin đụng vào Admin rồi, nên việc hạ Admin là không thể)
        }
        
        // SuperAdmin quyền lực tối thượng -> Pass qua hết các check trên
        
        user.Role = newRole;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateUserStatusAsync(int userId, bool isActive, int actorId, string actorRole)
    {
        var targetUser = await _context.Users.FindAsync(userId);
        if (targetUser == null) return false;

        // 1. SuperAdmin không được tự sát
        if (actorRole == "SuperAdmin" && userId == actorId && !isActive)
        {
             throw new UnauthorizedAccessException("SuperAdmin không thể tự hủy (ban chính mình).");
        }

        // 2. Logic phân quyền
        if (actorRole == "Admin")
        {
            // Admin gặp SuperAdmin -> Chặn ("Phản thượng là chém đầu")
            if (targetUser.Role == "SuperAdmin")
            {
                 throw new UnauthorizedAccessException("Admin không thể cấm SuperAdmin.");
            }

            // Admin gặp Admin -> Chặn ("Nước sông không phạm nước giếng")
            if (targetUser.Role == "Admin")
            {
                 throw new UnauthorizedAccessException("Admin không thể cấm Admin khác.");
            }
            
            // Admin gặp Player -> OK ("Đúng nhiệm vụ")
        }

        targetUser.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }
}
