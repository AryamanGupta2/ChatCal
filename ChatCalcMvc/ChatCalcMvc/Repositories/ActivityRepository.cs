using ChatCalcMvc.Data;
using ChatCalcMvc.Models;
using Dapper;

namespace ChatCalcMvc.Repositories;

public class ActivityRepository : IActivityRepository
{
    private readonly IConnectionFactory _factory;
    public ActivityRepository(IConnectionFactory factory) => _factory = factory;

    public async Task<int> InsertAsync(Activity a)
    {
        using var conn = _factory.Create();
        var sql = @"INSERT INTO activities(UserId,EventType,Expression,ResultNumeric,ResultWords,MetaJson,CreatedUtc)
                    VALUES(@UserId,@EventType,@Expression,@ResultNumeric,@ResultWords,@MetaJson,@CreatedUtc);
                    SELECT last_insert_rowid();";
        return await conn.ExecuteScalarAsync<int>(sql, new {
            a.UserId, a.EventType, a.Expression, a.ResultNumeric, a.ResultWords, a.MetaJson,
            CreatedUtc = a.CreatedUtc.ToString("o")
        });
    }

    public async Task<IEnumerable<Activity>> GetRecentForUserAsync(int userId, int take = 50)
    {
        using var conn = _factory.Create();
        var sql = @"SELECT Id, UserId, EventType, Expression, ResultNumeric, ResultWords, MetaJson, datetime(CreatedUtc) as CreatedUtc
                    FROM activities WHERE UserId=@uid ORDER BY Id DESC LIMIT @t";
        return await conn.QueryAsync<Activity>(sql, new { uid = userId, t = take });
    }
}
