using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ForfeitureRateOverrideValidator : AbstractValidator<ForfeitureRateOverride>
    {
        private const string AsOfDateGreaterThanVestingDate = "As of Date cannot be greater than Vesting Date.";

        public ForfeitureRateOverrideValidator(List<VestingScheduleSegment> vestingSegments, bool isPerformanceHybridEnabled = false)
        {
            When(x => x.Id == 0, () =>
            {
                Include(new BaseOverrideValidator());

                RuleFor(x => x.ForfeiturePercentage)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("Forfeiture Percentage cannot be negative.");

                if (isPerformanceHybridEnabled)
                {
                    DateTime grantLastVestDate = GetGrantLastVestDate(vestingSegments);
                    RuleFor(x => x.VestingDate)
                        .GreaterThanOrEqualTo(x => x.AsOfDate)
                        .When(x => x.VestingDate.HasValue)
                        .WithMessage(AsOfDateGreaterThanVestingDate);
                }
            });
            
        }

        [Trace]
        private DateTime GetGrantLastVestDate(List<VestingScheduleSegment> vestingSegments)
        {
            return vestingSegments.Max(segment => segment.VestDate);
        }
    }
}
