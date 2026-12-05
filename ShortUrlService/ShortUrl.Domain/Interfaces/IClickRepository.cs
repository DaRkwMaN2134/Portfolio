using ShortUrl.Domain.Models;

namespace ShortUrl.Domain.Interfaces
{
    public interface IClickRepository
    {
        public Task<Click?> GetByIdAsync(long clickId);
        public Task UpdateClickAsync(Click currentClick);
        public Task<(int ClickCount, List<Click> LastClick, int UniqueIp)> GetClickAsync(long linkId);
        public Task<Click> CreateEmptyClickByLinkIdAsync(long linkId);
    }
}
