using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessPerfAwardFilters : BaseProcessPerfAwardFilters
    {
        public PerformanceEventType PerformanceEventType { get; set; }
        public List<AwardType> GrantTypes { get; set; }

        public ProcessPerfAwardFilters()
        {
            GrantTypes = new List<AwardType>();
        }

    }
}
