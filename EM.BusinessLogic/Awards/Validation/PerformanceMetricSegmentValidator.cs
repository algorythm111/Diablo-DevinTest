using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceMetricSegmentValidator : AbstractValidator<PerformanceMetricSegment>
    {
        public PerformanceMetricSegmentValidator(bool isHybridModelOrApply = false)
        {
            RuleFor(x => x.MinimumPerformanceFactor).LessThanOrEqualTo(x => x.MaximumPerformanceFactor).WithMessage("Minimum performance factor cannot exceed maximum performance factor");
            RuleFor(x => x.MinimumPerformanceFactor).GreaterThanOrEqualTo(0);
            RuleFor(x => x.MinimumPerformanceFactor).LessThanOrEqualTo(9999);
            RuleFor(x => x.MaximumPerformanceFactor).GreaterThan(0).When(x => x.MinimumPerformanceFactor != 0 && x.ProcessedDate == null);
            RuleFor(x => x.MaximumPerformanceFactor).LessThanOrEqualTo(9999);
            RuleFor(x => x.MetricName).NotEmpty().Unless(x => x.PercentOfCycleSegmentShares == 0).WithMessage("A Metric Name is required when percent of cycle segment shares is greater than 0.");
            RuleFor(x => x.PercentOfCycleSegmentShares).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PercentOfCycleSegmentShares).LessThanOrEqualTo(100);
            RuleFor(x => x.PerformanceTreatmentType).IsInEnum();
            RuleFor(x => x.PerformanceTreatmentType).Must(x => x != Enums.PerformanceTreatmentType.None).When(x => isHybridModelOrApply);
        }
    }
}
