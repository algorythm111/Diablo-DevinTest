using System.Linq;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceCycleSegmentValidator : AbstractValidator<PerformanceCycleSegment>
    {
        public PerformanceCycleSegmentValidator(bool isHybridModel = false, bool applyToHybrid = false)
        {
            RuleFor(x => x).Must(Totals100).WithMessage("Metric cycle segment percentages must tally to 100");
            RuleFor(x => x.CycleNumber).GreaterThan(0);
            RuleFor(x => x.Time).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Unit).NotEmpty();
            RuleFor(x => x.PercentSharesGranted).GreaterThan(0);
            RuleFor(x => x.PercentSharesGranted).LessThanOrEqualTo(100);
            RuleFor(x => x.PerformanceScheduleId).GreaterThan(0).When(x => isHybridModel).WithMessage("Performance Cycles must be assigned");
            RuleForEach(x => x.PerformanceMetricSegments).SetValidator(x => new PerformanceMetricSegmentValidator(isHybridModel || applyToHybrid));
        }

        [Trace]
        private bool Totals100(PerformanceCycleSegment segment)
        {
            if (segment.PerformanceMetricSegments.Sum(x => x.PercentOfCycleSegmentShares) == 100) return true;
            return false;
        }

    }
}
