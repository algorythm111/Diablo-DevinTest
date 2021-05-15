using EM.Utilities;
using FluentValidation;

namespace EM.BusinessLogic.Common.Validation
{
    public class PhoneValidator : AbstractValidator<string>
    {
        public PhoneValidator()
        {
            RuleFor(s => s).Must(s => new PhoneNumberUtilProxy().IsValidNumber(s));
        }
    }
}
