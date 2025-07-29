using System.Linq;
using EM.BusinessLogic.Awards.Helpers;
using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class TerminationRuleValidator : AbstractValidator<TerminationRule>
    {
        public TerminationRuleValidator()
        {
            RuleFor(x => x.AwardTypes).NotEmpty();

            RuleFor(x => x.AwardTypes)
                .Must(x => x.All(a => a.IsPerformance()))
                .Unless(x => x.AwardTypes == null)
                .When(x => x.Action?.ProrationSettings?.UsePerformancePeriodFlag == true ||
                           x.Qualifications.Any(q => q.Action?.ProrationSettings?.UsePerformancePeriodFlag == true))
                .WithMessage("The 'Use Performance Period' proration setting can only be applied to performance grants.");

            RuleFor(x => x.Plans).NotEmpty();
            RuleFor(x => x.TerminationReason).NotEmpty();
            RuleFor(x => x.Action).NotNull().SetValidator(new TerminationRuleActionValidator());
            RuleFor(x => x.Qualifications.Count).InclusiveBetween(0, 3).When(x => x.Qualifications != null);
            RuleForEach(x => x.Qualifications).SetValidator(new QualificationValidator());
        }
    }
}