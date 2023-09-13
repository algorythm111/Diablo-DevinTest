using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Users;
using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class ResetPasswordDtoValidator : ResetPasswordBaseDtoValidator<ResetPasswordDTO>
    {
        public ResetPasswordDtoValidator(IUserRepository userRepository) : base(userRepository)
        {
            RuleFor(x => x)
                .Must(x => userRepository.TokenTtlValid(x.LoginId))
                .WithMessage(PasswordResetResult.FailsTTL);
        }
    }
}
