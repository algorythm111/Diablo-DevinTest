using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceRestrictedAwardValidator<T> : RestrictedAwardValidator<T> where T : PerformanceRestrictedAward
    {
        public PerformanceRestrictedAwardValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.PerformanceCycleSegments).NotEmpty().When(x => x.Id != 0);
            RuleForEach(x => x.PerformanceCycleSegments).SetValidator(x => new PerformanceCycleSegmentValidator(x.IsHybridModel, originalPerformanceCycleSegments : repo.GetOriginalPerformanceCycles(x.Id, x.AwardType)));
            RuleFor(x => x).Must(y => PerfScheduleNotExceedVestSchedule(repo, y)).When(x => x.TransferData == null && x.AwardType.IsBankingModel(x.PerformanceAwardType) && x.Id == 0 && !x.IsHybridModel).WithMessage("Performance schedule not within the vesting schedule");
            RuleFor(x => x).Must(y => PerfScheduleMatchVestSchedule(y)).When(x => x.IsHybridModel && x.Id != 0).WithMessage("Performance schedule not match the vesting schedule");
        }

        [Trace]
        private bool PerfScheduleNotExceedVestSchedule(IAwardValidationRepository repo, PerformanceRestrictedAward rs)
        {
            return repo.VerifyScheduleEndDates(rs.AwardType, rs.PerformanceAwardType, rs.PerformanceScheduleId, rs.VestingTemplateId) == 1;
        }

        [Trace]
        private bool PerfScheduleMatchVestSchedule(PerformanceRestrictedAward rs)
        {
            var isMatch = rs.IsHybridModel && rs.VestingSchedules.Count > 0;
            var vestingSchedule = rs.VestingSchedules.Last();
            isMatch &= vestingSchedule.VestingSegments.Count() == rs.PerformanceCycleSegments.Count();
            VestingScheduleSegment vestingSegment;
            PerformanceCycleSegment perfCycle;
            for (var i = 0; isMatch && i < vestingSchedule.VestingSegments.Count(); i++)
            {
                vestingSegment = vestingSchedule.VestingSegments[i];
                perfCycle = rs.PerformanceCycleSegments[i];
                isMatch &= vestingSegment.VestDate == perfCycle.VestDate;
                isMatch &= vestingSegment.Shares == perfCycle.CycleTargetShares;
            }

            return isMatch;
        }
    }
}
