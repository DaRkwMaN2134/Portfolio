using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.ClickUpdate
{
    public class ClickUpdateValidator : AbstractValidator<ClickUpdateCommand>
    {
        public ClickUpdateValidator()
        {
            RuleFor(x => x.data).NotNull();

            When(x => x.data != null, () =>
            {
                RuleFor(x => x.data.Shortcode).NotEmpty();
                RuleFor(x => x.data.clickid).NotEmpty();
            });
        }
    }
}
