using ShortUrl.Application.DTO;

namespace ShortUrl.Application.Interfaces
{
    public interface IClientInfoParser
    {
        public Task<ParserDTO?> GetInfoAsync(HeadersDTO headersDTO, CancellationToken cancellationToken);
        public void CleanupDetectorCache();
    }
}
