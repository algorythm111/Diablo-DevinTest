using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class QualificationValidator : AbstractValidator<Qualification>
    {
        public QualificationValidator()
        {
            RuleFor(x => x.Expression).NotEmpty();
            RuleFor(x => x.Action).SetValidator(new TerminationRuleActionValidator());
        }
    }
}
