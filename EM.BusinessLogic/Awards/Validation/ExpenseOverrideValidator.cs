using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ExpenseOverrideValidator : AbstractValidator<ExpenseOverride>
    {
        public ExpenseOverrideValidator()
        {
            RuleFor(x => x.ExpenseToDate).GreaterThanOrEqualTo(0).WithMessage("Expense To Date cannot be negative");
        }
    }
}
