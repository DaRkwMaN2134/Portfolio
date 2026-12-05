using FluentValidation;

namespace ShortUrl.Application.UseCases.Shorten
{
    public class ShortenCommandValidator : AbstractValidator<ShortenCommand>
    {
        public ShortenCommandValidator()
        {
            RuleFor(x => x.DeviceId)
                .NotEmpty().WithMessage("DeviceId не может быть пустым");

            RuleFor(x => x.LongUrl)
                .NotEmpty().WithMessage("Ссылка не может быть пустой")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .WithMessage("Некорректный формат ссылки");
        }
    }
}
