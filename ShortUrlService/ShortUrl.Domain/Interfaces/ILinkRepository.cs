using ShortUrl.Domain.Models;

namespace ShortUrl.Domain.Interfaces
{
    public interface ILinkRepository
    {
        public Task<Link?> CreateLinkAsync(string longUrl, string shortCode, User creator, CancellationToken cancellationToken);
        public Task<string> GetLongUrlAsync(string shortCode, CancellationToken cancellationToken);
        public Task<string> GetShortCodeAsync(string url, CancellationToken cancellationToken);
        public Task<Link?> GetUserLinkAsync(string url, string deviceId, CancellationToken cancellationToken);
        public Task<List<Link>> GetUserBufferAsync(string deviceId, CancellationToken cancellationToken);
        public Task<long?> GetLinkIdByShortCodeAsync(string shortCode, CancellationToken cancellationToken);
        public Task<Link?> GetLinkByShortCodeAsync(string shortCode, CancellationToken cancellationToken);
    }
}
