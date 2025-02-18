using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for Bulk Expense Override Update flow's business object
    /// </summary>
    public class BulkExpenseOverrrideUpdateValidator : AbstractValidator<IList<BulkExpenseOverride>>
    {
        public BulkExpenseOverrrideUpdateValidator()
        {
            RuleForEach(x => x).ChildRules(expense =>
            {
                expense.RuleFor(x => x.ExpenseToDate)
                    .GreaterThanOrEqualTo(0)
                    .When(x => x.ExpenseToDate.HasValue)
                    .WithMessage("Expense To Date cannot be negative.");

                expense.RuleFor(x => x.CommonEquivalentExpenseToDate)
                    .GreaterThanOrEqualTo(0)
                    .When(x => x.CommonEquivalentExpenseToDate.HasValue)
                    .WithMessage("Common Equivalent Expense To Date cannot be negative.");

                expense.RuleFor(x => x.VestedExpense)
                    .GreaterThanOrEqualTo(0)
                    .When(x => x.VestedExpense.HasValue)
                    .WithMessage("Vested Expense cannot be negative.");
            });
        }
    }
}
