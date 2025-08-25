using ChatCalcMvc.Models;

namespace ChatCalcMvc.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(int id);
    Task<int> CreateAsync(string username, string passwordHash);
    Task UpdatePasswordAsync(int userId, string newHash);
}
