using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ExpenseOverrideValidator : AbstractValidator<ExpenseOverride>
    {
        public ExpenseOverrideValidator()
        {
            Include(new BaseOverrideValidator());

            RuleFor(x => x.ExpenseToDate)
                .GreaterThanOrEqualTo(0)
                .When(x => x.ExpenseToDate.HasValue)
                .WithMessage("Expense To Date cannot be negative.");

            RuleFor(x => x.CommonEquivalentExpenseToDate)
                .GreaterThanOrEqualTo(0)
                .When(x => x.CommonEquivalentExpenseToDate.HasValue)
                .WithMessage("Common Equivalent Expense To Date cannot be negative.");

            RuleFor(x => x.VestedExpense)
                .GreaterThanOrEqualTo(0)
                .When(x => x.VestedExpense.HasValue)
                .WithMessage("Vested Expense cannot be negative.");

            RuleFor(x => x)
                .Must(x => x.ExpenseToDate.HasValue || x.CommonEquivalentExpenseToDate.HasValue || x.VestedExpense.HasValue)
                .WithMessage("At least one of the expense field is required.");
        }
    }
}
