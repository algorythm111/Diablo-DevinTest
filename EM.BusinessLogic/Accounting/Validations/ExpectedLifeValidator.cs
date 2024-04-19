using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class ExpectedLifeValidator : AbstractValidator<PricingTermExpectedLife>
    {
        public ExpectedLifeValidator()
        {
            RuleFor(x => x.AsOfDate).NotEmpty();

            RuleFor(x => x.AccountingStandard)
                .NotEmpty()
                .WithMessage("Accounting Standard cannot be empty.");
        }
    }
}
