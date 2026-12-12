using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

namespace ShortUrl.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<UserRepository> _logger;
        public UserRepository(AppDbContext dbContext, ILogger<UserRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<User?> GetOrCreateUserAsync(string deviceId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(deviceId)) return null;

            var createUser = await _dbContext.users.FromSqlInterpolated($@"
                    INSERT INTO ""users"" (""DeviceId"", ""LastSeenAt"", ""UserId"", ""IpAddress"", ""Device"", ""OS"", ""Resolution"", ""CreatedAt"", ""IsRegistered"")
                    VALUES ({deviceId}, {DateTime.UtcNow}, {null}, {null}, {null}, {null}, {null}, {DateTime.UtcNow}, {false})
                    ON CONFLICT (""DeviceId"") DO UPDATE
                    SET ""LastSeenAt"" = EXCLUDED.""LastSeenAt""
                    RETURNING *").ToListAsync(cancellationToken);

            var user = createUser.First();
            return user;
        }

        /* public async Task CreateRegisteredUserAsync(string deviceid, string userid)  добавим реализацию когда нужно будет добавить JWT для юзера
        {
        } */




        public async Task<User?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken)
        {
            if(string.IsNullOrEmpty(deviceId)) return null;
            var user = await _dbContext.users.FirstOrDefaultAsync(d => d.DeviceId == deviceId, cancellationToken);
            if (user == null)
            {
                _logger.LogInformation("[Юзер по DEVICE ID {DeviceId} не найден]", deviceId);
                return null;
            }
            else
            {
                return user;
            }
        }

        public async Task<User?> GetByUserIdAsync(string userId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(userId)) return null;
            var user = await _dbContext.users.FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);
            if (user == null)
            {
                _logger.LogInformation("[Юзер по USER ID {UserId} не найден]", userId);
                return null;
            }
            else
            {
                return user;
            }
        }



        public async Task UpdateUserAsync(User currentUser, CancellationToken cancellationToken)
        {
            if (currentUser == null) return;

            _dbContext.users.Update(currentUser);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task CleanupAnonymousUsersAsync(CancellationToken cancellationToken)
        {
            await _dbContext.users.Where(r => r.IsRegistered == false && r.LastSeenAt < DateTime.UtcNow.AddDays(-30)).ExecuteDeleteAsync(cancellationToken);
        }
    }
}
