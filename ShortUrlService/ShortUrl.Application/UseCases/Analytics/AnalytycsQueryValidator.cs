using FluentValidation;
using LiteDB;
using ShortUrl.Application.UseCases.Analitycs;

namespace ShortUrl.Application.UseCases.Analytics
{
    public class AnalytycsQueryValidator : AbstractValidator<AnalyticsQuery>
    {
        public AnalytycsQueryValidator()
        {
            RuleFor(x => x.ShortCode).NotEmpty();
        }
    }
}
