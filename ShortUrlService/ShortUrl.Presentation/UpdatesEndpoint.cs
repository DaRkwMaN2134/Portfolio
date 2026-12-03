using DeviceDetectorNET;
using MediatR;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Services;
using ShortUrl.Application.UseCases.ClickUpdate;
using ShortUrl.Application.UseCases.UserUpdate;
using ShortUrl.Domain.Interfaces;
using UAParser;

namespace ShortUrl.Presentation
{
    public static class UpdatesEndpoint
    {
        public static void MapUpdateEndpoints(this WebApplication app)
        {
            app.MapPost("/api/click/update", ClickUpdateEndpoint);
            app.MapPost("/api/user/update", UserUpdateEndpoint);
        }

        private static async Task<IResult> ClickUpdateEndpoint(ClickUpdateRequest data,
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
            var deviceid = context.Items["DeviceId"].ToString();
            
            var headers = context.Request.Headers.ToDictionary(
                a => a.Key,
                a => a.Value.ToArray().FirstOrDefault());
            
            var useragent = context.Request.Headers.UserAgent.ToString();
            var IpAddress = context.Connection.RemoteIpAddress?.ToString();
            var headersDTO = new HeadersDTO(useragent, headers, null);

            var request = new UserUpdateCommand(deviceid, headersDTO, data, IpAddress);

            var update = await sender.Send(request, cancellationToken);

            if(!update) return Results.NotFound();

            return Results.Ok();
        }
    }
}
