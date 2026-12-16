using ShortUrl.Presentation.Attributes;
using System.Net;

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

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.Headers["Accept-CH"] = "Sec-CH-UA-Model, Sec-CH-UA-Platform-Version, Sec-CH-UA-Full-Version-List";
            context.Response.Headers["Critical-CH"] = "Sec-CH-UA-Model, Sec-CH-UA-Platform-Version, Sec-CH-UA-Full-Version-List";

            var path = context.Request.Path.Value ?? string.Empty;
            var endpoint = context.GetEndpoint();

            if (path.StartsWith("/.well-known", StringComparison.OrdinalIgnoreCase) ||
                Path.HasExtension(path) ||
                endpoint == null ||
                endpoint.Metadata.GetMetadata<SkipDeviceCheckAttribute>() != null)
            {
                await _next(context);
                return;
            }

            string? deviceId = context.Request.Cookies["DeviceId"];

            if (!string.IsNullOrEmpty(deviceId) && Guid.TryParse(deviceId, out _))
            {
                context.Items["DeviceId"] = deviceId;
                await _next(context);
            }
            else
            {
                context.Response.StatusCode = 401;
            }
        }
    }
}
