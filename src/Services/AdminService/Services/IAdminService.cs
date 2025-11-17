using AdminService.Models;

namespace AdminService.Services;

public interface IAdminService
{
    Task<AdminStats> GetStatsAsync();
    Task<bool> UpdateUserRoleAsync(int userId, string role);
    Task<bool> DeactivateUserAsync(int userId);
    Task<bool> ActivateUserAsync(int userId);
}

