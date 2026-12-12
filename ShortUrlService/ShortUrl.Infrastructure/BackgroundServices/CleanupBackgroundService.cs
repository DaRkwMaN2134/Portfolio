using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.Interfaces;
using ShortUrl.Domain.Interfaces;

namespace ShortUrl.Infrastructure.BackgroundServices
{
    public class CleanupAnonymousUserService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<CleanupAnonymousUserService> _logger;
        public CleanupAnonymousUserService(IServiceScopeFactory scopeFactory, ILogger<CleanupAnonymousUserService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while(!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var userrep = scope.ServiceProvider.GetRequiredService<IUserRepository>();
                    await userrep.CleanupAnonymousUsersAsync(cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[СЕРВИС CleanupAnonymousUserService] ОШИБКА АВТООЧИСТКИ");
                }
                try
                {
                    await Task.Delay(TimeSpan.FromDays(1), cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }

    public class CleanupDetectorCacheService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<CleanupDetectorCacheService> _logger;
        public CleanupDetectorCacheService(IServiceScopeFactory scopeFactory, ILogger<CleanupDetectorCacheService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var clientInfoParser = scope.ServiceProvider.GetRequiredService<IClientInfoParser>();
                    clientInfoParser.CleanupDetectorCache();

                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                catch (Exception ex)
                {
                    _logger.LogError(ex, "[СЕРВИС CleanupDetectorCacheService] ОШИБКА АВТООЧИСТКИ");
                }

                try
                {
                    await Task.Delay(TimeSpan.FromDays(1), cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
