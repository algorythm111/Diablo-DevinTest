using System.Linq;
using FluentValidation;
using Datadog.Trace.Annotations;
using System.Collections.Generic;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceCycleSegmentValidator : AbstractValidator<PerformanceCycleSegment>
    {
        public PerformanceCycleSegmentValidator(bool isHybridModel = false, bool applyToHybrid = false, List<PerformanceCycleSegment> originalPerformanceCycleSegments = null)
        {
            RuleFor(x => x).Must(Totals100).WithMessage("Metric cycle segment percentages must tally to 100");
            RuleFor(x => x.CycleNumber).GreaterThan(0);
            RuleFor(x => x.Time).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Unit).NotEmpty();
            RuleFor(x => x.PercentSharesGranted).GreaterThan(0);
            RuleFor(x => x.PercentSharesGranted).LessThanOrEqualTo(100);
            RuleFor(x => x.PerformanceScheduleId).GreaterThan(0).When(x => isHybridModel).WithMessage("Performance Cycles must be assigned");
            RuleFor(x => x).Must(x => CheckProcessedCycle(x, originalPerformanceCycleSegments)).When(x => isHybridModel).WithMessage("You may not edit a vesting tranche where a metric that has been processed");
            RuleForEach(x => x.PerformanceMetricSegments).SetValidator(x => new PerformanceMetricSegmentValidator(isHybridModel || applyToHybrid));
        }

        [Trace]
        private bool Totals100(PerformanceCycleSegment segment)
        {
            if (segment.PerformanceMetricSegments.Sum(x => x.PercentOfCycleSegmentShares) == 100) return true;
            return false;
        }


        [Trace]
        private bool CheckProcessedCycle(PerformanceCycleSegment segment, List<PerformanceCycleSegment> originalSegments)
        {
            if (originalSegments == null) return true;
            var originalSegment = originalSegments.FirstOrDefault(seg => seg.PerformanceMetricSegments.Any(metric => metric.ProcessedDate.HasValue) && segment.CycleNumber == seg.CycleNumber);
            if (originalSegment != default && (
                segment.CycleBeginDate != originalSegment.CycleBeginDate ||
                segment.CycleEndDate != originalSegment.CycleEndDate ||
                segment.VestDate != originalSegment.VestDate ||
                segment.CycleTargetShares != originalSegment.CycleTargetShares ||
                segment.PerformanceMetricSegments.Count != originalSegment.PerformanceMetricSegments.Count))
                return false;

            return true;
        }

    }
}
