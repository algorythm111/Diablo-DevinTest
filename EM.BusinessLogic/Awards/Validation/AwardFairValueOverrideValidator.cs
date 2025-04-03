using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.Awards.Validation
{
    public class AwardFairValueOverrideValidator : AbstractValidator<AwardFairValueOverride>
    {
        private const string AsOfDateGreaterThanVestingDate = "As of Date cannot be greater than Vesting Date.";
        private const string VestingDateRequiredForCycle = "Vesting Date is required when Performance Cycle is provided.";
        private const string VestingDateAndCycleRequiredForMetric = "Vesting Date and Performance Cycle are required when Performance Metric is provided.";
        private const string VestingDateNullPerformanceHybridDisabled = "Vesting Date must be null when Performance Hybrid is disabled.";
        private const string PerformanceCycleNullPerformanceHybridDisabled = "Performance Cycle must be null when Performance Hybrid is disabled.";
        private const string MetricNullPerformanceHybridDisabled = "Metric must be null when Performance Hybrid is disabled.";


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
                ApplyPerformanceHybridEnabledRules();
            }
            else
            {
                ApplyPerformanceHybridDisabledRules();
            }
        }

        private void ApplyPerformanceHybridDisabledRules()
        {
            RuleFor(x => x.TrancheDate)
                .Null()
                .WithMessage(VestingDateNullPerformanceHybridDisabled);

            RuleFor(x => x.PerformanceCycle)
                .Null()
                .WithMessage(PerformanceCycleNullPerformanceHybridDisabled);

            RuleFor(x => x.PerformanceMetric)
                .Null()
                .WithMessage(MetricNullPerformanceHybridDisabled);
        }

        private void ApplyPerformanceHybridEnabledRules()
        {
            RuleFor(x => x.TrancheDate)
                    .NotNull()
                    .When(x => x.PerformanceCycle != null)
                    .WithMessage(VestingDateRequiredForCycle);

            RuleFor(x => x.TrancheDate)
                .NotNull()
                .When(x => x.PerformanceMetric != null)
                .WithMessage(VestingDateAndCycleRequiredForMetric);

            RuleFor(x => x.PerformanceCycle)
                .NotNull()
                .When(x => x.PerformanceMetric != null)
                .WithMessage(VestingDateAndCycleRequiredForMetric);

            RuleFor(x => x.TrancheDate)
                .GreaterThanOrEqualTo(x => x.AsOfDate)
                .When(x => x.TrancheDate.HasValue)
                .WithMessage(AsOfDateGreaterThanVestingDate);
        }
    }
}
