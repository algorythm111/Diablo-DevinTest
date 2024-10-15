using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Users;
using FluentValidation;
using Datadog.Trace.Annotations;
using System.Linq;

namespace EM.BusinessLogic.Users.Validation
{
    public class ChangePasswordBaseDtoValidator<T> : AbstractValidator<T> where T : ChangePasswordBaseDto
    {
        public ChangePasswordBaseDtoValidator(IUserValidationRepository userRepository)
        {
            RuleFor(x => x.NewPassword)
                .NotEmpty();

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty();

            RuleFor(x => x.NewPassword)
                .Equal(x => x.ConfirmPassword)
                .WithMessage(PasswordResetResult.PasswordNotMatch);

            RuleFor(x => x.NewPassword)
                .Must(MeetsComplexityRules)
                .WithMessage(PasswordResetResult.FailsComplexity);

            RuleFor(x => x)
                .Must(x => userRepository.MeetsHistoryRequirements(x.NewPassword, x.LoginId))
                .WithMessage(PasswordResetResult.FailsHistory);

            RuleFor(x => x.LoginId)
                .Must(userRepository.IsUserExist)
                .WithMessage(PasswordResetResult.NotFound);
        }

        [Trace]
        private bool MeetsComplexityRules(string newPassword)
        {
            if (newPassword.Length < 10) return false;
            var chars = newPassword.ToCharArray();
            int successCounts = 0;
            if (chars.Any(x => char.IsNumber(x)) || chars.Any(x => char.IsDigit(x))) successCounts++;
            if (chars.Any(x => char.IsUpper(x))) successCounts++;
            if (chars.Any(x => char.IsLower(x))) successCounts++;
            if (chars.Any(x => char.IsSymbol(x)) || chars.Any(x => char.IsPunctuation(x))) successCounts++;
            if (successCounts >= 3) return true;

            return false;
        }
    }
}
