using Castle.Core.Logging;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Moq;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.Services;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;
using ShortUrl.Application.UseCases.Shorten;
using Xunit.Abstractions;

namespace ShortUrl.Tests
{
    public class ShortenCase_Test
    {
        private readonly ITestOutputHelper _output;
        private readonly Mock<ILinkRepository> _linkRepoMock;
        private readonly Mock<IClickRepository> _clickRepoMock;
        private readonly Mock<ClickService> _clickServiceMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IClientInfoParser> _clientParserMock;
        private readonly Mock<ILogger<ClickService>> _loggerClickMock;
        private readonly Mock<IBackgroundChannelTask<RedirectDTO>> _channelTaskMock;
        private readonly ShortenCommandHandler _shortenCommandHandler;
        private readonly Mock<ILogger<ShortenCommandHandler>> _loggerShortenCommandHandlerMock;
        public ShortenCase_Test(ITestOutputHelper output)
        {
            _output = output;

            _linkRepoMock = new Mock<ILinkRepository>();
            _clickRepoMock = new Mock<IClickRepository>();
            _loggerClickMock = new Mock<ILogger<ClickService>>();
            _clickServiceMock = new Mock<ClickService>(_clickRepoMock.Object, _linkRepoMock.Object, _loggerClickMock.Object);
            _userRepoMock = new Mock<IUserRepository>();
            _clientParserMock = new Mock<IClientInfoParser>();
            _channelTaskMock = new Mock<IBackgroundChannelTask<RedirectDTO>>();
            _loggerShortenCommandHandlerMock = new Mock<ILogger<ShortenCommandHandler>>();
            _shortenCommandHandler = new ShortenCommandHandler(_userRepoMock.Object, _linkRepoMock.Object, _loggerShortenCommandHandlerMock.Object);
        }

        [Theory]
        [InlineData("https://example.com")]
        [InlineData("https://github.com")]
        [InlineData("https://google.com")]
        [InlineData("https://stackoverflow.com")]
        [InlineData("https://microsoft.com")]
        [InlineData("https://service.local")]
        [InlineData("http://test-domain.org")]
        [InlineData("https://domain.net")]
        [InlineData("https://localhost:5001/swagger/index.html")]
        [InlineData("https://ya.ru")]
        public async Task Create_Shorten_Without_Salt_Handler_Test(string longurl)
        {
            var request = new ShortenCommand("123", longurl);
            var user = new User { Id = 1, DeviceId = "123" };
            Link? savedLink = null;

            _userRepoMock
            .Setup(u => u.GetByDeviceIdAsync(request.deviceid))
            .ReturnsAsync(user);

            _linkRepoMock
                .Setup(l => l.GetUserLinkAsync(request.longurl, user.DeviceId))
                .ReturnsAsync(() => savedLink);

            _linkRepoMock
                .Setup(l => l.CreateLinkAsync(request.longurl, It.IsAny<string>(), user))
                .ReturnsAsync((string url, string code, User creator) =>
                {
                    savedLink = new Link { ShortCode = code };
                    return savedLink;
                });

            var cancellationToken = new CancellationToken();
            var result1 = await _shortenCommandHandler.Handle(request, cancellationToken);
            var result2 = await _shortenCommandHandler.Handle(request, cancellationToken);


            _output.WriteLine($"URL: {request.longurl}");
            _output.WriteLine($"Попытка_Соль1: {result1}");
            _output.WriteLine($"Попытка_Соль2: {result2}");
            _output.WriteLine("-----------------------------------");


            Assert.True(result1 == result2);
        }



        [Theory]
        [InlineData("https://example.com")]
        [InlineData("https://github.com")]
        [InlineData("https://google.com")]
        [InlineData("https://stackoverflow.com")]
        [InlineData("https://microsoft.com")]
        [InlineData("https://service.local")]
        [InlineData("http://test-domain.org")]
        [InlineData("https://domain.net")]
        [InlineData("https://localhost:5001/swagger/index.html")]
        [InlineData("https://ya.ru")]
        public async Task Create_Shorten_With_Salt_Handler_Test(string longurl)
        {
            var request = new ShortenCommand("123", longurl);
            var user = new User { Id = 1, DeviceId = "123" };
            var generatedCodes = new List<string>();

            _userRepoMock
                .Setup(u => u.GetByDeviceIdAsync(request.deviceid))
                .ReturnsAsync(user);

            _linkRepoMock
                .Setup(l => l.GetUserLinkAsync(request.longurl, user.DeviceId))
                .ReturnsAsync((Link?)null);


            _linkRepoMock
                .Setup(l => l.CreateLinkAsync(request.longurl, It.IsAny<string>(), user))
                .ReturnsAsync((string url, string code, User creator) =>
                {
                    generatedCodes.Add(code);


                    if (generatedCodes.Count == 1)
                    {
                        return null;
                    }

                    return new Link { ShortCode = code };
                });


            var result = await _shortenCommandHandler.Handle(request, CancellationToken.None);

            _output.WriteLine($"URL: {longurl}");
            _output.WriteLine($"С солью: {generatedCodes[0]}");
            _output.WriteLine($"С другой солью: {generatedCodes[1]}");

            _output.WriteLine("-----------------------------------");

            Assert.Equal(2, generatedCodes.Count);

            Assert.NotEqual(generatedCodes[0], generatedCodes[1]);

            Assert.Equal(generatedCodes[1], result);

        }
    }
}
