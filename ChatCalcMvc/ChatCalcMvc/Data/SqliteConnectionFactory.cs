using System.Data;
using Microsoft.Data.Sqlite;

namespace ChatCalcMvc.Data;

public class SqliteConnectionFactory : IConnectionFactory
{
    private readonly string _connectionString;
    public SqliteConnectionFactory(string dbPath)
    {
        _connectionString = $"Data Source={dbPath};Cache=Shared";
    }
    public IDbConnection Create() => new SqliteConnection(_connectionString);
}
