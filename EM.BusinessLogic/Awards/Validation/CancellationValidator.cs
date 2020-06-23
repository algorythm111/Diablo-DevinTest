using System;
using System.Collections.Generic;
using System.Linq;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class CancellationValidator : AbstractValidator<Cancellation>
    {
        public CancellationValidator()
        {
            RuleFor(x => x).Must(CancellationDateAndVestingAsOfDateOk).WithMessage("Cancellation date should be greater than or equal to Vesting schedule as of date.");
            RuleFor(x => x).Must(EffectiveDateAndCancellationDateOk).WithMessage("Effective date should be greater than or equal to Cancellation date.");
            RuleFor(x => x.VestingSegments).NotEmpty().WithMessage("Cancellation Vesting segment cannot be empty.");
            RuleFor(x => x.VestingSegments).SetCollectionValidator(new CancellationSegmentValidator());
            RuleFor(x => x.DeuCancellations).SetCollectionValidator(new DeuCancellationValidator());
            RuleFor(x => x).Must(CancellationOk).WithMessage("Total shares cancelled cannot be greater than the total shares issued.");
            RuleFor(x => x).Must(CancellationNoSharesOk).WithMessage("There are no shares to cancel.");
            RuleFor(x => x).Must(DeuCancellationWithCorrespondingGrantCancellationOK).WithMessage(
                "DEU vesting segment cancellation is only possible if the related vesting segment for the grant has Cancel/Forfeit greater than 0.");
            RuleFor(x => x).Must(CancellationDateAndRepurchaseOk).WithMessage("Cancellation date should be greater than Repurchase date.");
        }

        private bool CancellationDateAndVestingAsOfDateOk(Cancellation cancellation)
        {
            return cancellation.CancellationDate >= cancellation.VestingAsOfdate;
        }

        private bool EffectiveDateAndCancellationDateOk(Cancellation cancellation)
        {
            return cancellation.EffectiveDate >= cancellation.CancellationDate;
        }

        private bool CancellationOk(Cancellation cancellation)
        {
            return cancellation.TotalSharesIssued >= cancellation.TotalUnitsAlreadyCancelled + cancellation.TotalUnitsCancelled;
        }

        private bool CancellationNoSharesOk(Cancellation cancellation)
        {
            return cancellation.TotalUnitsCancelled > 0;
        }

        private bool CancellationDateAndRepurchaseOk(Cancellation cancellation)
        {
            return cancellation.CancellationDate > cancellation.RepurchaseLatestDate;
        }

        private bool DeuCancellationWithCorrespondingGrantCancellationOK(Cancellation cancellation)
        {
            var cancellations = cancellation.VestingSegments.Where(a => a.CancelShares == 0 && !a.Disabled);
            var deuCancellations = cancellation.DeuCancellations
                .SelectMany(a => a.VestingSegments.Select(seg => new {seg.VestDate, seg.CancelShares, seg.Disabled})).Where(a=>!a.Disabled)
                .GroupBy(grp => grp.VestDate)
                .Select(grp => new {VestDate = grp.Key, Cancel = grp.Sum(deu => deu.CancelShares)});
            var count = deuCancellations.Join(cancellations, d => d.VestDate, c => c.VestDate, (d, c) => new {d}).Count(a => a.d.Cancel > 0);
            return count == 0;
        }
    }
}