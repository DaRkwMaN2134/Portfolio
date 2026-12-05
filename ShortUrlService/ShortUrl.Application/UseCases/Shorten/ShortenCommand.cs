using MediatR;

namespace ShortUrl.Application.UseCases.Shorten
{
    public record ShortenCommand(string DeviceId, string LongUrl) : IRequest<string>;
}
