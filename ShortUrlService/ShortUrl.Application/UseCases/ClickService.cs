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
        public async Task CollectionInfoForClickAsync(Click click, ParserDTO dtoInfo, ClientContext clientContext)
        {
            if (dtoInfo == null || click == null)
            {
                _logger.LogWarning("[МЕТОД CollectionInfoForClickAsync] ВХОДНЫЕ ДАННЫЕ ОКАЗАЛИСЬ ПУСТЫЕ {DtoInfo} : {Click}", dtoInfo, click);
                return;
            }

            click.CreatedAt = DateTime.UtcNow;
            click.IpAddress = clientContext.IpAddress;
            click.Device = dtoInfo.Device;
            click.OS = dtoInfo.OS;
            click.Referer = clientContext.Referer;
            click.UtmSource = clientContext.UtmSource;
            click.UtmMedium = clientContext.UtmMedium;
            click.UtmCampaign = clientContext.UtmCampaign;
            click.Language = clientContext.Language;
            click.Browser = dtoInfo.Browser;

            await _clickRepository.UpdateClickAsync(click);
            _logger.LogInformation("[МЕТОД CollectionInfoForClickAsync] ИНФОРМАЦИЯ О КЛИКЕ УСПЕШНО ОБНОВЛЕНА. Id КЛИКА: {ClickId}", click.Id);
        }
    }
}
