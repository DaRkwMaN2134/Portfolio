using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.UseCases.Redirect;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;
using System;
using System.Collections.Generic;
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
            var user = await _userRepository.GetByDeviceIdAsync(request.deviceid);

            if (user == null)
            {
                _logger.LogWarning("[ShortenCommandHandler] ЮЗЕР ПО DeviceId: {DeviceId} НЕ БЫЛ НАЙДЕН", request.deviceid);
                return string.Empty;
            }

            var shortcode = await ShortenLinkAsync(request.longurl, user);

            if (string.IsNullOrEmpty(shortcode))
            {
                _logger.LogWarning("[ShortenCommandHandler] КОРОТКИЙ КОД НЕ БЫЛ НАЙДЕН ДЛЯ ССЫЛКИ {LongUrl}", request.longurl);
                return string.Empty;
            }
            _logger.LogInformation("[ShortenCommandHandler] КОРОТКИЙ КОД УСПЕШНО НАЙДЕН ДЛЯ ССЫЛКИ {LongUrl}", request.longurl);
            return shortcode;
        }

        private async Task<string> ShortenLinkAsync(string longurl, User creator)
        {
            string shortcode = string.Empty;
            var existlink = await _linkRepository.GetUserLinkAsync(longurl, creator.DeviceId);
            if (existlink != null)
            {
                shortcode = existlink.ShortCode;
            }
            else
            {
                _logger.LogInformation("[ShortenCommandHandler] НАЧАЛОСЬ СОЗДАНИЕ КОРОТКОГО КОДА ДЛЯ ПОЛЬЗОВАТЕЛЯ {DeviceId}", creator.DeviceId);
                var shortlink = CreateShortenLink(longurl, null);
                var link = await _linkRepository.CreateLinkAsync(longurl, shortlink, creator);

                if (link != null)
                {
                    shortcode = shortlink;
                    _logger.LogInformation("[ShortenCommandHandler] КОРОТКИЙ КОД {ShortCode} УСПЕШНО СОЗДАН", shortcode);
                }
                else
                {
                    for (int i = 0; i <= 5; i++)
                    {

                        if (i == 5)
                        {
                            _logger.LogError("[ShortenCommandHandler] НЕ УДАЛОСЬ СОЗДАТЬ КОРОТКИЙ КОД ДЛЯ ССЫЛКИ {LongUrl} ЗА 5 ПОПЫТОК", longurl);
                            throw new InvalidOperationException("Не удалось сгенерировать уникальный код за 5 попыток");
                        }
                        _logger.LogInformation("[ShortenCommandHandler] НАЧАЛОСЬ СОЗДАНИЕ С СОЛЬЮ. ПОПЫТКА {Attempt}", i + 1);
                        var salt = Guid.NewGuid().ToString();
                        var shortlinksalt = CreateShortenLink(longurl, salt);
                        var linksalt = await _linkRepository.CreateLinkAsync(longurl, shortlinksalt, creator);

                        if (linksalt == null)
                        {
                            continue;
                        }
                        else
                        {
                            _logger.LogInformation("[ShortenCommandHandler] КОРОТКИЙ КОД {ShortCode} С СОЛЬЮ УСПЕШНО СОЗДАН", shortcode);
                            shortcode = shortlinksalt;
                            break;
                        }
                    }
                }
            }
            return shortcode;
        }


        private string CreateShortenLink(string longurl, string? salt)
        {
            if (salt != null)
            {
                longurl = longurl + "|" + salt;
            }
            string base62 = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            byte[] utf8Url = Encoding.UTF8.GetBytes(longurl);
            utf8Url = SHA256.HashData(utf8Url);
            ReadOnlySpan<byte> bytes = utf8Url.AsSpan(0, 7);

            BigInteger number = new BigInteger(bytes, isUnsigned: true);
            BigInteger q = 0;
            BigInteger r = 0;

            string shorturl = string.Empty;
            while (number > 0)
            {
                r = number % 62;
                q = number / 62;
                shorturl += base62[(int)r];
                number = q;
            }
            string reversed = new string(shorturl.Reverse().ToArray());
            return reversed;
        }
    }
}
