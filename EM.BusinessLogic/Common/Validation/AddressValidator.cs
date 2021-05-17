using EM.Utilities;
using FluentValidation;

namespace EM.BusinessLogic.Common.Validation
{
    public class AddressValidator : AbstractValidator<Address>
    {
        public AddressValidator()
        {
            RuleFor(x => x.CellPhone)
                .Must(x => new PhoneNumberUtilProxy().IsValidNumber(x))
                .Unless(x => string.IsNullOrEmpty(x.CellPhone))
                .WithMessage("Please provide valid US or international phone number");
        }
    }
}
