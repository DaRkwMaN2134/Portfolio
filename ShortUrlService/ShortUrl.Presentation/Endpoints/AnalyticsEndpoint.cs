using MediatR;
using ShortUrl.Application.UseCases.Analitycs;

namespace ShortUrl.Presentation.Endpoints
{
    public static class AnalyticsEndpoint
    {
        public static void MapAnalyticsEndpoints(this WebApplication app)
        {
            app.MapGet("/shortcode/analytics", ClickAnalyticsEndpoint);
        }

        private static async Task<IResult> ClickAnalyticsEndpoint(string shortCode, CancellationToken cancellationToken, ISender sender)
        {
            var request = new AnalyticsQuery(shortCode);

            var analytics = await sender.Send(request, cancellationToken);

            if (analytics == null) return Results.NotFound();

            return Results.Ok(analytics);
        }
    }
}
