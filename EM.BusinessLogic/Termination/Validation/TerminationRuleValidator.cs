using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class TerminationRuleValidator : AbstractValidator<TerminationRule>
    {
        public TerminationRuleValidator()
        {
            RuleFor(x => x.AwardTypes).NotEmpty();
            RuleFor(x => x.Plans).NotEmpty();
            RuleFor(x => x.TerminationReason).NotEmpty();
            RuleFor(x => x.Action).NotNull().SetValidator(new TerminationRuleActionValidator());
            RuleFor(x => x.Qualifications.Count).InclusiveBetween(0, 3).When(x => x.Qualifications != null);
            RuleForEach(x => x.Qualifications).SetValidator(new QualificationValidator());
        }
    }
}