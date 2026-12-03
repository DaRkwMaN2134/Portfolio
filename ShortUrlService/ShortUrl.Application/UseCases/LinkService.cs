using DeviceDetectorNET.Parser.Device;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.UseCases.Shorten;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using System.Web;


namespace ShortUrl.Application.Services
{
    public class LinkService
    {
        private readonly ILinkRepository _linkRepository;
        private readonly ClickService _clickService;
        private readonly IUserRepository _userRepository;
        private readonly IClickRepository _clickRepository;
        private readonly IClientInfoParser _infoParser;
        private readonly ILogger<LinkService> _logger;
        private readonly IBackgroundChannelTask<RedirectDTO> _channelTask;
        public LinkService(ILinkRepository linkRepository, ClickService clickservice, IUserRepository userRepository,
            IClientInfoParser infoparser, ILogger<LinkService> logger, IBackgroundChannelTask<RedirectDTO> channelTask, IClickRepository clickRepository)
        {
            _linkRepository = linkRepository;
            _clickService = clickservice;
            _userRepository = userRepository;
            _infoParser = infoparser;
            _logger = logger;
            _channelTask = channelTask;
            _clickRepository = clickRepository;
        }

        public async Task<AnalyticsResponseDTO?> GetAnalyticsAsync(string shortcode)
        {
            if (string.IsNullOrEmpty(shortcode))
            {
                _logger.LogWarning("[МЕТОД GetAnalyticsAsync] КОРОТКИЙ КОД ПРИШЕЛ ПУСТЫМ {ShortCode}", shortcode);
                return null;
            }

            var linkid = await _linkRepository.GetLinkIdByShortCodeAsync(shortcode);
            if (linkid == null)
            {
                _logger.LogWarning("[МЕТОД GetAnalyticsAsync] ССЫЛКА ПО КОРОТКОМУ КОДУ {ShortCode} НЕ БЫЛА НАЙДЕНА", shortcode);
                return null;
            }
            var analytics = await _clickService.ClickAnalitycsAsync(linkid.Value);
            _logger.LogInformation("[МЕТОД GetAnalyticsAsync] АНАЛИТИКА УСПЕШНО БЫЛА НАЙДЕНА ДЛЯ ССЫЛКИ {LinkId}", linkid.Value);
            return analytics;
        }

        public async Task<List<BufferDTO>> GetBufferAsync(string deviceid)
        {
            var links = await _linkRepository.GetUserBufferAsync(deviceid); // вынести в BufferDTO/LinkDTO


            var buffer = links.Select(l => new BufferDTO
            {
                Id = l.Id,
                CreatedAt = l.CreatedAt,
                LongUrl = l.LongUrl,
                ShortCode = l.ShortCode,
                CreatorId = l.CreatorId
            }).ToList();

            _logger.LogInformation("[МЕТОД GetBufferAsync] БУФФЕР УСПЕШНО СОЗДАН ДЛЯ ПОЛЬЗОВАТЕЛЯ {DeviceId}", deviceid);
            return buffer;
        }
    }
}
