using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ExpenseOverrideValidator : AbstractValidator<ExpenseOverride>
    {
        public ExpenseOverrideValidator()
        {
            RuleFor(x => x.ExpenseToDate)
                .GreaterThanOrEqualTo(0)
                .When(x => x.ExpenseToDate.HasValue)
                .WithMessage("Expense To Date cannot be negative");

            RuleFor(x => x.CommonEquivalentExpenseToDate)
                .GreaterThanOrEqualTo(0)
                .When(x => x.CommonEquivalentExpenseToDate.HasValue)
                .WithMessage("Common Equivalent Expense To Date cannot be negative");
        }
    }
}
