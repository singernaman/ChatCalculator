using ChatCalculator.Models;

namespace ChatCalculator.Repositories
{
    public interface IActivityLogRepository
    {
        Task AddActivityAsync(ActivityEntry entry);
        Task<List<ActivityEntry>> GetActivitiesAsync(string username);
    }
}
