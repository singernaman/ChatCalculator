using ChatCalculator.Models;

namespace ChatCalculator.Services
{
    public interface IChatService
    {
        Task<(int result, string resultWords)> EvaluateAsync(string username, string expression);
        Task<List<ActivityEntry>> GetUserHistoryAsync(string username);
    }
}
