using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class AwardTerminationConfigurationValidator : AbstractValidator<AwardTerminationConfiguration>
    {
        public AwardTerminationConfigurationValidator()
        {
            RuleFor(x => x.TerminationConfigurations).SetCollectionValidator(new TerminationConfigurationValidator());
        }
    }
}
