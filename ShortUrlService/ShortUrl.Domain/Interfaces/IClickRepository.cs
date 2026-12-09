using ShortUrl.Domain.Models;

namespace ShortUrl.Domain.Interfaces
{
    public interface IClickRepository
    {
        public Task<Click?> GetByIdAsync(long clickId);
        public Task BackendUpdateClickAsync(long clickId, BackendClickUpdateData updateClick);
        public Task FrontendUpdateClickAsync(long clickId, FrontendClickUpdateData updateClick);
        public Task<(int ClickCount, List<Click> LastClick, int UniqueIp)> GetClickAsync(long linkId);
        public Task<Click> CreateBaseClickByLinkIdAsync(long linkId, string ipAddress);
    }
}
