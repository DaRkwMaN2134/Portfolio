using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Domain.Interfaces;
using System.Net;
using System.Web;

namespace ShortUrl.Application.UseCases.Redirect
{
    public class RedirectCommandHandler : IRequestHandler<RedirectCommand, string>
    {
        private readonly ILinkRepository _linkRepository;
        private readonly IClickRepository _clickRepository;
        private readonly ILogger<RedirectCommandHandler> _logger;
        private readonly IBackgroundChannelTask<RedirectDTO> _channelTask;

        public RedirectCommandHandler(ILinkRepository linkRepository, IClickRepository clickRepository, ILogger<RedirectCommandHandler> logger, 
            IBackgroundChannelTask<RedirectDTO> channelTask)
        {
            _linkRepository = linkRepository;
            _clickRepository = clickRepository;
            _logger = logger;
            _channelTask = channelTask;
        }

        public async Task<string> Handle(RedirectCommand request, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return null;

            var link = await _linkRepository.GetLinkByShortCodeAsync(request.ShortCode, cancellationToken);
            if (link == null)
            {
                _logger.LogWarning("[RedirectCommandHandler] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} не найдена", request.ShortCode);
                return string.Empty;
            }

            var click = await _clickRepository.CreateBaseClickByLinkIdAsync(link.Id, request.HeadersDTO.ClientContext.IpAddress, cancellationToken);

            var redirectDTO = new RedirectDTO(request.HeadersDTO, click.Id);

            await _channelTask.ChannelWriteAsync(redirectDTO, cancellationToken);

            var uriBuilder = new UriBuilder(link.LongUrl);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            if (request.HeadersDTO.ClientContext.UtmSource != null) query["utm_source"] = request.HeadersDTO.ClientContext.UtmSource;

            if (request.HeadersDTO.ClientContext.UtmMedium != null) query["utm_medium"] = request.HeadersDTO.ClientContext.UtmMedium;

            if (request.HeadersDTO.ClientContext.UtmCampaign != null) query["utm_campaign"] = request.HeadersDTO.ClientContext.UtmCampaign;

            uriBuilder.Query = query.ToString();
            var longurl = uriBuilder.ToString();

            string encodedLongUrl = WebUtility.UrlEncode(longurl);
            string encodedShortcode = WebUtility.UrlEncode(request.ShortCode);

            _logger.LogInformation("[RedirectCommandHandler] РЕДИРЕКТ УСПЕШНО ВЫПОЛНЕН");
            string redirectUrl = $"/redirect.html?longurl={encodedLongUrl}&shortcode={encodedShortcode}&clickid={click.Id}";
            return redirectUrl;
        }
    }
}
