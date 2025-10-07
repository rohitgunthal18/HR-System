using HRSystemAPI.Models;

namespace HRSystemAPI.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> Login(LoginRequest request);
        Task<User?> Register(RegisterRequest request);
        string GenerateJwtToken(User user);
    }
}

