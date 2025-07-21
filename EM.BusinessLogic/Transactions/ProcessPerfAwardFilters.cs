using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Transactions;
using System.Collections.Generic;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessPerfAwardFilters : BaseProcessPerfAwardFilters
    {
        public PerformanceEventType PerformanceEventType { get; set; }
        public List<AwardType> GrantTypes { get; set; }
        public List<CustomAttributeFilter> ParticipantAttributeFilters { get; set; }
        public List<CustomAttributeFilter> GrantAttributeFilters { get; set; }

        public ProcessPerfAwardFilters()
        {
            GrantTypes = new List<AwardType>();
        }

    }
}
