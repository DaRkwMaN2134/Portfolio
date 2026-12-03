using FluentValidation;
using ShortUrl.Application.UseCases.Redirect;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Shorten
{
    public class ShortenCommandValidator : AbstractValidator<ShortenCommand>
    {
        public ShortenCommandValidator()
        {
            RuleFor(x => x.deviceid)
                .NotEmpty().WithMessage("Короткий код не может быть пустым");

            RuleFor(x => x.longurl)
                .NotEmpty().WithMessage("Ссылка не может быть пустой")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .WithMessage("Некорректный формат ссылки");
        }
    }
}
