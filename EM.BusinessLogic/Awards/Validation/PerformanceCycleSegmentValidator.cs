using System.Linq;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceCycleSegmentValidator : AbstractValidator<PerformanceCycleSegment>
    {
        public PerformanceCycleSegmentValidator()
        {
            RuleFor(x => x).Must(Totals100).WithMessage("Metric cycle segment percentages must tally to 100");
            RuleFor(x => x.CycleNumber).GreaterThan(0);
            RuleFor(x => x.Time).GreaterThan(0);
            RuleFor(x => x.Unit).NotEmpty();
            RuleFor(x => x.PerformanceMetricSegments).SetCollectionValidator(new PerformanceMetricSegmentValidator());
        }

        private bool Totals100(PerformanceCycleSegment segment)
        {
            if (segment.PerformanceMetricSegments.Sum(x => x.PercentOfCycleSegmentShares) == 100) return true;
            return false;
        }

    }
}
