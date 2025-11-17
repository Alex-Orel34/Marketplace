using AdminService.Models;

namespace AdminService.Services;

public class AdminService : IAdminService
{
    public Task<AdminStats> GetStatsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateUserRoleAsync(int userId, string role)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeactivateUserAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ActivateUserAsync(int userId)
    {
        throw new NotImplementedException();
    }
}

