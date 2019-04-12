using FluentValidation;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderInfoValidator : AbstractValidator<EquityHolderInfo>
    {
        public EquityHolderInfoValidator()
        {
            RuleFor(x => x.AnnualSalary).GreaterThanOrEqualTo(0);
        }
    }
}
