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
            RuleFor(x => x.ProrationSettings).Null().When(x => x.Action.TerminationAction != "7");
            RuleFor(x => x.ProrationSettings).NotNull().SetValidator(new ProrationSettingsValidator()).When(x => x.Action.TerminationAction == "7");
            RuleForEach(x => x.Qualifications).SetValidator(new QualificationValidator());
        }
    }
}