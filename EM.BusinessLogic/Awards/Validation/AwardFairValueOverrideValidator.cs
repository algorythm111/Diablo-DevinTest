using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class AwardFairValueOverrideValidator : AbstractValidator<AwardFairValueOverride>
    {
        public AwardFairValueOverrideValidator()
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

            RuleFor(x => x.AccountingStandard)
                .NotEmpty()
                .WithMessage("Accounting Standard cannot be empty.");

        }
    }
}
