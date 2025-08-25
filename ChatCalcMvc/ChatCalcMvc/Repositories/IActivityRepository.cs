using ChatCalcMvc.Models;

namespace ChatCalcMvc.Repositories;

public interface IActivityRepository
{
    Task<int> InsertAsync(Activity a);
    Task<IEnumerable<Activity>> GetRecentForUserAsync(int userId, int take = 50);
}
