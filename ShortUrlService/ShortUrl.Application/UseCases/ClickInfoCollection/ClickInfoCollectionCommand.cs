using MediatR;
using ShortUrl.Application.DTO;

namespace ShortUrl.Application.UseCases.ClickInfoCollection
{
    public record ClickInfoCollectionCommand(long ClickId, ParserDTO ParserDTO) : IRequest;
}
