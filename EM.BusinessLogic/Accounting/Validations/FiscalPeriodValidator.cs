using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class FiscalPeriodValidator : AbstractValidator<FiscalPeriod>
    {
        public FiscalPeriodValidator()
        {
            RuleFor(x => x.FiscalPeriodCode).NotEmpty();
            RuleFor(x => x.FiscalPeriodCode.Length).InclusiveBetween(1, 8);
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).NotEmpty();
            RuleFor(x => x.StartDate.Date).LessThanOrEqualTo(x => x.EndDate.Date).WithMessage("Start Date must be less than or equal to End Date.");
        }
    }
}
