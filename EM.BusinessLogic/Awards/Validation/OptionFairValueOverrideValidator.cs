using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class OptionFairValueOverrideValidator : AbstractValidator<OptionFairValueOverride>
    {
        public OptionFairValueOverrideValidator(bool fasOrIrsfExpenseRewrite)
        {
            Include(new BaseOverrideValidator());

            RuleFor(x => x.FairValue)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Fair Value cannot be negative.");

            RuleFor(x => x.VolatilityRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Volatility Rate cannot be negative.");

            RuleFor(x => x.PricingTerm)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Expected Term cannot be negative.");

            RuleFor(x => x.MarketPriceAtGrant)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Market Price At Grant cannot be negative.");

            RuleFor(x => x.RiskFreeInterestRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Risk Free Interest Rate cannot be negative.");

            RuleFor(x => x.DividendRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Dividend Yield cannot be negative.");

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
