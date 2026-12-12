using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace ShortUrl.Application.UseCases.Shorten
{
    public class ShortenCommandHandler : IRequestHandler<ShortenCommand, string>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILinkRepository _linkRepository;
        private readonly ILogger<ShortenCommandHandler> _logger;

        public ShortenCommandHandler(IUserRepository userRepositor, ILinkRepository linkRepository, ILogger<ShortenCommandHandler> logger)
        {
            _userRepository = userRepositor;
            _linkRepository = linkRepository;
            _logger = logger;
        }
        public async Task<string> Handle(ShortenCommand request, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return null;

            var user = await _userRepository.GetByDeviceIdAsync(request.DeviceId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("[ShortenCommandHandler] ЮЗЕР ПО DeviceId: {DeviceId} НЕ БЫЛ НАЙДЕН", request.DeviceId);
                return string.Empty;
            }

            var shortСode = await ShortenLinkAsync(request.LongUrl, user, cancellationToken);

            if (string.IsNullOrEmpty(shortСode))
            {
                _logger.LogWarning("[ShortenCommandHandler] КОРОТКИЙ КОД НЕ БЫЛ НАЙДЕН ДЛЯ ССЫЛКИ {LongUrl}", request.LongUrl);
                return string.Empty;
            }
            _logger.LogInformation("[ShortenCommandHandler] КОРОТКИЙ КОД УСПЕШНО НАЙДЕН ДЛЯ ССЫЛКИ {LongUrl}", request.LongUrl);
            return shortСode;
        }

        private async Task<string> ShortenLinkAsync(string longUrl, User creator, CancellationToken cancellationToken)
        {
            string shortСode = string.Empty;
            var existLink = await _linkRepository.GetUserLinkAsync(longUrl, creator.DeviceId, cancellationToken);
            if (existLink != null)
            {
                shortСode = existLink.ShortCode;
            }
            else
            {
                _logger.LogInformation("[ShortenCommandHandler] НАЧАЛОСЬ СОЗДАНИЕ КОРОТКОГО КОДА ДЛЯ ПОЛЬЗОВАТЕЛЯ {DeviceId}", creator.DeviceId);
                var shortLink = CreateShortenLink(longUrl, null);
                var link = await _linkRepository.CreateLinkAsync(longUrl, shortLink, creator, cancellationToken);

                if (link != null)
                {
                    shortСode = shortLink;
                    _logger.LogInformation("[ShortenCommandHandler] КОРОТКИЙ КОД {ShortCode} УСПЕШНО СОЗДАН", shortСode);
                }
                else
                {
                    for (int i = 0; i <= 5; i++)
                    {

                        if (i == 5)
                        {
                            _logger.LogError("[ShortenCommandHandler] НЕ УДАЛОСЬ СОЗДАТЬ КОРОТКИЙ КОД ДЛЯ ССЫЛКИ {LongUrl} ЗА 5 ПОПЫТОК", longUrl);
                            throw new InvalidOperationException("Не удалось сгенерировать уникальный код за 5 попыток");
                        }
                        _logger.LogInformation("[ShortenCommandHandler] НАЧАЛОСЬ СОЗДАНИЕ С СОЛЬЮ. ПОПЫТКА {Attempt}", i + 1);
                        var salt = Guid.NewGuid().ToString();
                        var shortLinkSalt = CreateShortenLink(longUrl, salt);
                        var linkSalt = await _linkRepository.CreateLinkAsync(longUrl, shortLinkSalt, creator, cancellationToken);

                        if (linkSalt == null)
                        {
                            continue;
                        }
                        else
                        {
                            _logger.LogInformation("[ShortenCommandHandler] КОРОТКИЙ КОД {ShortCode} С СОЛЬЮ УСПЕШНО СОЗДАН", shortСode);
                            shortСode = shortLinkSalt;
                            break;
                        }
                    }
                }
            }
            return shortСode;
        }


        private string CreateShortenLink(string longUrl, string? salt)
        {
            if (salt != null)
            {
                longUrl = longUrl + "|" + salt;
            }
            string base62 = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            byte[] utf8Url = Encoding.UTF8.GetBytes(longUrl);
            utf8Url = SHA256.HashData(utf8Url);
            ReadOnlySpan<byte> bytes = utf8Url.AsSpan(0, 7);

            BigInteger number = new BigInteger(bytes, isUnsigned: true);
            BigInteger q = 0;
            BigInteger r = 0;

            string shortUrl = string.Empty;
            while (number > 0)
            {
                r = number % 62;
                q = number / 62;
                shortUrl += base62[(int)r];
                number = q;
            }
            string reversed = new string(shortUrl.Reverse().ToArray());
            return reversed;
        }
    }
}
