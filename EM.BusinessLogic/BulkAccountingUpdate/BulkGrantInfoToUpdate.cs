using EM.BusinessLogic.BulkAccountingUpdate.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate
{
    public class BulkGrantInfoToUpdate
    {
        public AccountingMethod AccountingMethod { get; set; }
        public DateTime? ReEligibilityDate { get; set; }
        public DateTime? AccountingCreateDate { get; set; }
        public ExpenseStartTypes ExpenseStartTypes { get; set; }
        public AmortizationMethod AmortizationMethod { get; set; }
    }
}
