using ShortUrl.Domain.Models;

namespace ShortUrl.Domain.Interfaces
{
    public interface IUserRepository
    {
        public Task<User?> GetOrCreateUserAsync(string deviceId, CancellationToken cancellationToken);
        public Task<User?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken);
        public Task<User?> GetByUserIdAsync(string userId, CancellationToken cancellationToken);
        public Task UpdateUserAsync(User user, CancellationToken cancellationToken);
        public Task CleanupAnonymousUsersAsync(CancellationToken cancellationToken);
    }
}
