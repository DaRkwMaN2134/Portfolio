using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.Services;
using System.Threading.Channels;

namespace ShortUrl.Infrastructure.BackgroundServices
{
    public class ChannelSenderWorker<T> : BackgroundService
    {
        private readonly IBackgroundChannelTask<T> _task;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ChannelSenderWorker<T>> _logger;

        public ChannelSenderWorker(IBackgroundChannelTask<T> task, IServiceScopeFactory scopeFactory, ILogger<ChannelSenderWorker<T>> logger)
        {
            _task = task;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            try
            {
                await foreach (var data in _task.ChannelReadAsync())
                {
                    try
                    {
                        await using var scope = _scopeFactory.CreateAsyncScope();
                        var handler = scope.ServiceProvider.GetRequiredService<IChannelHandler<T>>();
                        await handler.HandleAsync(data, cancellationToken);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при фоновой обработке сообщения типа {Type}", typeof(T).Name);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Игнорируем отмену при штатном завершении работы хоста
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _task.CloseChannel();

            await base.StopAsync(cancellationToken);
        }
    }






    public class ClickChannelHandler : IChannelHandler<RedirectDTO>
    {
        private readonly IClientInfoParser _infoParser;
        private readonly ClickService _clickService;
        private readonly ILogger<ClickChannelHandler> _logger;

        public ClickChannelHandler(IClientInfoParser infoParser, ClickService clickService, ILogger<ClickChannelHandler> logger)
        {
            _infoParser = infoParser;
            _clickService = clickService;
            _logger = logger;
        }

        public async Task HandleAsync(RedirectDTO redirectDTO, CancellationToken cancellationToken)
        {
            var info = await _infoParser.GetInfoAsync(redirectDTO.HeadersDTO, cancellationToken);

            await _clickService.CollectionInfoForClickAsync(redirectDTO.ClickId, info);
        }
    }
}
