using MediatR;
using ShortUrl.Application.DTO;

namespace ShortUrl.Application.UseCases.UserUpdate
{
    public record UserUpdateCommand(string DeviceId, HeadersDTO HeadersDTO, UserUpdateRequest Data, string IpAddress) : IRequest<bool>;
}
