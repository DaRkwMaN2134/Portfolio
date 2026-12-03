using MediatR;
using ShortUrl.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Analitycs
{
    public record AnalytycsQuery(string shortcode) : IRequest<AnalyticsResponseDTO?>;
}
