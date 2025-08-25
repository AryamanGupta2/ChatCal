using ChatCalcMvc.Data;
using ChatCalcMvc.Models;
using Dapper;

namespace ChatCalcMvc.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IConnectionFactory _factory;
    public UserRepository(IConnectionFactory factory) => _factory = factory;

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var conn = _factory.Create();
        var sql = "SELECT Id, Username, PasswordHash, datetime(CreatedUtc) as CreatedUtc FROM users WHERE Username=@u";
        return await conn.QueryFirstOrDefaultAsync<User>(sql, new { u = username });
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var conn = _factory.Create();
        var sql = "SELECT Id, Username, PasswordHash, datetime(CreatedUtc) as CreatedUtc FROM users WHERE Id=@id";
        return await conn.QueryFirstOrDefaultAsync<User>(sql, new { id });
    }

    public async Task<int> CreateAsync(string username, string passwordHash)
    {
        using var conn = _factory.Create();
        var sql = "INSERT INTO users(Username,PasswordHash,CreatedUtc) VALUES(@u,@p,@c); SELECT last_insert_rowid();";
        return await conn.ExecuteScalarAsync<int>(sql, new { u = username, p = passwordHash, c = DateTime.UtcNow.ToString("o") });
    }

    public async Task UpdatePasswordAsync(int userId, string newHash)
    {
        using var conn = _factory.Create();
        await conn.ExecuteAsync("UPDATE users SET PasswordHash=@p WHERE Id=@id", new { p = newHash, id = userId });
    }
}
