using FluentValidation;

namespace ShortUrl.Application.UseCases.Redirect
{
    public class RedirectCommandValidator : AbstractValidator<RedirectCommand>
    {
        public RedirectCommandValidator()
        {
            RuleFor(x => x.ShortCode)
                .NotEmpty().WithMessage("Короткий код (shortcode) не может быть пустым");

            RuleFor(x => x.HeadersDTO)
                .NotNull().WithMessage("Объект headersDTO не может быть null");
        }
    }
}
