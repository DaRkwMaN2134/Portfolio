using MediatR;
using ShortUrl.Application.DTO;

namespace ShortUrl.Application.UseCases.ClickUpdate
{
    public record class ClickUpdateCommand(ClickUpdateRequest Data) : IRequest<bool>;
}
