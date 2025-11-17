using AuthService.Models;

namespace AuthService.Services;

public class AuthService : IAuthService
{
    public Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        throw new NotImplementedException();
    }

    public bool ValidateToken(string token)
    {
        throw new NotImplementedException();
    }
}

