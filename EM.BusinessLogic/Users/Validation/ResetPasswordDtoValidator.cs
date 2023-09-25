using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Users;
using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class ResetPasswordDtoValidator : ChangePasswordBaseDtoValidator<ResetPasswordDTO>
    {
        public ResetPasswordDtoValidator(IUserValidationRepository userRepository) : base(userRepository)
        {
            RuleFor(x => x)
                .Must(x => !userRepository.TokenTtlInvalid(x.LoginId))
                .WithMessage(PasswordResetResult.FailsTTL);
        }
    }
}
