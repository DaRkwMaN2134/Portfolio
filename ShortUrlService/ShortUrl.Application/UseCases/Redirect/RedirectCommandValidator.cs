using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace ShortUrl.Application.UseCases.Redirect
{
    public class RedirectCommandValidator : AbstractValidator<RedirectCommand>
    {
        public RedirectCommandValidator()
        {
            RuleFor(x => x.shortcode)
                .NotEmpty().WithMessage("Короткий код (shortcode) не может быть пустым");

            RuleFor(x => x.headersDTO)
                .NotNull().WithMessage("Объект headersDTO не может быть null");
        }
    }
}
