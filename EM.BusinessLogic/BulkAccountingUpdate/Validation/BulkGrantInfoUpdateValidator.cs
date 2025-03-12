using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.DTO.BulkAccountingUpdate.Enum;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Validation
{
    /// <summary>
    /// Added Bulk GrantInfo Validator
    /// </summary>
    public class BulkGrantInfoUpdateValidator : AbstractValidator<BulkGrantInfoToUpdate>
    {
        private const string InvalidAccountingMethodMessage = "Invalid Accounting Method.";
        private const string InvalidExpenseTypeMessage = "Invalid Expense Type.";
        private const string InvalidAmortizationMessage = "Invalid Amortization Method.";
        private const string InvalidForfeitureMessage = "Invalid Forfeiture Method";
        public BulkGrantInfoUpdateValidator()
        {
            RuleFor(x => x.AccountingMethod)
                .IsInEnum()
                .WithMessage(InvalidAccountingMethodMessage);


            RuleFor(x => x.ExpenseStartType)
                .IsInEnum()
                .WithMessage(InvalidExpenseTypeMessage);

            RuleFor(x => x.AmortizationMethod)
                .IsInEnum()
                .WithMessage(InvalidAmortizationMessage);

            RuleFor(x => x.ForfeitureMethod)
                .IsInEnum()
                .WithMessage(InvalidForfeitureMessage);
        }
    }
}
