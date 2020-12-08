using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    public class SecurityScheduleValidator : AbstractValidator<SecuritySchedule>
    {
        public SecurityScheduleValidator()
        {
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.ExpirationDate).GreaterThanOrEqualTo(x => x.StartDate).When(x => x.ExpirationDate.HasValue);
        }
    }
}
