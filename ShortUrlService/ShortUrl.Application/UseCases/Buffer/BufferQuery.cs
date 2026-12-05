using MediatR;
using ShortUrl.Application.DTO;

namespace ShortUrl.Application.UseCases.Buffer
{
    public record BufferQuery(string DeviceId) : IRequest<List<BufferDTO>>;
}
