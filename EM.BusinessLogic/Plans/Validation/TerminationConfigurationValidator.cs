using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class TerminationConfigurationValidator : AbstractValidator<TerminationConfiguration>
    {
        public TerminationConfigurationValidator()
        {
            RuleFor(x => x.TerminationTypeId).GreaterThan(0);
            RuleFor(x => x.TerminationExercisePeriodUnits).InclusiveBetween(0, 99999999);
        }
    }
}
