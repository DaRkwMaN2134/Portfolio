using MediatR;
using ShortUrl.Application.DTO;

namespace ShortUrl.Application.UseCases.ClickUpdate
{
    public record ClickUpdateCommand(FrontendClickUpdateRequest Data) : IRequest<bool>;
}
