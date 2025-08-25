using ChatCalcMvc.Models;
using ChatCalcMvc.Repositories;

namespace ChatCalcMvc.Services;

public interface IAuthService
{
    Task<User?> ValidateUserAsync(string username, string password);
    Task ChangePasswordAsync(int userId, string currentPassword, string newPassword);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;

    public AuthService(IUserRepository users, IPasswordHasher hasher)
    {
        _users = users; _hasher = hasher;
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        var user = await _users.GetByUsernameAsync(username);
        if (user == null) return null;
        return _hasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _users.GetByIdAsync(userId) ?? throw new InvalidOperationException("User not found");
        if (!_hasher.Verify(currentPassword, user.PasswordHash))
            throw new UnauthorizedAccessException("Current password is incorrect.");
        var newHash = _hasher.HashPassword(newPassword);
        await _users.UpdatePasswordAsync(userId, newHash);
    }
}
