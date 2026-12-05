using FluentValidation;

namespace ShortUrl.Application.UseCases.ClickUpdate
{
    public class ClickUpdateValidator : AbstractValidator<ClickUpdateCommand>
    {
        public ClickUpdateValidator()
        {
            RuleFor(x => x.Data).NotNull();

            When(x => x.Data != null, () =>
            {
                RuleFor(x => x.Data.ShortCode).NotEmpty();
                RuleFor(x => x.Data.ClickId).NotEmpty();
            });
        }
    }
}
