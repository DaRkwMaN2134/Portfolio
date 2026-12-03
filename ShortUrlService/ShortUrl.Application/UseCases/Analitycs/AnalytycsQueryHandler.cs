using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Services;
using ShortUrl.Application.UseCases.ClickUpdate;
using ShortUrl.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Analitycs
{
    public class AnalytycsQueryHandler : IRequestHandler<AnalytycsQuery, AnalyticsResponseDTO>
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

        public async Task<AnalyticsResponseDTO?> Handle(AnalytycsQuery request, CancellationToken cancellationToken)
        {

            var linkid = await _linkRepository.GetLinkIdByShortCodeAsync(request.shortcode);
            if (linkid == null)
            {
                _logger.LogWarning("[AnalitycsQueryHandler] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} НЕ БЫЛА НАЙДЕНА", request.shortcode);
                return null;
            }
            var analytics = await ClickAnalitycsAsync(linkid.Value);
            _logger.LogInformation("[AnalitycsQueryHandler] АНАЛИТИКА УСПЕШНО БЫЛА НАЙДЕНА ДЛЯ ССЫЛКИ {LinkId}", linkid.Value);
            return analytics;
        }

        private async Task<AnalyticsResponseDTO> ClickAnalitycsAsync(long linkid)
        {
            var clicks = await _clickRepository.GetClickAsync(linkid);
            var analytics = new AnalyticsResponseDTO
            {
                TotalClicks = clicks.clickount,
                LastClicks = clicks.lastclick.Select(c => new ClickDTO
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
                UniqueIps = clicks.uniqueip
            };
            return analytics;
        }
    }
}
