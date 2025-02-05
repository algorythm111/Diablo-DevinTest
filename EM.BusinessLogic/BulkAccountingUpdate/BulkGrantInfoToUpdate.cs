using EM.DTO.BulkAccountingUpdate.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.BusinessLogic.BulkAccountingUpdate
{
    public class BulkGrantInfoToUpdate
    {
        public AccountingMethod AccountingMethod { get; set; }
        public DateTime? ReEligibilityDate { get; set; }
        public DateTime? AccountingCreateDate { get; set; }
        public ExpenseStartType ExpenseStartType { get; set; }
        public AmortizationMethod AmortizationMethod { get; set; }
    }
}
