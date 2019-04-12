using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class PlanProvisionValidator : AbstractValidator<PlanProvision>
    {
        public PlanProvisionValidator()
        {
            RuleFor(x => x.ExpirationDays).GreaterThanOrEqualTo(-364);
            RuleFor(x => x.ExpirationDays).LessThanOrEqualTo(364);
            RuleFor(x => x.ExpirationMonths).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ExpirationMonths).LessThanOrEqualTo(11);
            RuleFor(x => x.ExpirationYears).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ExpirationYears).LessThanOrEqualTo(10);
        }
    }
}
