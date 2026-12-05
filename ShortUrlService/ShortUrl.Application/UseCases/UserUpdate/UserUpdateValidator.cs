using FluentValidation;

namespace ShortUrl.Application.UseCases.UserUpdate
{
    public class UserUpdateValidator : AbstractValidator<UserUpdateCommand>
    {
        public UserUpdateValidator()
        {
            RuleFor(x => x.DeviceId)
            .NotEmpty();

            RuleFor(x => x.HeadersDTO)
                .NotNull();
        }
    }
}
