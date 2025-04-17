using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class QualificationValidator : AbstractValidator<Qualification>
    {
        public QualificationValidator()
        {
            RuleFor(x => x.Expression).NotEmpty();
            RuleFor(x => x.TerminationAction).NotEmpty();
            RuleFor(x => x.ProrationSettings).Null().When(x => x.TerminationAction != "7");
            RuleFor(x => x.ProrationSettings).NotNull().SetValidator(new ProrationSettingsValidator()).When(x => x.TerminationAction == "7");
        }
    }
}
