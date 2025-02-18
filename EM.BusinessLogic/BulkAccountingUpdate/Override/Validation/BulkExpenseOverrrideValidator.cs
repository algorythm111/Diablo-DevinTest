using EM.BusinessLogic.Awards.Validation;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for Bulk Expense Override Add flow's business object
    /// </summary>
    public class BulkExpenseOverrrideValidator: AbstractValidator<IList<BulkExpenseOverride>>
    {
        public BulkExpenseOverrrideValidator()
        {
            RuleForEach(e => e).SetValidator(new ExpenseOverrideValidator());
        }
    }
}
