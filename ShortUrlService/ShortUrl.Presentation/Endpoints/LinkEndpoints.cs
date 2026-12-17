using MediatR;
using ShortUrl.Application.DTO;
using ShortUrl.Application.UseCases.Buffer;
using ShortUrl.Application.UseCases.Redirect;
using ShortUrl.Application.UseCases.Shorten;
using ShortUrl.Presentation.Attributes;

namespace ShortUrl.Presentation.Endpoints
{
    public static class LinkEndpoints
    {
        public static void MapLinkEndpoints(this WebApplication app)
        {
            app.MapGet("/b/buffer", BufferEndpoint);
            app.MapPost("/shorten", ShortenEndpoint);
            app.MapGet("/s/{shortcode}", RedirectEndpoint).WithMetadata(new SkipDeviceCheckAttribute());
        }


        private static async Task<IResult> BufferEndpoint(HttpContext context, 
            CancellationToken cancellationToken, ISender sender)
        {
            if (context.Items["DeviceId"] == null) return Results.BadRequest();
            var deviceId = context.Items["DeviceId"].ToString();


            var request = new BufferQuery(deviceId);


            var buffer = await sender.Send(request, cancellationToken);

            return Results.Ok(buffer);
        }

        private static async Task<IResult> ShortenEndpoint(UrlRequest urlRequest, HttpContext context, 
            CancellationToken cancellationToken, ISender sender)
        {
            if (context.Items["DeviceId"] == null) return Results.BadRequest();
            var deviceId = context.Items["DeviceId"].ToString();


            var request = new ShortenCommand(deviceId, urlRequest.LongUrl);


            var shortcode = await sender.Send(request, cancellationToken);

            var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
            if (string.IsNullOrEmpty(shortcode)) return Results.Problem();

            return Results.Ok(new { ShortUrl = $"{baseUrl}/s/{shortcode}" });
        }

        private static async Task<IResult> RedirectEndpoint(string shortCode, HttpContext context, 
            CancellationToken cancellationToken, ISender sender)
        {
            var userAgent = context.Request.Headers.UserAgent.ToString();
            var headers = context.Request.Headers.ToDictionary(
                a => a.Key,
                a => a.Value.ToArray().FirstOrDefault());

            var clientContext = new ClientContext(
                context.Connection?.RemoteIpAddress?.ToString(),
                context.Request.Headers.Referer.ToString(),
                context.Request.Headers.AcceptLanguage.ToString(),
                context.Request?.Query?["utm_source"].FirstOrDefault(),
                context.Request?.Query?["utm_medium"].FirstOrDefault(),
                context.Request?.Query?["utm_campaign"].FirstOrDefault()
            );


            var headersDTO = new HeadersDTO(userAgent, headers, clientContext);
            var request = new RedirectCommand(shortCode, headersDTO);


            var redirectUrl = await sender.Send(request, cancellationToken);

            if (string.IsNullOrEmpty(redirectUrl)) return Results.NotFound();
            return Results.Redirect(redirectUrl);
        }
    }
}
