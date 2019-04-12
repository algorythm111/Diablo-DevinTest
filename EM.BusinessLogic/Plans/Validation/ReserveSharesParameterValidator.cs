using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class ReserveSharesParameterValidator : AbstractValidator<ReserveSharesParameter>
    {
        public ReserveSharesParameterValidator()
        {
            RuleFor(x => x.ReserveFactor).GreaterThanOrEqualTo(0);
        }
    }
}
