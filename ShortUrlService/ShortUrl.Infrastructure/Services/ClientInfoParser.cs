using DeviceDetectorNET;
using DeviceDetectorNET.Cache;
using DeviceDetectorNET.Class;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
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
        private readonly IMemoryCache _memoryCache;
        private static readonly MemoryCacheEntryOptions _memoryCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            SlidingExpiration = TimeSpan.FromMinutes(2),
            Priority = CacheItemPriority.High
        };

        private static readonly ICache _detectorCache = new DictionaryCache();
        private static readonly DistributedCacheEntryOptions _redisCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            SlidingExpiration = TimeSpan.FromMinutes(2)
        };
        private readonly ILogger<ClientInfoParser> _logger;
        private readonly ResiliencePipeline _pipeline;

        public ClientInfoParser(IDistributedCache redisCache, ILogger<ClientInfoParser> logger, ResiliencePipelineProvider<string> pipelineProvider,
            IMemoryCache memoryCache)
        {
            _distributedCache = redisCache;
            _logger = logger;
            _pipeline = pipelineProvider.GetPipeline("redis-fallback-pipeline");
            _memoryCache = memoryCache;
        }
        public async Task<ParserDTO?> GetInfoAsync(HeadersDTO headersDTO, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(headersDTO.UserAgent) || headersDTO.Headers == null) return null;

            var platform = headersDTO.Headers.FirstOrDefault(h => h.Key.Equals("sec-ch-ua-platform", StringComparison.OrdinalIgnoreCase)).Value ?? "unknown";

            var key = headersDTO.UserAgent + "|" + platform;

            var redisResult = await RedisReadAsync(key, headersDTO.ClientContext, cancellationToken);
            if(redisResult != null)
            {
                return redisResult;
            }

            if (_memoryCache.TryGetValue(key, out ParserDTO? readMemoryInfo) && readMemoryInfo != null)
            {
                var localResult = new ParserDTO(
                    readMemoryInfo.Device,
                    readMemoryInfo.OS,
                    readMemoryInfo.Browser,
                    headersDTO.ClientContext
                    );

                await RedisWriteAsync(key, readMemoryInfo, cancellationToken);

                return localResult;
            }


            var clientHints = ClientHints.Factory(headersDTO.Headers);
            var uaInfo = new DeviceDetector(headersDTO.UserAgent, clientHints);
            uaInfo.SetCache(_detectorCache);
            uaInfo.Parse();

            var writeInfo = new ParserDTO(
                uaInfo?.GetDeviceName(),
                uaInfo?.GetOs()?.Match != null ? uaInfo.GetOs().Match.Family.ToString() + " " + uaInfo.GetOs().Match.Version : "Unknown",
                uaInfo?.GetBrowserClient()?.Match != null ? uaInfo.GetBrowserClient().Match.Family.ToString() + " " + uaInfo.GetBrowserClient().Match.Version : "Unknown",
                null);

            _memoryCache.Set(key, writeInfo, _memoryCacheOptions);
            
            await RedisWriteAsync(key, writeInfo, cancellationToken);
          

            var writeResult = new ParserDTO(
                writeInfo.Device,
                writeInfo.OS,
                writeInfo.Browser,
                headersDTO.ClientContext);

            return writeResult;
        }

        private async Task RedisWriteAsync(string key, ParserDTO info, CancellationToken cancellationToken)
        {
            try
            {
                await _pipeline.ExecuteAsync(async ct =>
                await _distributedCache.SetStringAsync(key, JsonSerializer.Serialize(info), _redisCacheOptions, ct), cancellationToken);
            }

            catch (BrokenCircuitException) { }

            catch (Exception ex) when (ex is RedisConnectionException
                          or RedisTimeoutException
                          or TimeoutRejectedException)
            {
                _logger.LogWarning(ex, "Ошибка подключения к Redis. Переход в режим работы без кэша.");
            }
        }

        private async Task<ParserDTO?> RedisReadAsync(string key, ClientContext clientContext, CancellationToken cancellationToken)
        {
            try
            {
                string? cachedJson = await _pipeline.ExecuteAsync(async ct =>
                await _distributedCache.GetStringAsync(key, ct), cancellationToken);
                if (!string.IsNullOrEmpty(cachedJson))
                {
                    var readInfo = JsonSerializer.Deserialize<ParserDTO>(cachedJson);
                    var readResult = new ParserDTO(
                        readInfo.Device,
                        readInfo.OS,
                        readInfo.Browser,
                        clientContext
                        );
                    return readResult;
                }
            }
            catch (BrokenCircuitException) { }

            catch (Exception ex) when (ex is RedisConnectionException
                          or RedisTimeoutException
                          or TimeoutRejectedException)
            {
                _logger.LogWarning(ex, "Ошибка подключения к Redis. Переход в режим работы без кэша.");
            }
            return null;
        }



        
        public void CleanupDetectorCache()
        {
            _detectorCache.FlushAll();
        }
    }
}
