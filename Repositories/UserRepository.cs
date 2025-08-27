using ChatCalculator.Models;
using System.Text.Json;

namespace ChatCalculator.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _filePath = "users.json";
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        private async Task<List<User>> ReadUsersAsync()
        {
            if (!File.Exists(_filePath)) return new();
            using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<User>>(stream) ?? new();
        }

        private async Task WriteUsersAsync(List<User> users)
        {
            using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, users, new JsonSerializerOptions { WriteIndented = true });
        }

        public async Task<User?> GetUserAsync(string username)
        {
            var users = await ReadUsersAsync();
            return users.Find(u => u.UserName.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public async Task AddUserAsync(User user)
        {
            await _lock.WaitAsync();
            try
            {
                var users = await ReadUsersAsync();
                users.Add(user);
                await WriteUsersAsync(users);
            }
            finally { _lock.Release(); }
        }

        public async Task UpdateUserAsync(User user)
        {
            await _lock.WaitAsync();
            try
            {
                var users = await ReadUsersAsync();
                var existing = users.Find(u => u.UserName.Equals(user.UserName, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    existing.PasswordHash = user.PasswordHash;
                    existing.Salt = user.Salt;
                    await WriteUsersAsync(users);
                }
            }
            finally { _lock.Release(); }
        }
    }

}
