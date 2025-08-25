using System.Security.Claims;
using ChatCalcMvc.Models;
using ChatCalcMvc.Repositories;

namespace ChatCalcMvc.Services;

public interface IActivityService
{
    Task LogCalcAsync(int userId, string expression, double result, string resultWords);
    Task<IEnumerable<Activity>> GetRecentAsync(int userId, int take = 50);
}

public class ActivityService : IActivityService
{
    private readonly IActivityRepository _repo;
    public ActivityService(IActivityRepository repo) => _repo = repo;

    public Task<IEnumerable<Activity>> GetRecentAsync(int userId, int take = 50)
        => _repo.GetRecentForUserAsync(userId, take);

    public Task LogCalcAsync(int userId, string expression, double result, string resultWords)
        => _repo.InsertAsync(new Activity
        {
            UserId = userId,
            EventType = "calc",
            Expression = expression,
            ResultNumeric = result,
            ResultWords = resultWords,
            CreatedUtc = DateTime.UtcNow
        });
}

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
        => int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
