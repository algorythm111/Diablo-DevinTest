using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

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
            RuleFor(x => x.DEVestingSegments).SetCollectionValidator(new DEVestingSegmentValidator());
            RuleFor(x => x.DivEquivId).NotNull();
            RuleFor(x => x.SelectedAsOfDate).NotNull();
            RuleFor(x => x).Must(x => HasTaxEventBeenProcessed(repo, x))
                .WithMessage("One or more of the deu vesting segments have been processed since opening. Please refresh grant details and try again.");
        }

        private bool HasTaxEventBeenProcessed(IDividendValidationRepository repo, DEUVestingScheduleDetails deuVestingScheduleDetails)
        {
            
            return repo.HasTaxEventBeenProcessed(deuVestingScheduleDetails);
            
        }
    }
}
