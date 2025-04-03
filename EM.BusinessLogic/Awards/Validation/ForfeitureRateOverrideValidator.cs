using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ForfeitureRateOverrideValidator : AbstractValidator<ForfeitureRateOverride>
    {
        private const string VestingDateRequiredForCycle = "Vesting Date is required when Performance Cycle is provided.";
        private const string VestingDateAndCycleRequiredForMetric = "Vesting Date and Performance Cycle are required when Performance Metric is provided.";
        private const string VestingDateNullPerformanceHybridDisabled = "Vesting Date must be null when Performance Hybrid is disabled.";
        private const string PerformanceCycleNullPerformanceHybridDisabled = "Performance Cycle must be null when Performance Hybrid is disabled.";
        private const string MetricNullPerformanceHybridDisabled = "Metric must be null when Performance Hybrid is disabled.";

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
                    ApplyPerformanceHybridEnabledRules();
                }
                else
                {
                    ApplyPerformanceHybridDisabledRules();
                }
            });
        }

        /// <summary>
        /// Applies validation rules when Performance Hybrid Feature is enabled.
        /// </summary>
        [Trace]
        private void ApplyPerformanceHybridEnabledRules()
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
        }

        /// <summary>
        /// Applies validation rules when Performance Hybrid Feature is disabled.
        /// </summary>
        [Trace]
        private void ApplyPerformanceHybridDisabledRules()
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
    }
}
