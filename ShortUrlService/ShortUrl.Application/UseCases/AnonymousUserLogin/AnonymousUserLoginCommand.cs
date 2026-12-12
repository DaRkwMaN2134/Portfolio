using MediatR;
using ShortUrl.Domain.Models;

namespace ShortUrl.Application.UseCases.AnonymousUserLogin
{
    public record AnonymousUserLoginCommand(string DeviceId) : IRequest<User?>;
}
