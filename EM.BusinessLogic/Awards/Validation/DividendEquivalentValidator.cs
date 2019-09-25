using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class DividendEquivalentValidator : AbstractValidator<DividendEquivalent>
    {
        public DividendEquivalentValidator()
        {
            RuleFor(x => x.AwardId).NotNull();
            RuleFor(x => x.PayoutType).NotNull();
            RuleFor(x => x.PaymentRate).NotNull();
        }
    }
}
