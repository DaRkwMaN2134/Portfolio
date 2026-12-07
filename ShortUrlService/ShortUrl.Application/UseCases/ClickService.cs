using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

namespace ShortUrl.Application.Services
{
    public class ClickService
    {
        private readonly IClickRepository _clickRepository;
        private readonly ILogger<ClickService> _logger;

        public ClickService(IClickRepository clickRepository, ILogger<ClickService> logger)
        {
            _clickRepository = clickRepository;
            _logger = logger;
        }
        public async Task CollectionInfoForClickAsync(long clickId, ParserDTO parserInfo)
        {
            if (parserInfo == null)
            {
                _logger.LogWarning("[МЕТОД CollectionInfoForClickAsync] ВХОДНЫЕ ДАННЫЕ ОКАЗАЛИСЬ ПУСТЫЕ {DtoInfo} : {ClickId}", parserInfo, clickId);
                return;
            }


            var clickUpdate = new BackendClickUpdateData(
                parserInfo.ClientContext.IpAddress,
                parserInfo.Device,
                parserInfo.OS,
                parserInfo.ClientContext.Referer,
                parserInfo.ClientContext.Language,
                parserInfo.Browser,
                parserInfo.ClientContext.UtmSource,
                parserInfo.ClientContext.UtmMedium,
                parserInfo.ClientContext.UtmCampaign
            );

            await _clickRepository.BackendUpdateClickAsync(clickId, clickUpdate);
            _logger.LogInformation("[МЕТОД CollectionInfoForClickAsync] ИНФОРМАЦИЯ О КЛИКЕ УСПЕШНО ОБНОВЛЕНА. Id КЛИКА: {ClickId}", clickId);
        }
    }
}
