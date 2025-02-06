using System;
using System.Collections.Generic;
using System.Text;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.DTO.BulkAccountingUpdate
{
    /// <summary>
    /// This class represent all data-points for Bulk grant info.
    /// </summary>
    public class BulkGrantInfoUpdateDTO
    {
        public string AccountingMethod { get; set; } = null;
        public DateTime? ReEligibilityDate { get; set; }
        public DateTime? AccountingCreateDate { get; set; }
        public string ExpenseStartType { get; set; } = null;
        public string AmortizationMethod { get; set; } = null;

        public List<long> AwardIds { get; set; }
        public List<long> OptionIds { get; set; }
    }
}
