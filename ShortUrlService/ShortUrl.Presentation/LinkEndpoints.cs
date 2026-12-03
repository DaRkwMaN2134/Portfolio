using DeviceDetectorNET;
using MediatR;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Services;
using ShortUrl.Application.UseCases.Redirect;
using ShortUrl.Application.UseCases.Shorten;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Domain.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Text;
using UAParser;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ShortUrl.Presentation
{
    public static class LinkEndpoints
    {
        public static void MapLinkEndpoints(this WebApplication app)
        {
            app.MapGet("/b/buffer", BufferEndpoint);
            app.MapPost("/shorten", ShortenEndpoint);
            app.MapGet("/s/{shortcode}", RedirectEndpoint);
        }


        private static async Task<IResult> BufferEndpoint(LinkService linkservice, HttpContext context)
        {
            if (context.Items["DeviceId"] == null) return Results.BadRequest();
            var deviceid = context.Items["DeviceId"].ToString();


            var buffer = await linkservice.GetBufferAsync(deviceid); // вынести в BufferDTO/LinkDTO

            return Results.Ok(buffer);
        }

        private static async Task<IResult> ShortenEndpoint(UrlRequest urlrequest, HttpContext context, 
            CancellationToken cancellationToken, ISender sender)
        {
            if (context.Items["DeviceId"] == null) return Results.BadRequest();
            var deviceid = context.Items["DeviceId"].ToString();

            var request = new ShortenCommand(
                deviceid,
                urlrequest.LongUrl
            );

            var shortcode = await sender.Send(request, cancellationToken);

            var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
            if (string.IsNullOrEmpty(shortcode)) return Results.Problem();

            return Results.Ok(new { ShortUrl = $"{baseUrl}/s/{shortcode}" });
        }

        private static async Task<IResult> RedirectEndpoint(string shortcode, HttpContext context, 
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

            var headersDTO = new HeadersDTO(
                userAgent,
                headers,
                clientContext
            );

            var request = new RedirectCommand(
                shortcode,
                headersDTO
            );

            var redirectUrl = await sender.Send(request, cancellationToken);

            if (string.IsNullOrEmpty(redirectUrl)) return Results.NotFound();
            return Results.Redirect(redirectUrl);
        }
    }
}
