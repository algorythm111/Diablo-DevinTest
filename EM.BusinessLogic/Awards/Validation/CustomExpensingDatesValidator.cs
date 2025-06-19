using Datadog.Trace.Annotations;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class CustomExpensingDatesValidator : AbstractValidator<CustomExpensingDates>
    {
        private const string InvalidAmortizationStartDate = "Amortization Start Date needs to be before the Amortization End Date.";
        private const string InvalidAmortizationEndDate = "Amortization End Date cannot be before the Amortization Start Date.";
        private const string InvalidAmortizationEndDateLastVestingdate = "Amortization End Date cannot be past the original last vesting date.";
        private const string InvalidEstForfeitureRate = "Estimated Forfeiture Rate must be between 0 and 100.";

        public CustomExpensingDatesValidator(List<VestingScheduleSegment> vestingSegments, decimal? sharesVested, bool useCustomSharesExpenseEnabled)
        {
            if (useCustomSharesExpenseEnabled)
            {
                RuleFor(x => x.AmortizationStartDate)
                    .NotEmpty()
                    .WithMessage("Amortization Start Date cannot be empty.")
                    .LessThanOrEqualTo(x => x.AmortizationEndDate)
                    .WithMessage(InvalidAmortizationStartDate);

                RuleFor(x => x.AmortizationEndDate)
                    .NotEmpty()
                    .WithMessage("Amortization End Date cannot be empty.")
                    .GreaterThanOrEqualTo(x => x.AmortizationStartDate)
                    .WithMessage(InvalidAmortizationEndDate);

                DateTime grantLastVestDate = GetGrantLastVestDate(vestingSegments);

                RuleFor(x => x.AmortizationEndDate)
                    .LessThanOrEqualTo(grantLastVestDate)
                    .WithMessage(InvalidAmortizationEndDateLastVestingdate);

                RuleFor(x => x.EstForfeitureRate)
                    .Must(rate => !rate.HasValue || (rate >= 0 && rate <= 100))
                    .WithMessage(InvalidEstForfeitureRate);
            }
        }

        /// <summary>
        /// Gets the latest vesting date from the vesting schedule segments.
        /// </summary>
        [Trace]
        private DateTime GetGrantLastVestDate(List<VestingScheduleSegment> vestingSegments)
        {
            return vestingSegments.Max(segment => segment.VestDate);
        }
    }
}
