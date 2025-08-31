using Agenda.Domain.Entities;

namespace Agenda.Domain.Interfaces;

public interface IAuthService
{
    Task<(User? user, string? token)> LoginAsync(string email, string password);
    Task<User> RegisterAsync(User user, string password);
    Task<string?> RefreshTokenAsync(string token);
    Task RevokeTokenAsync(string token);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}