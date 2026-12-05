using MediatR;
using ShortUrl.Application.DTO;

namespace ShortUrl.Application.UseCases.Analitycs
{
    public record AnalyticsQuery(string ShortCode) : IRequest<AnalyticsResponseDTO?>;
}
