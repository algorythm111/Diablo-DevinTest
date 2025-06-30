using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class QualificationValidator : AbstractValidator<Qualification>
    {
        public QualificationValidator()
        {
            RuleFor(x => x.Action).SetValidator(new TerminationRuleActionValidator(isQualificationAction: true));
            RuleFor(x => x.Conditions).NotEmpty();
            RuleForEach(x => x.Conditions).SetValidator(new QualificationConditionValidator());
        }
    }
}
