using ChatCalculator.Models;
using System.Text.Json;

namespace ChatCalculator.Repositories
{
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        private string GetFilePath(string username) => $"activity_{username.ToLower()}.json";

        public async Task AddActivityAsync(ActivityEntry entry)
        {
            await _lock.WaitAsync();
            try
            {
                var activities = await GetActivitiesAsync(entry.UserName);
                activities.Add(entry);
                using var stream = File.Create(GetFilePath(entry.UserName));
                await JsonSerializer.SerializeAsync(stream, activities, new JsonSerializerOptions { WriteIndented = true });
            }
            finally { _lock.Release(); }
        }

        public async Task<List<ActivityEntry>> GetActivitiesAsync(string username)
        {
            var file = GetFilePath(username);
            if (!File.Exists(file))
                return new List<ActivityEntry>();

            using var stream = File.OpenRead(file);
            return await JsonSerializer.DeserializeAsync<List<ActivityEntry>>(stream) ?? new List<ActivityEntry>();
        }
    }

}
