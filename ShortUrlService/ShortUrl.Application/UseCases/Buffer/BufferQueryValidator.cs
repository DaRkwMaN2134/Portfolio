using FluentValidation;

namespace ShortUrl.Application.UseCases.Buffer
{
    public class BufferQueryValidator : AbstractValidator<BufferQuery>
    {
        public BufferQueryValidator()
        {
            RuleFor(x => x.DeviceId)
                .NotEmpty().WithMessage("DeviceId не может быть пустым");
        }
    }
}
