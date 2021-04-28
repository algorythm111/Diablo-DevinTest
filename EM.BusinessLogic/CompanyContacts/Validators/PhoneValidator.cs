using EM.Utilities;
using FluentValidation;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class PhoneValidator : AbstractValidator<string>
    {
        public PhoneValidator()
        {
            RuleFor(s => s).Must(s => new PhoneNumberUtilProxy().IsValidNumber(s));
        }
    }
}
