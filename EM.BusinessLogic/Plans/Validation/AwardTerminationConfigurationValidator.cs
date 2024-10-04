using System.Linq;
using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class AwardTerminationConfigurationValidator : AbstractValidator<AwardTerminationConfiguration>
    {
        public AwardTerminationConfigurationValidator()
        {
            RuleForEach(x => x.TerminationConfigurations).SetValidator(new TerminationConfigurationValidator());
            RuleFor(x => x.TerminationConfigurations).Must(x => !x.GroupBy(g => g.TerminationTypeId).Any(g => g.Count() > 1));
        }
    }
}
