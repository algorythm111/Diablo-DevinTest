using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class AccountingSetupValidator : AbstractValidator<AccountingSetup>
    {
        public AccountingSetupValidator()
        {
            RuleFor(x => x.DefaultEffectiveTaxRate).GreaterThanOrEqualTo(0).When(x => x.DefaultEffectiveTaxRate != null);
            RuleFor(x => x.SFAS123REffectiveDate).NotEmpty();
            RuleFor(x => x.ForfeitureMethod).NotEqual(ForfeitureMethod.Blank).When(x => x.IsPerformanceHybridEnabled).WithMessage("Forfeiture Method Selection is Required."); ;
        }
    }
}
