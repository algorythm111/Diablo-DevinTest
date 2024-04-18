using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class VolatilityRateValidator : AbstractValidator<VolatilityRate>
    {
        public VolatilityRateValidator()
        {
            RuleFor(x => x.EffectiveDate).NotEmpty();
            RuleFor(x => x.Rate).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SecurityId).GreaterThan(0).WithMessage("Security cannot be empty");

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
