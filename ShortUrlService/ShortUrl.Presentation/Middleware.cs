using MediatR;
using ShortUrl.Application.UseCases.AnonymousUserLogin;

namespace ShortUrl.Presentation
{
    public class Middleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<Middleware> _logger;

        public Middleware(RequestDelegate next, ILogger<Middleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ISender sender)
        {
            context.Response.Headers["Accept-CH"] = "Sec-CH-UA-Model, Sec-CH-UA-Platform-Version, Sec-CH-UA-Full-Version-List";
            context.Response.Headers["Critical-CH"] = "Sec-CH-UA-Model, Sec-CH-UA-Platform-Version, Sec-CH-UA-Full-Version-List";

            string? deviceId = context.Request.Cookies["DeviceId"];
            if (deviceId != null)
            {
                if (Guid.TryParse(deviceId, out _) == true)
                {
                    var request = new AnonymousUserLoginCommand(deviceId);

                    var user = await sender.Send(request, context.RequestAborted);

                    if (user == null)
                    {
                        context.Response.StatusCode = 400; 
                        return;
                    }

                    context.Items["DeviceId"] = deviceId;
                    await _next(context);
                }
                else
                {
                    context.Response.StatusCode = 400;
                    _logger.LogWarning("[DEVICE ID: {DeviceId} БЫЛ ПОДМЕНЕН]", deviceId);
                }
            }
            else
            {
                context.Response.StatusCode = 400;
            }
        }
    }
}
