using FluentValidation;
using LiteDB;
using ShortUrl.Application.UseCases.Analitycs;

namespace ShortUrl.Application.UseCases.Analytics
{
    public class AnalyticsQueryValidator : AbstractValidator<AnalyticsQuery>
    {
        public AnalyticsQueryValidator()
        {
            RuleFor(x => x.ShortCode).NotEmpty();
        }
    }
}
