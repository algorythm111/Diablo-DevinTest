using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Dividends.Validations
{
    public class DEUVestingScheduleDetailsValidator : AbstractValidator<DEUVestingScheduleDetails>
    {
        public DEUVestingScheduleDetailsValidator(IDividendValidationRepository repo)
        {
            RuleFor(x => x.GrantNumber).NotNull();
            RuleFor(x => x.DivEquivType).NotNull();
            RuleFor(x => x.DeuPecision).NotNull();
            RuleFor(x => x.IsScheduleEditable).NotNull();
            RuleFor(x => x.DEVestMethod).NotNull();
            RuleFor(x => x.VestingScheduleAsOfDates).NotNull();
            RuleForEach(x => x.DEVestingSegments).SetValidator(new DEVestingSegmentValidator());
            RuleFor(x => x.DivEquivId).NotNull();
            RuleFor(x => x.SelectedAsOfDate).NotNull();
            RuleFor(x => x).Must(x => HasTaxEventBeenProcessed(repo, x))
                .WithMessage("One or more of the deu vesting segments have been processed since opening. Please refresh grant details and try again.");
        }

        [Trace]
        private bool HasTaxEventBeenProcessed(IDividendValidationRepository repo, DEUVestingScheduleDetails deuVestingScheduleDetails)
        {
            return repo.HasTaxEventBeenProcessed(deuVestingScheduleDetails);
        }
    }
}
