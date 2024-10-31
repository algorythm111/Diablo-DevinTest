using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceRestrictedAwardValidator<T> : RestrictedAwardValidator<T> where T : PerformanceRestrictedAward
    {
        public PerformanceRestrictedAwardValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.PerformanceCycleSegments).NotEmpty().When(x => x.Id != 0);
            RuleForEach(x => x.PerformanceCycleSegments).SetValidator(x => new PerformanceCycleSegmentValidator(x.IsHybridModel));
            RuleFor(x => x).Must(y => PerfScheduleNotExceedVestSchedule(repo, y)).When(x => x.AwardType.IsBankingModel(x.PerformanceAwardType) && x.Id == 0 && !x.IsHybridModel).WithMessage("Performance schedule not within the vesting schedule");
        }

        [Trace]
        private bool PerfScheduleNotExceedVestSchedule(IAwardValidationRepository repo, PerformanceRestrictedAward rs)
        {
            return repo.VerifyScheduleEndDates(rs.AwardType, rs.PerformanceAwardType, rs.PerformanceScheduleId, rs.VestingTemplateId) == 1;
        }
    }
}
