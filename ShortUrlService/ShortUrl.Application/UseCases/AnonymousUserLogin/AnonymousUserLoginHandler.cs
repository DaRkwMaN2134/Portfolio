using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

namespace ShortUrl.Application.UseCases.AnonymousUserLogin
{
    public class AnonymousUserLoginHandler : IRequestHandler<AnonymousUserLoginCommand, User?>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<AnonymousUserLoginHandler> _logger;
        public AnonymousUserLoginHandler(IUserRepository userRepository, ILogger<AnonymousUserLoginHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<User?> Handle(AnonymousUserLoginCommand request, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return null;

            var user = await _userRepository.GetOrCreateUserAsync(request.DeviceId, cancellationToken);
            _logger.LogInformation("[МЕТОД AnonymousUserLoginAsync] ЮЗЕР {DeviceId} УСПЕШНО НАЙДЕН ИЛИ СОЗДАН", request.DeviceId);
            return user;
        }
    }
}
