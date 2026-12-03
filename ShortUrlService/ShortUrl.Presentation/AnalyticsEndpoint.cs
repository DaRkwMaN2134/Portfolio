using MediatR;
using ShortUrl.Application.Services;
using ShortUrl.Application.UseCases.Analitycs;
using ShortUrl.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Presentation
{
    public static class AnalyticsEndpoint
    {
        public static void MapAnalyticsEndpoints(this WebApplication app)
        {
            app.MapGet("/shortcode/analytics", AnalitycsEndpoint);
        }

        private static async Task<IResult> AnalitycsEndpoint(string shortcode, CancellationToken cancellationToken, ISender sender)
        {
            var request = new AnalytycsQuery(shortcode);

            var analytics = await sender.Send(request, cancellationToken);

            if (analytics == null) return Results.NotFound();

            return Results.Ok(analytics);
        }
    }
}
