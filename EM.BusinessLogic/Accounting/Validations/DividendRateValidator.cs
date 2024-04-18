using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class DividendRateValidator : AbstractValidator<DividendRate>
    {
        public DividendRateValidator()
        {
            RuleFor(x => x.SecurityId).NotEmpty();
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.Rate).GreaterThanOrEqualTo(0);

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
