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
        private const string VestingDateRequiredForCycle = "Vesting Date is required when Performance Cycle is provided.";
        private const string VestingDateAndCycleRequiredForMetric = "Vesting Date and Performance Cycle are required when Performance Metric is provided.";
        private const string VestingDateNullPerformanceHybridDisabled = "Vesting Date must be null when Performance Hybrid is disabled.";
        private const string PerformanceCycleNullPerformanceHybridDisabled = "Performance Cycle must be null when Performance Hybrid is disabled.";
        private const string MetricNullPerformanceHybridDisabled = "Metric must be null when Performance Hybrid is disabled.";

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
                    RuleFor(x => x.VestingDate)
                        .NotNull()
                        .When(x => x.PerformanceCycle != null)
                        .WithMessage(VestingDateRequiredForCycle);

                    RuleFor(x => x.VestingDate)
                        .NotNull()
                        .When(x => x.PerformanceMetric != null)
                        .WithMessage(VestingDateAndCycleRequiredForMetric);

                    RuleFor(x => x.PerformanceCycle)
                        .NotNull()
                        .When(x => x.PerformanceMetric != null)
                        .WithMessage(VestingDateAndCycleRequiredForMetric);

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
                else
                {
                    RuleFor(x => x.VestingDate)
                        .Null()
                        .WithMessage(VestingDateNullPerformanceHybridDisabled);

                    RuleFor(x => x.PerformanceCycle)
                        .Null()
                        .WithMessage(PerformanceCycleNullPerformanceHybridDisabled);

                    RuleFor(x => x.PerformanceMetric)
                        .Null()
                        .WithMessage(MetricNullPerformanceHybridDisabled);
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
