using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Validation
{
    namespace EM.BusinessLogic.BulkAccountingUpdate.Validation
    {
        public class BulkGrantInfoUpdateValidator : AbstractValidator<BulkGrantInfoToUpdate>
        {
            public BulkGrantInfoUpdateValidator()
            {
                RuleFor(x => x.AccountingMethod)
                    .Must(BeValidAccountingMethod)
                    .When(x => !string.IsNullOrEmpty(x.AccountingMethod))
                    .WithMessage("Invalid Accounting Method");

                RuleFor(x => x.ExpenseStartType)
                    .Must(BeValidExpenseStartType)
                    .When(x => !string.IsNullOrEmpty(x.ExpenseStartType))
                    .WithMessage("Invalid Expense Start Type");

                RuleFor(x => x.AmortizationMethod)
                    .Must(BeValidAmortizationMethod)
                    .When(x => !string.IsNullOrEmpty(x.AmortizationMethod))
                    .WithMessage("Invalid Amortization Method");
            }

            private bool BeValidAccountingMethod(string accountingMethod)
            {
                return new[] { "FIXED", "VARIABLE" }.Contains(accountingMethod.Trim().ToUpper());
            }

            private bool BeValidExpenseStartType(string expenseStartType)
            {
                return new[] { "GRANT DATE", "VESTING START DATE" }.Contains(expenseStartType.Trim().ToUpper());
            }

            private bool BeValidAmortizationMethod(string amortizationMethod)
            {
                return new[] { "STRAIGHT-LINE", "GRADED" }.Contains(amortizationMethod.Trim().ToUpper());
            }
        }
    }
}
