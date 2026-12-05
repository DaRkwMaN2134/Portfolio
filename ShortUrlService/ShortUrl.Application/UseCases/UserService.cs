using Microsoft.Extensions.Logging;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;

namespace ShortUrl.Application.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;
        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<User?> AnonymousUserLoginAsync(string deviceId)
        {
            if (string.IsNullOrEmpty(deviceId))
            {
                _logger.LogWarning("[МЕТОД AnonymousUserLoginAsync] DeviceId ПРИШЕЛ ПУСТЫМ");
                return null;
            }
            var user = await _userRepository.GetOrCreateUserAsync(deviceId);
            _logger.LogInformation("[МЕТОД AnonymousUserLoginAsync] ЮЗЕР {DeviceId} УСПЕШНО НАЙДЕН ИЛИ СОЗДАН", deviceId);
            return user;

        }
    }
}
