using FluentValidation;

namespace ShortUrl.Application.UseCases.ClickInfoCollection
{
    public class ClickInfoCollectionValidator : AbstractValidator<ClickInfoCollectionCommand>
    {
        public ClickInfoCollectionValidator()
        {
            RuleFor(x => x.ClickId)
                .NotEmpty().WithMessage("ClickId не может быть пустым");

            RuleFor(x => x.ParserDTO)
                .NotNull().WithMessage("Объект ParserDTO не может быть null");

            RuleFor(x => x.ParserDTO.ClientContext)
                .NotNull().WithMessage("Объект ClientContext не может быть null");
        }
    }
}
