using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.Interfaces;
using ShortUrl.Domain.Interfaces;

namespace ShortUrl.Application.UseCases.UserUpdate
{
    public class UserUpdateHandler : IRequestHandler<UserUpdateCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IClientInfoParser _infoParser;
        private readonly ILogger<UserUpdateHandler> _logger;

        public UserUpdateHandler(IUserRepository userRepository, IClientInfoParser infoParser, ILogger<UserUpdateHandler> logger)
        {
            _userRepository = userRepository;
            _infoParser = infoParser;
            _logger = logger;

        }

        public async Task<bool> Handle(UserUpdateCommand request, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return false;

            var currentUser = await _userRepository.GetByDeviceIdAsync(request.DeviceId, cancellationToken);
            if (currentUser != null)
            {
                var info = await _infoParser.GetInfoAsync(request.HeadersDTO, cancellationToken);

                if (info == null) return false;

                currentUser.OS = info.OS;
                currentUser.Device = info.Device;
                currentUser.Resolution = request.Data.Resolution;
                currentUser.IpAddress = request.IpAddress;
                _logger.LogInformation("[UserUpdateHandler] ДАННЫЕ О ЮЗЕРЕ {DeviceId} УСПЕШНО ОБНОВЛЕНЫ", request.DeviceId);
                await _userRepository.UpdateUserAsync(currentUser, cancellationToken);
                return true;
            }
            else
            {
                _logger.LogWarning("[UserUpdateHandler] ДАННЫЕ О ЮЗЕРЕ {DeviceId} НЕ УДАЛОСЬ ОБНОВИТЬ", request.DeviceId);
                return false;
            }
        }
    }
}
