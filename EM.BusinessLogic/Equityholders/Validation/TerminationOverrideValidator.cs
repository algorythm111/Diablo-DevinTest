using EM.BusinessLogic.Awards.Overrides;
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
        }
    }
}
