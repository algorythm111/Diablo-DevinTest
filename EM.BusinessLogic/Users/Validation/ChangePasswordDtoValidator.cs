using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Users;
using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class ChangePasswordDtoValidator : ChangePasswordBaseDtoValidator<ChangePasswordDTO>
    {
        public ChangePasswordDtoValidator(IUserValidationRepository userRepository) : base(userRepository)
        {
            RuleFor(x => x.LoginId)
                .Must(userRepository.IsUserExist)
                .WithMessage(PasswordResetResult.NotFound);

            RuleFor(x => x.LoginId)
               .Must(x => !userRepository.TempPasswordExpired(x))
               .WithMessage(PasswordResetResult.TemporaryPasswordExpired);

            RuleFor(x => x)
              .Must(x => !userRepository.OldPasswordDoesNotMatch(x.LoginId, x.OldPassword))
              .WithMessage(PasswordResetResult.NotFound);
        }
    }
}
