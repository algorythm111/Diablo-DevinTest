using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ServicePeriodOverrideValidator : AbstractValidator<ServicePeriodOverride>
    {
        private const string InvalidServiceDates = "Service End Date cannot be earlier than Service Period Begin Date.";
        private const string AsOfDateGreaterThanVestingDate = "As of Date cannot be greater than Vesting Date.";
        private const string ServiceBeginDateGreaterThanLastVestDate = "Service Begin Date cannot be greater than Last Vest Date.";
        private const string ServiceEndDateGreaterThanLastVestDate = "Service End Date cannot be greater than Last Vest Date.";

        public ServicePeriodOverrideValidator(List<VestingScheduleSegment> vestingSegments, bool isPerformanceHybridEnabled = false)
        {
            When(x => x.Id == 0, () =>
            {
                Include(new BaseOverrideValidator());

                RuleFor(x => x.MetricNumber)
                .Must(x => x == null || (x >= 0 && x <= 99)) // Allow null or validate if within the range
                .WithMessage("Metric Number must be between 0 and 99 if provided.");

                When(x => !x.RecognizeUnamortizedExpenseStraightline, () =>
                {
                    RuleFor(x => x.ServicePeriodBeginDate)
                        .LessThanOrEqualTo(x => x.ServicePeriodEndDate)
                        .WithMessage(InvalidServiceDates);
                });

                if (isPerformanceHybridEnabled)
                {
                    DateTime grantLastVestDate = GetGrantLastVestDate(vestingSegments);
                    RuleFor(x => x.VestingDate)
                        .GreaterThanOrEqualTo(x => x.AsOfDate)
                        .When(x => x.VestingDate.HasValue)
                        .WithMessage(AsOfDateGreaterThanVestingDate);

                    RuleFor(x => x.ServicePeriodBeginDate)
                        .LessThanOrEqualTo(grantLastVestDate)
                        .WithMessage(ServiceBeginDateGreaterThanLastVestDate);

                    RuleFor(x => x.ServicePeriodEndDate)
                        .LessThanOrEqualTo(grantLastVestDate)
                        .WithMessage(ServiceEndDateGreaterThanLastVestDate);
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
