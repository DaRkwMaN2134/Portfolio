using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

namespace ShortUrl.Application.UseCases.ClickInfoCollection
{
    public class ClickInfoCollectionHandler : IRequestHandler<ClickInfoCollectionCommand>
    {
        private readonly IClickRepository _clickRepository;
        private readonly ILogger<ClickInfoCollectionHandler> _logger;

        public ClickInfoCollectionHandler(IClickRepository clickRepository, ILogger<ClickInfoCollectionHandler> logger)
        {
            _clickRepository = clickRepository;
            _logger = logger;
        }

        public async Task Handle(ClickInfoCollectionCommand request, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            var clickUpdate = new BackendClickUpdateData(
                request.ParserDTO.Device,
                request.ParserDTO.OS,
                request.ParserDTO.ClientContext.Referer,
                request.ParserDTO.ClientContext.Language,
                request.ParserDTO.Browser,
                request.ParserDTO.ClientContext.UtmSource,
                request.ParserDTO.ClientContext.UtmMedium,
                request.ParserDTO.ClientContext.UtmCampaign
                );

            await _clickRepository.BackendUpdateClickAsync(request.ClickId, clickUpdate, cancellationToken);
            _logger.LogInformation("[CollectionInfoForClickAsync] ИНФОРМАЦИЯ О КЛИКЕ УСПЕШНО ОБНОВЛЕНА. Id КЛИКА: {ClickId}", request.ClickId);
        }
    }
}
