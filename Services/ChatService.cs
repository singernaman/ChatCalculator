using ChatCalculator.Models;
using ChatCalculator.Repositories;
using ChatCalculator.Utilities;

namespace ChatCalculator.Services
{
    public class ChatService : IChatService
    {
        private readonly IArithmeticEvaluator _evaluate;
        private readonly INumberToWordsConverter _converter;
        private readonly IActivityLogRepository _activityRepo;

        public ChatService(IArithmeticEvaluator evaluate, INumberToWordsConverter converter, IActivityLogRepository activityRepo)
        {
            _evaluate = evaluate;
            _converter = converter;
            _activityRepo = activityRepo;
        }

        public async Task<(int, string)> EvaluateAsync(string username, string expression)
        {
            var result = _evaluate.Evaluate(expression);
            var words = _converter.Convert(result);

            var entry = new ActivityEntry
            {
                UserName = username,
                Expression = expression,
                Result = result,
                ResultWords = words,
                Timestamp = DateTime.UtcNow
            };

            await _activityRepo.AddActivityAsync(entry);

            return (result, words);
        }

        public Task<List<ActivityEntry>> GetUserHistoryAsync(string username)
        {
            return _activityRepo.GetActivitiesAsync(username);
        }
    }

}
