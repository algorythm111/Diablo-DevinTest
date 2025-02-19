using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for Bulk Expense Override Update flow's business object
    /// </summary>
    public class BulkExpenseOverrrideUpdateValidator : AbstractValidator<IList<BulkExpenseOverride>>
    {
        private const string EXPENSE_TO_DATE_CANNOT_BE_NEGATIVE = "Expense To Date cannot be negative.";
        private const string COMMON_EQUIVALENT_EXPENSE_CANNOT_BE_NEGATIVE = "Common Equivalent Expense To Date cannot be negative.";
        private const string VESTED_EXPENSE_CANNOT_BE_NEGATIVE = "Vested Expense cannot be negative.";

        public BulkExpenseOverrrideUpdateValidator()
        {
            RuleForEach(x => x).ChildRules(expense =>
            {
                expense.RuleFor(x => x.ExpenseToDate)
                    .GreaterThanOrEqualTo(0)
                    .When(x => x.ExpenseToDate.HasValue)
                    .WithMessage(EXPENSE_TO_DATE_CANNOT_BE_NEGATIVE);

                expense.RuleFor(x => x.CommonEquivalentExpenseToDate)
                    .GreaterThanOrEqualTo(0)
                    .When(x => x.CommonEquivalentExpenseToDate.HasValue)
                    .WithMessage(COMMON_EQUIVALENT_EXPENSE_CANNOT_BE_NEGATIVE);

                expense.RuleFor(x => x.VestedExpense)
                    .GreaterThanOrEqualTo(0)
                    .When(x => x.VestedExpense.HasValue)
                    .WithMessage(VESTED_EXPENSE_CANNOT_BE_NEGATIVE);
            });
        }
    }
}
