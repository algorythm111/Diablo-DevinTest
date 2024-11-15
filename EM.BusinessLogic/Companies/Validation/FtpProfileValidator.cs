using System.Linq;
using EM.BusinessLogic.Common;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Companies.Validation
{
    public class FtpProfileValidator : AbstractValidator<FtpProfile>
    {
        public FtpProfileValidator()
        {
            RuleFor(x => x)
                .Must(x => PasswordMeetsComplexityRequirements(x.Password))
                .WithMessage(
                    "Password must be between 7 and 20 characters long and contain at least one upper and lower case letter and one number. Special characters can be used to replace one category.");
        }

        [Trace]
        private bool PasswordMeetsComplexityRequirements(string password)
        {
            if (password.Length < 7 && password.Length <= 20) return false;
            var chars = password.ToCharArray();
            int successCounts = 0;
            if (chars.Any(char.IsNumber) || chars.Any(char.IsDigit)) successCounts++;
            if (chars.Any(char.IsUpper)) successCounts++;
            if (chars.Any(char.IsLower)) successCounts++;
            if (chars.Any(char.IsSymbol) || chars.Any(char.IsPunctuation)) successCounts++;
            if (successCounts >= 3) return true;

            return false;
        }
    }
}
