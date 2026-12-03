using FluentValidation;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ShortUrl.Application.UseCases.UserUpdate
{
    public class UserUpdateValidator : AbstractValidator<UserUpdateCommand>
    {
        public UserUpdateValidator()
        {
            RuleFor(x => x.deviceid)
            .NotEmpty();

            RuleFor(x => x.headersDTO)
                .NotNull();
        }
    }
}
