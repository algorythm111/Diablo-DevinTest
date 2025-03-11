using EM.BusinessLogic.Accounting.PeriodsEndClose;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class PeriodEndCloseValidator : AbstractValidator<PeriodEndClose>
    {
        public PeriodEndCloseValidator(IAccountingRepository accountingRepository)
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.FiscalPeriodId).GreaterThan(0).WithMessage("Fiscal Period must be selected");
            RuleFor(x => x.LockDownId).GreaterThan(0).WithMessage("Lockdown must be selected");

            RuleFor(x => x.AccountingStandard).NotEmpty()
                .Must((model, accountingStandard) => ValidatePredecessorAccountingStd(model, accountingStandard, accountingRepository))
                .WithMessage((model, accountingStandard) => "AccountingStandard does not match with AccountingStandard of the selected 'PRIOR PERIOD END CLOSE'");


            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).NotEmpty();
            RuleFor(x => x.StartDate.Date).LessThanOrEqualTo(x => x.EndDate.Date).WithMessage("Start Date must be less than or equal to End Date.");

            RuleFor(x => x.NumberofFutureProjections)
                .NotEmpty().When(x => x.FutureProjection == true) // Required when FutureProjection is true
                .WithMessage("Future Projection Value is required when 'YES' is selected for Future Projection.")
                .GreaterThan((short)0).When(x => x.FutureProjection == true && x.NumberofFutureProjections.HasValue) // Validate if not null
                .WithMessage("Future Projection Value must be greater than 0 when 'YES' is selected for Future Projection.")
                .LessThanOrEqualTo((short)60).When(x => x.FutureProjection == true && x.NumberofFutureProjections.HasValue) // Validate max limit
                .WithMessage("Future Projection Value must be less than or equal to 60.");
        }

        private static bool ValidatePredecessorAccountingStd(PeriodEndClose periodEndClose, string accountingStandard, IAccountingRepository accountingRepository)
        {
            if (periodEndClose.PredecessorId == null)
                return true;

            var prevPeriodEndClose = accountingRepository.GetPeriodEndCloseOrDefault(periodEndClose.PredecessorId.Value);
            return prevPeriodEndClose.AccountingStandard == accountingStandard;
        }
    }
}
