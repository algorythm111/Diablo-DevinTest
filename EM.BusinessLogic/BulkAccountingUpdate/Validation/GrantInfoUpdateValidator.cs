using EM.BusinessLogic.BulkAccountingUpdate.Enums;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace EM.BusinessLogic.BulkAccountingUpdate.Validation
    {
        public class BulkGrantInfoUpdateValidator : AbstractValidator<BulkGrantInfoToUpdate>
        {
        private const string InvalidAccountingMethodMessage = "Invalid Accounting Method.";
        private const string InvalidExpenseTypeMessage = "Invalid Expense Type.";
        private const string InvalidAmortizationMessage = "Invalid Amortization Method.";
        public BulkGrantInfoUpdateValidator()
            {
            RuleFor(x => x.AccountingMethod)
                .IsInEnum()
                .WithMessage(InvalidAccountingMethodMessage);
                

            RuleFor(x => x.ExpenseStartTypes)
                .IsInEnum()
                .WithMessage(InvalidExpenseTypeMessage);

            RuleFor(x => x.AmortizationMethod)
                .IsInEnum()
                .WithMessage(InvalidAmortizationMessage);
             }
        }
    }
