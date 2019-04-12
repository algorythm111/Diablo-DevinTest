using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class AccountingSetupValidator : AbstractValidator<AccountingSetup>
    {
        public AccountingSetupValidator()
        {
            RuleFor(x => x.DefaultEffectiveTaxRate).GreaterThanOrEqualTo(0).When(x => x.DefaultEffectiveTaxRate != null);
            RuleFor(x => x.SFAS123REffectiveDate).NotEmpty();
        }
    }
}
