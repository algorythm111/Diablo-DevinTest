using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class AwardFairValueOverrideValidator : AbstractValidator<AwardFairValueOverride>
    {
        private const string AsOfDateGreaterThanVestingDate = "As of Date cannot be greater than Vesting Date.";

        public AwardFairValueOverrideValidator(List<VestingScheduleSegment> vestingSegments, bool isPerformanceHybridEnabled = false)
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

            if (isPerformanceHybridEnabled)
            {
                DateTime grantLastVestDate = GetGrantLastVestDate(vestingSegments);
                RuleFor(x => x.TrancheDate)
                    .GreaterThanOrEqualTo(x => x.AsOfDate)
                    .When(x => x.TrancheDate.HasValue)
                    .WithMessage(AsOfDateGreaterThanVestingDate);
            }
        }

        [Trace]
        private DateTime GetGrantLastVestDate(List<VestingScheduleSegment> vestingSegments)
        {
            return vestingSegments.Max(segment => segment.VestDate);
        }
    }
}
