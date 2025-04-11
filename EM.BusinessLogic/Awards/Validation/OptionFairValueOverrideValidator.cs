using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.Awards.Validation
{
    public class OptionFairValueOverrideValidator : AbstractValidator<OptionFairValueOverride>
    {
        public OptionFairValueOverrideValidator(List<VestingScheduleSegment> vestingSegments, bool isPerformanceHybridEnabled = false)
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

            RuleFor(x => x.AccountingStandard)
                .NotEmpty()
                .WithMessage("Accounting Standard cannot be empty.");
        }
    }
}
