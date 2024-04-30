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

            RuleFor(x => x.AccountingStandard)
                .NotEmpty()
                .WithMessage("Accounting Standard cannot be empty.");
        }
    }
}
