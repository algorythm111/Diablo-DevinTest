using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class RetirementEligibilityValidator : AbstractValidator<RetirementEligibility>
    {
        public RetirementEligibilityValidator()
        {
            RuleFor(x => x.ServiceYears).InclusiveBetween(0, 99);
            RuleFor(x => x.RetirementAge).InclusiveBetween(10, 99);
        }
    }
}
