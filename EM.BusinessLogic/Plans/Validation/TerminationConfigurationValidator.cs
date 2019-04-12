using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class TerminationConfigurationValidator : AbstractValidator<TerminationConfiguration>
    {
        public TerminationConfigurationValidator()
        {
            RuleFor(x => x.TerminationExercisePeriodUnits).GreaterThanOrEqualTo(0);
        }
    }
}
