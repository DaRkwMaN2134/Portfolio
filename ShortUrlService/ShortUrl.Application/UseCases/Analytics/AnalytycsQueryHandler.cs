using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Domain.Interfaces;

namespace ShortUrl.Application.UseCases.Analitycs
{
    public class AnalytycsQueryHandler : IRequestHandler<AnalyticsQuery, AnalyticsResponseDTO?>
    {
        private readonly IClickRepository _clickRepository;
        private readonly ILinkRepository _linkRepository;
        private readonly ILogger<AnalytycsQueryHandler> _logger;
        public AnalytycsQueryHandler(IClickRepository clickRepository, ILinkRepository linkRepository, ILogger<AnalytycsQueryHandler> logger)
        {
            _clickRepository = clickRepository;
            _linkRepository = linkRepository;
            _logger = logger;
        }

        public async Task<AnalyticsResponseDTO?> Handle(AnalyticsQuery request, CancellationToken cancellationToken)
        {

            var linkId = await _linkRepository.GetLinkIdByShortCodeAsync(request.ShortCode);
            if (linkId == null)
            {
                _logger.LogWarning("[AnalitycsQueryHandler] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} НЕ БЫЛА НАЙДЕНА", request.ShortCode);
                return null;
            }
            var analytics = await ClickAnalitycsAsync(linkId.Value);
            _logger.LogInformation("[AnalitycsQueryHandler] АНАЛИТИКА УСПЕШНО БЫЛА НАЙДЕНА ДЛЯ ССЫЛКИ {LinkId}", linkId.Value);
            return analytics;
        }

        private async Task<AnalyticsResponseDTO> ClickAnalitycsAsync(long linkId)
        {
            var clicks = await _clickRepository.GetClickAsync(linkId);
            var analytics = new AnalyticsResponseDTO
            {
                TotalClicks = clicks.ClickCount,
                LastClicks = clicks.LastClick.Select(c => new ClickDTO
                {
                    Id = c.Id,
                    CreatedAt = c.CreatedAt,
                    IpAddress = c.IpAddress,
                    Device = c.Device,
                    OS = c.OS,
                    Resolution = c.Resolution,
                    Referer = c.Referer,
                    Language = c.Language,
                    Browser = c.Browser,
                    TimeZone = c.TimeZone,
                    DeviceLocalTime = c.DeviceLocalTime,
                }).ToList(),
                UniqueIps = clicks.UniqueIp
            };
            return analytics;
        }
    }
}
