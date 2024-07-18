using System;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeHistoryResult : EquityHolderAttributeHistoryValueToUpdate
    {
        public DateTime? AsOfDate { get; set; }
    }
}
