using FluentValidation;

namespace EM.BusinessLogic.Common.Validation
{
    public class AddressValidator : AbstractValidator<Address>
    {
        public AddressValidator()
        {
            RuleFor(x => x.CellPhone)
                .SetValidator(new PhoneValidator())
                .Unless(x => string.IsNullOrEmpty(x.CellPhone));
        }
    }
}
