using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class ExpectedLifeValidator : AbstractValidator<PricingTermExpectedLife>
    {
        public ExpectedLifeValidator()
        {
            RuleFor(x => x.AsOfDate).NotEmpty();

            RuleFor(x => x.AccountingStandard).Must((obj, prop) =>
            {
                if (string.IsNullOrEmpty(prop))// if flag FeatureCode.FAS_IFRS_EXPENSE_REWRITE is enable
                {
                    return false;
                }

                return true;
            }).WithMessage("Accounting Standard cannot be empty.");
        }
    }
}
