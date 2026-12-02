using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.Services;
using ShortUrl.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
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
            var link = await _linkRepository.GetLinkByShortCodeAsync(request.shortcode);
            if (link == null)
            {
                _logger.LogWarning("[МЕТОД MakeRedirectAsync] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} не найдена", request.shortcode);
                return string.Empty;
            }

            var click = await _clickRepository.CreateEmptyClickByLinkIdAsync(link.Id);

            var redirectDTO = new RedirectDTO(
                request.headersDTO,
                click
            );

            await _channelTask.ChannelWriteAsync(redirectDTO, cancellationToken);

            var uriBuilder = new UriBuilder(link.LongUrl);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            if (request.headersDTO.clientContext.UtmSource != null) query["utm_source"] = request.headersDTO.clientContext.UtmSource;

            if (request.headersDTO.clientContext.UtmMedium != null) query["utm_medium"] = request.headersDTO.clientContext.UtmMedium;

            if (request.headersDTO.clientContext.UtmCampaign != null) query["utm_campaign"] = request.headersDTO.clientContext.UtmCampaign;

            uriBuilder.Query = query.ToString();
            var longurl = uriBuilder.ToString();

            string encodedLongUrl = WebUtility.UrlEncode(longurl);
            string encodedShortcode = WebUtility.UrlEncode(request.shortcode);

            _logger.LogInformation("[МЕТОД MakeRedirectAsync] РЕДИРЕКТ УСПЕШНО ВЫПОЛНЕН");
            string redirectUrl = $"/redirect.html?longurl={encodedLongUrl}&shortcode={encodedShortcode}&clickid={click.Id}";
            return redirectUrl;
        }
    }
}
