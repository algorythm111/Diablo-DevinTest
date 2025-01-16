using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceStockOptionValidator<T> : StockOptionValidator<T> where T : PerformanceStockOption
    {
        public PerformanceStockOptionValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.PerformanceCycleSegments).NotEmpty().When(x => x.Id != 0);            
            RuleForEach(x => x.PerformanceCycleSegments).SetValidator(new PerformanceCycleSegmentValidator());
            RuleFor(x => x).Must(y => PerfScheduleNotExceedVestSchedule(repo, y)).When(x => x.TransferData == null && x.AwardType.IsBankingModel(x.PerformanceAwardType) && x.Id == 0).WithMessage("Performance schedule not within the vesting schedule");
        }

        [Trace]
        private bool PerfScheduleNotExceedVestSchedule(IAwardValidationRepository repo, PerformanceStockOption option)
        {
            return repo.VerifyScheduleEndDates(option.AwardType, option.PerformanceAwardType, option.PerformanceScheduleId,option.VestingTemplateId) == 1;
        }
    }
}
