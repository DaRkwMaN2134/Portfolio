using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.AnonymousUserLogin
{
    public class AnonymousUserLoginValidator : AbstractValidator<AnonymousUserLoginCommand>
    {
        public AnonymousUserLoginValidator()
        {
            RuleFor(x => x.DeviceId)
                .NotEmpty().WithMessage("Короткий код (DeviceId) не может быть пустым");
        }
    }
}
