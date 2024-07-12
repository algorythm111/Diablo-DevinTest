using System.Collections.Generic;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeHistoryToUpdate
    {
        public IEnumerable<EquityHolderAttributeHistoryValueToUpdate> Histories { get; set; }

        public EquityHolderAttributeHistoryToUpdate()
        {
            Histories = new List<EquityHolderAttributeHistoryValueToUpdate>();
        }
    }
}
