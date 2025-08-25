using Dapper;
using ChatCalcMvc.Repositories;

namespace ChatCalcMvc.Data;

public class DbInitializer
{
    private readonly IConnectionFactory _factory;
    private readonly IPasswordHasher _hasher;
    public DbInitializer(IConnectionFactory factory, IPasswordHasher hasher)
    {
        _factory = factory;
        _hasher = hasher;
    }

    public async Task EnsureCreatedAsync()
    {
        using var conn = _factory.Create();
        conn.Open();

        var sqlUsers = @"CREATE TABLE IF NOT EXISTS users(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL UNIQUE,
            PasswordHash TEXT NOT NULL,
            CreatedUtc TEXT NOT NULL
        );";
        var sqlActivities = @"CREATE TABLE IF NOT EXISTS activities(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER NOT NULL,
            EventType TEXT NOT NULL,
            Expression TEXT,
            ResultNumeric REAL,
            ResultWords TEXT,
            MetaJson TEXT,
            CreatedUtc TEXT NOT NULL,
            FOREIGN KEY(UserId) REFERENCES users(Id)
        );";

        await conn.ExecuteAsync(sqlUsers);
        await conn.ExecuteAsync(sqlActivities);

        // Seed a demo user if none exists
        var exists = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM users WHERE Username = 'demo'");
        if (exists == 0)
        {
            var hash = _hasher.HashPassword("Pass@123");
            await conn.ExecuteAsync("INSERT INTO users(Username,PasswordHash,CreatedUtc) VALUES(@u,@p,@c)",
                new { u = "demo", p = hash, c = DateTime.UtcNow.ToString("o") });
        }
    }
}
