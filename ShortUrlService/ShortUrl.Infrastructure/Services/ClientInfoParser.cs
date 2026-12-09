using DeviceDetectorNET;
using DeviceDetectorNET.Cache;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Registry;
using Polly.Timeout;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace ShortUrl.Infrastructure.Services
{
    public class ClientInfoParser : IClientInfoParser
    {
        private readonly IDistributedCache _distributedCache;
        private static readonly ICache _detectorCache = new DictionaryCache();
        private static readonly DistributedCacheEntryOptions _cacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            SlidingExpiration = TimeSpan.FromMinutes(2)
        };
        private readonly ILogger<ClientInfoParser> _logger;
        private readonly ResiliencePipeline _pipeline;

        public ClientInfoParser(IDistributedCache cache, ILogger<ClientInfoParser> logger, ResiliencePipelineProvider<string> pipelineProvider)
        {
            _distributedCache = cache;
            _logger = logger;
            _pipeline = pipelineProvider.GetPipeline("redis-fallback-pipeline");
        }
        public async Task<ParserDTO?> GetInfoAsync(HeadersDTO headersDTO, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(headersDTO.UserAgent) || headersDTO.Headers == null) return null;

            var platform = headersDTO.Headers.FirstOrDefault(h => h.Key.Equals("sec-ch-ua-platform", StringComparison.OrdinalIgnoreCase)).Value ?? "unknown";

            var key = headersDTO.UserAgent + "|" + platform;

            try
            {
                string? cachedJson = await _pipeline.ExecuteAsync(async ct =>
                await _distributedCache.GetStringAsync(key, ct), cancellationToken);
                if (!string.IsNullOrEmpty(cachedJson))
                {
                    return JsonSerializer.Deserialize<ParserDTO?>(cachedJson)!;
                }
            }
            catch (BrokenCircuitException)
            {
                _logger.LogWarning("Кэш временно отключен (Circuit Breaker Open). Пропуск операции с Redis.");
            }
            catch (Exception ex) when (ex is RedisConnectionException
                          or RedisTimeoutException
                          or TimeoutRejectedException)
            {
                _logger.LogWarning(ex, "Ошибка подключения к Redis. Переход в режим работы без кэша.");
            }

            var clientHints = ClientHints.Factory(headersDTO.Headers);
            var uaInfo = new DeviceDetector(headersDTO.UserAgent, clientHints);
            uaInfo.SetCache(_detectorCache);
            uaInfo.Parse();

            var info = new ParserDTO(
                uaInfo?.GetDeviceName(),
                uaInfo?.GetOs()?.Match != null ? uaInfo.GetOs().Match.Family.ToString() + " " + uaInfo.GetOs().Match.Version : "Unknown",
                uaInfo?.GetBrowserClient()?.Match != null ? uaInfo.GetBrowserClient().Match.Family.ToString() + " " + uaInfo.GetBrowserClient().Match.Version : "Unknown",
                headersDTO.ClientContext
                );

            try
            {
                await _pipeline.ExecuteAsync(async ct =>
                await _distributedCache.SetStringAsync(key, JsonSerializer.Serialize(info), _cacheOptions, ct), cancellationToken);
            }
            catch (BrokenCircuitException)
            {
                _logger.LogWarning("Кэш временно отключен (Circuit Breaker Open). Пропуск операции с Redis.");
            }
            catch (Exception ex) when (ex is RedisConnectionException
                          or RedisTimeoutException
                          or TimeoutRejectedException)
            {
                _logger.LogWarning(ex, "Ошибка подключения к Redis. Переход в режим работы без кэша.");
            }

            return info;
        }
        
        
        public void CleanupDetectorCache()
        {
            _detectorCache.FlushAll();
        }
    }
}
