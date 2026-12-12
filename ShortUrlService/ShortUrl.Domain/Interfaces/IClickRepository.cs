using ShortUrl.Domain.Models;

namespace ShortUrl.Domain.Interfaces
{
    public interface IClickRepository
    {
        public Task<Click?> GetByIdAsync(long clickId, CancellationToken cancellationToken);
        public Task BackendUpdateClickAsync(long clickId, BackendClickUpdateData updateClick, CancellationToken cancellationToken);
        public Task FrontendUpdateClickAsync(long clickId, FrontendClickUpdateData updateClick, CancellationToken cancellationToken);
        public Task<(int ClickCount, List<Click> LastClick, int UniqueIp)> GetClickAsync(long linkId, CancellationToken cancellationToken);
        public Task<Click> CreateBaseClickByLinkIdAsync(long linkId, string ipAddress, CancellationToken cancellationToken);
    }
}
