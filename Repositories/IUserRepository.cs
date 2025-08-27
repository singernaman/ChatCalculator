using ChatCalculator.Models;

namespace ChatCalculator.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserAsync(string username);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
    }
}
