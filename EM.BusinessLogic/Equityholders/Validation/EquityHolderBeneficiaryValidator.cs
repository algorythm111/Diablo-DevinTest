using EM.BusinessLogic.CompanyContacts.Validators;
using FluentValidation;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderBeneficiaryValidator : AbstractValidator<EquityHolderBeneficiary>
    {
        public EquityHolderBeneficiaryValidator()
        {
            RuleFor(x => x.Lookup).NotNull();
            RuleFor(x => x.Lookup.Id).NotEmpty().Unless(x => x.Lookup == null);

            RuleFor(x => x.Contact)
                .SetValidator(new CompanyContactValidator(null)) // TODO null!!!
                .When(x => x.Contact != null && (x.Contact.IsActive || x.Contact.Id != default));
        }
    }
}
