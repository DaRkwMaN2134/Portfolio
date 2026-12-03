using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShortUrl.Application.UseCases.Analitycs
{
    public class AnalytycsQueryValidator : AbstractValidator<AnalytycsQuery>
    {
        public AnalytycsQueryValidator()
        {
            RuleFor(x => x.shortcode).NotEmpty();
        }
    }
}
