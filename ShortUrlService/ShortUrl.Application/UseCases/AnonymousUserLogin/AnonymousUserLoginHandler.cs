using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

namespace ShortUrl.Application.UseCases.AnonymousUserLogin
{
    public class AnonymousUserLoginHandler : IRequestHandler<AnonymousUserLoginCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<AnonymousUserLoginHandler> _logger;
        public AnonymousUserLoginHandler(IUserRepository userRepository, ILogger<AnonymousUserLoginHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task Handle(AnonymousUserLoginCommand request, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            await _userRepository.UpdateOrCreateUserAsync(request.DeviceId, cancellationToken);
            _logger.LogInformation("[МЕТОД AnonymousUserLoginAsync] ЮЗЕР {DeviceId} УСПЕШНО НАЙДЕН ИЛИ СОЗДАН", request.DeviceId);
        }
    }
}
