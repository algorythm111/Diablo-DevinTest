using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Validation
{
    public class BulkCancellationExpenseTreatmentUpdateValidator: AbstractValidator<BulkCancellationExpenseTreatmentToUpdate>
    {
        private const string InvalidExpenseTreatmentMessage = "Invalid Expense Treatment.";

        public BulkCancellationExpenseTreatmentUpdateValidator()
        {
            RuleFor(x => x.ExpenseTreatment)
                 .IsInEnum()
                 .WithMessage(InvalidExpenseTreatmentMessage);
        }
    }
}
