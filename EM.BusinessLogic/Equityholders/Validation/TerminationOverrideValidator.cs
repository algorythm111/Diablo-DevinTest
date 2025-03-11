using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class TerminationOverrideValidator : AbstractValidator<TerminationOverride>
    {
        public TerminationOverrideValidator()
        {
            RuleFor(x => x.Id).NotEmpty().GreaterThan(0);
            RuleFor(x => (int)x.AwardType).NotEmpty();
            RuleFor(x => x.SharesToCancel).GreaterThanOrEqualTo(0).When(x => x.SharesToCancel.HasValue);
            RuleFor(x => x.SharesToCancel).Empty().When(x => x.TerminationAction == TerminationAction.Forfeit || x.TerminationAction == TerminationAction.ContinueVest);
            RuleFor(x => x.TerminationAction).IsInEnum().When(x => x.TerminationAction.HasValue);
        }
    }
}
