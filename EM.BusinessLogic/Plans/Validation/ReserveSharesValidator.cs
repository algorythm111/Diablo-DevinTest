using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class ReserveSharesValidator : AbstractValidator<ReserveShares>
    {
        public ReserveSharesValidator()
        {
            RuleFor(x => x.Comment).Length(0, 250);
            RuleFor(x => x.Shares).GreaterThanOrEqualTo(0);
        }
    }
}