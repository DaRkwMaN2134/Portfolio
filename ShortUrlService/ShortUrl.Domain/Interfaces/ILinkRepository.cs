using ShortUrl.Domain.Models;

namespace ShortUrl.Domain.Interfaces
{
    public interface ILinkRepository
    {
        public Task<Link?> CreateLinkAsync(string longUrl, string shortCode, User creator);
        public Task<string> GetLongUrlAsync(string shortCode);
        public Task<string> GetShortCodeAsync(string url);
        public Task<Link?> GetUserLinkAsync(string url, string deviceId);
        public Task<List<Link>> GetUserBufferAsync(string deviceId);
        public Task<long?> GetLinkIdByShortCodeAsync(string shortCode);
        public Task<Link?> GetLinkByShortCodeAsync(string shortCode);
    }
}
