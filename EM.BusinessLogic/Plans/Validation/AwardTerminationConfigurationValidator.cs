using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class AwardTerminationConfigurationValidator : AbstractValidator<AwardTerminationConfiguration>
    {
        public AwardTerminationConfigurationValidator()
        {
            RuleForEach(x => x.TerminationConfigurations).SetValidator(new TerminationConfigurationValidator());
        }
    }
}
