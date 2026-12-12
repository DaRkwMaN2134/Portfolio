using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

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
            if (cancellationToken.IsCancellationRequested)
                return false;

            var linkid = await _linkRepository.GetLinkIdByShortCodeAsync(request.Data.ShortCode, cancellationToken);

            if (linkid != null)
            {
                var result = await UpdateExternalInfoForClick(request.Data, cancellationToken);

                if (!result) return false;

                _logger.LogInformation("[ClickUpdateHandler] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} БЫЛА НАЙДЕНА", request.Data.ShortCode);
                return true;
            }
            else
            {
                _logger.LogInformation("[ClickUpdateHandler] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} НЕ БЫЛА НАЙДЕНА", request.Data.ShortCode);
                return false;
            }
        }

        private async Task<bool>UpdateExternalInfoForClick(FrontendClickUpdateRequest data, CancellationToken cancellationToken)
        {
            var click = await _clickRepository.GetByIdAsync(data.ClickId, cancellationToken);
            if (click != null)
            {
                var clickUpdate = new FrontendClickUpdateData(data.Resolution, data.TimeZone, data.DeviceLocalTime,
                    data.UtmSource, data.UtmMedium, data.UtmCampaign);

                await _clickRepository.FrontendUpdateClickAsync(data.ClickId, clickUpdate, cancellationToken);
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
