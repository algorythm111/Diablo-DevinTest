using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class AwardFairValueOverrideValidator : AbstractValidator<AwardFairValueOverride>
    {
        public AwardFairValueOverrideValidator(bool fasOrIrsfExpenseRewrite)
        {
            Include(new BaseOverrideValidator());

            RuleFor(x => x.FairValue)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Fair Value cannot be negative.");

            RuleFor(x => x.FairMarketValue)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Market Price cannot be negative.");

            RuleFor(x => x.PurchasePrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Purchase Price cannot be negative.");

            RuleFor(x => x.AccountingStandard).Must((obj, prop) =>
            {
                if (fasOrIrsfExpenseRewrite && string.IsNullOrEmpty(prop))// if flag FeatureCode.FAS_IFRS_EXPENSE_REWRITE is enable
                {
                    return false;
                }

                return true;
            }).WithMessage("Accounting Standard cannot be empty.");

        }
    }
}
