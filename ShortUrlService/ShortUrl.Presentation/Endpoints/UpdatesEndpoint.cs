using MediatR;
using ShortUrl.Application.DTO;
using ShortUrl.Application.UseCases.ClickUpdate;
using ShortUrl.Application.UseCases.UserUpdate;
using ShortUrl.Presentation.Attributes;

namespace ShortUrl.Presentation.Endpoints
{
    public static class UpdatesEndpoint
    {
        public static void MapUpdateEndpoints(this WebApplication app)
        {
            app.MapPost("/api/click/update", ClickUpdateEndpoint).WithMetadata(new SkipDeviceCheckAttribute());
            app.MapPost("/api/user/update", UserUpdateEndpoint);
        }

        private static async Task<IResult> ClickUpdateEndpoint(FrontendClickUpdateRequest data,
            CancellationToken cancellationToken, ISender sender)
        {
            var request = new ClickUpdateCommand(data);

            var update = await sender.Send(request, cancellationToken);

            if (!update) return Results.NotFound();

            return Results.Ok();
        }

        private static async Task<IResult> UserUpdateEndpoint(UserUpdateRequest data,  HttpContext context,
            CancellationToken cancellationToken, ISender sender)
        {
            if (context.Items["DeviceId"] == null) return Results.BadRequest();
            var deviceId = context.Items["DeviceId"].ToString();
            
            var headers = context.Request.Headers.ToDictionary(
                a => a.Key,
                a => a.Value.ToArray().FirstOrDefault());
            
            var userAgent = context.Request.Headers.UserAgent.ToString();
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            var headersDTO = new HeadersDTO(userAgent, headers, null);

            var request = new UserUpdateCommand(deviceId, headersDTO, data, ipAddress);

            var update = await sender.Send(request, cancellationToken);

            if(!update) return Results.NotFound();

            return Results.Ok();
        }
    }
}
