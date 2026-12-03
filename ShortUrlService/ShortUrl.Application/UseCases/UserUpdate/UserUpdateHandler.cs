using MediatR;
using Microsoft.Extensions.Logging;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.UseCases.ClickUpdate;
using ShortUrl.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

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
            var currentUser = await _userRepository.GetByDeviceIdAsync(request.deviceid);
            if (currentUser != null)
            {
                var info = await _infoParser.GetInfoAsync(request.headersDTO);

                if (info == null) return false;

                currentUser.OS = info.OS;
                currentUser.Device = info.Device;
                currentUser.Resolution = request.data.Resolution;
                currentUser.IpAddress = request.IpAddress;
                _logger.LogInformation("[UserUpdateHandler] ДАННЫЕ О ЮЗЕРЕ {DeviceId} УСПЕШНО ОБНОВЛЕНЫ", request.deviceid);
                await _userRepository.UpdateUserAsync(currentUser);
                return true;
            }
            else
            {
                _logger.LogWarning("[UserUpdateHandler] ДАННЫЕ О ЮЗЕРЕ {DeviceId} НЕ УДАЛОСЬ ОБНОВИТЬ", request.deviceid);
                return false;
            }
        }
    }
}
