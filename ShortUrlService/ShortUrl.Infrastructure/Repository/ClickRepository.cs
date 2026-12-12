using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

namespace ShortUrl.Infrastructure.Repository
{
    public class ClickRepository : IClickRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<ClickRepository> _logger;
        public ClickRepository(AppDbContext dbContext, ILogger<ClickRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        /*public async Task<long> CreateClickAsync(Click click)
        {
            _dbContext.clicks.Add(click);
            await _dbContext.SaveChangesAsync();
            return click.Id;
        }*/

        public async Task<Click?> GetByIdAsync(long clickId, CancellationToken cancellationToken)
        {
            var click = await _dbContext.clicks.FirstOrDefaultAsync(l => l.Id == clickId, cancellationToken); 

            if (click != null)
            {
                return click;
            }
            else
            {
                _logger.LogInformation("[МЕТОД GetByIdAsync] КЛИК ПО CLICK ID {ClickId} НЕ БЫЛ НАЙДЕН", clickId);
                return null;
            }
        }

        public async Task BackendUpdateClickAsync(long clickId, BackendClickUpdateData updateClick, CancellationToken cancellationToken)
        {
            await _dbContext.clicks
                .Where(c => c.Id == clickId)
                .ExecuteUpdateAsync(param => param
                .SetProperty(c => c.Device, c => updateClick.Device ?? c.Device)
                .SetProperty(c => c.OS, c => updateClick.OS ?? c.OS)
                .SetProperty(c => c.Referer, c => updateClick.Referer ?? c.Referer)
                .SetProperty(c => c.UtmSource, c => updateClick.UtmSource ?? c.UtmSource)
                .SetProperty(c => c.UtmMedium, c => updateClick.UtmMedium ?? c.UtmMedium)
                .SetProperty(c => c.UtmCampaign, c => updateClick.UtmCampaign ?? c.UtmCampaign)
                .SetProperty(c => c.Language, c => updateClick.Language ?? c.Language)
                .SetProperty(c => c.Browser, c => updateClick.Browser ?? c.Browser), cancellationToken);
        }

        public async Task FrontendUpdateClickAsync(long clickId, FrontendClickUpdateData updateClick, CancellationToken cancellationToken)
        {
            await _dbContext.clicks
                .Where(c => c.Id == clickId)
                .ExecuteUpdateAsync(param => param
                .SetProperty(c => c.Resolution, c => updateClick.Resolution ?? c.Resolution)
                .SetProperty(c => c.UtmSource, c => updateClick.UtmSource ?? c.UtmSource)
                .SetProperty(c => c.UtmMedium, c => updateClick.UtmMedium ?? c.UtmMedium)
                .SetProperty(c => c.UtmCampaign, c => updateClick.UtmCampaign ?? c.UtmCampaign)
                .SetProperty(c => c.TimeZone, c => updateClick.TimeZone ?? c.TimeZone)
                .SetProperty(c => c.DeviceLocalTime, c => updateClick.DeviceLocalTime ?? c.DeviceLocalTime), cancellationToken);
        }




        public async Task<(int ClickCount, List<Click> LastClick, int UniqueIp)> GetClickAsync(long linkId, CancellationToken cancellationToken)
        {
            var clickCount = await _dbContext.clicks.Where(l => l.LinkId == linkId).CountAsync(cancellationToken);
            var lastClicks = await _dbContext.clicks.Where(l => l.LinkId == linkId).OrderByDescending(l => l.CreatedAt).Take(5).ToListAsync(cancellationToken);
            var uniqueIpCount = await _dbContext.clicks.Where(l => l.LinkId == linkId).Select(i => i.IpAddress).Distinct().CountAsync(cancellationToken);

            return (clickCount, lastClicks, uniqueIpCount);

        }

        public async Task<Click> CreateBaseClickByLinkIdAsync(long linkId, string ipAddress, CancellationToken cancellationToken)
        {
            Click click = new Click
            {
                LinkId = linkId,
                CreatedAt = DateTime.UtcNow,
                IpAddress = ipAddress

            };

            _dbContext.clicks.Add(click);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return click;
        }
    }
}
