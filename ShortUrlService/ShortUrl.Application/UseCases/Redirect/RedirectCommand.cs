using MediatR;
using ShortUrl.Application.DTO;

namespace ShortUrl.Application.UseCases.Redirect
{
    public record RedirectCommand(string ShortCode, HeadersDTO HeadersDTO) : IRequest<string>;
}
