using ShortUrl.Domain.Models;

namespace ShortUrl.Domain.Interfaces
{
    public interface IUserRepository
    {
        public Task<User?> GetOrCreateUserAsync(string deviceId);
        public Task<User?> GetByDeviceIdAsync(string deviceId);
        public Task<User?> GetByUserIdAsync(string userId);
        public Task UpdateUserAsync(User user);
        public Task CleanupAnonymousUsersAsync();
    }
}
