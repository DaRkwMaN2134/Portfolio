using FluentValidation;
using ShortUrl.Application.UseCases.Redirect;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Buffer
{
    public class BufferQueryValidator : AbstractValidator<BufferQuery>
    {
        public BufferQueryValidator()
        {
            RuleFor(x => x.deviceid)
                .NotEmpty().WithMessage("DeviceId не может быть пустым");
        }
    }
}
