using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.UseCases.Shorten;
using ShortUrl.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.ClickUpdate
{
    public class ClickUpdateHandler : IRequestHandler<ClickUpdateCommand, bool>
    {
        private readonly IClickRepository _clickRepository;
        private readonly ILinkRepository _linkRepository;
        private readonly ILogger<ClickUpdateHandler> _logger;
        public ClickUpdateHandler(IClickRepository clickRepository, ILinkRepository linkRepository, ILogger<ClickUpdateHandler> logger)
        {
            _clickRepository = clickRepository;
            _linkRepository = linkRepository;
            _logger = logger;
        }

        public async Task<bool> Handle(ClickUpdateCommand request, CancellationToken cancellationToken)
        {
            var linkid = await _linkRepository.GetLinkIdByShortCodeAsync(request.data.Shortcode);

            if (linkid != null)
            {
                var result = await UpdateExternalInfoForClick(request.data);

                if (!result) return false;

                _logger.LogInformation("[ClickUpdateHandler] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} БЫЛА НАЙДЕНА", request.data.Shortcode);
                return true;
            }
            else
            {
                _logger.LogInformation("[ClickUpdateHandler] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} НЕ БЫЛА НАЙДЕНА", request.data.Shortcode);
                return false;
            }
        }

        private async Task<bool>UpdateExternalInfoForClick(ClickUpdateRequest data)
        {
            var click = await _clickRepository.GetByIdAsync(data.clickid);
            if (click != null)
            {
                click.Resolution = data.Resolution;
                click.TimeZone = data.TimeZone;
                click.DeviceLocalTime = data.DeviceLocalTime;
                click.UtmSource = data.UtmSource;
                click.UtmMedium = data.UtmMedium;
                click.UtmCampaign = data.UtmCampaign;
                await _clickRepository.UpdateClickAsync(click);
                _logger.LogInformation("[ClickUpdateHandler] ИНФОРМАЦИЯ О КЛИКЕ УСПЕШНО ОБНОВЛЕНА. Id КЛИКА: {ClickId}", click.Id);
                return true;
            }
            else
            {
                _logger.LogWarning("[ClickUpdateHandler] КЛИК НЕ БЫЛ НАЙДЕН");
                return false;
            }
        }
    }
}
