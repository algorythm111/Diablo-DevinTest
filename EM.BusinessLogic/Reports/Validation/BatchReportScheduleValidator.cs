using FluentValidation;

namespace EM.BusinessLogic.Reports.Validation
{
    public class BatchReportScheduleValidator : AbstractValidator<BatchReportSchedule>
    {
        public BatchReportScheduleValidator()
        {
            RuleFor(x => x.Event).NotEmpty();
            RuleFor(x => x.Event.SRunTime).NotEmpty();
            RuleFor(x => x.ScheduleName).NotEmpty();
            RuleFor(x => x.NotifyMe).NotNull();
        }
    }
}
