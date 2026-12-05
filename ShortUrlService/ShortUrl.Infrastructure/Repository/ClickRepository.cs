using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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

        public async Task<Click?> GetByIdAsync(long clickId)
        {
            var click = await _dbContext.clicks.FirstOrDefaultAsync(l => l.Id == clickId); 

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

        public async Task UpdateClickAsync(Click currentClick)
        {
            if (currentClick == null) return;
            _dbContext.clicks.Update(currentClick);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<(int ClickCount, List<Click> LastClick, int UniqueIp)> GetClickAsync(long linkId)
        {
            var clickCount = await _dbContext.clicks.Where(l => l.LinkId == linkId).CountAsync();
            var lastClicks = await _dbContext.clicks.Where(l => l.LinkId == linkId).OrderByDescending(l => l.CreatedAt).Take(5).ToListAsync();
            var uniqueIpCount = await _dbContext.clicks.Where(l => l.LinkId == linkId).Select(i => i.IpAddress).Distinct().CountAsync();

            return (clickCount, lastClicks, uniqueIpCount);

        }

        public async Task<Click> CreateEmptyClickByLinkIdAsync(long linkId)
        {
            Click click = new Click
            {
                LinkId = linkId
            };

            _dbContext.clicks.Add(click);
            await _dbContext.SaveChangesAsync();
            return click;
        }
    }
}
