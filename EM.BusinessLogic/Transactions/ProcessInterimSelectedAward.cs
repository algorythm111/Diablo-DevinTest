using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessInterimSelectedAward : ProcessOverride
    {
        public ProcessInterimSelectedAward()
        {
            Awards = new List<ProcessSelectedRsAward>();
        }
        public ProcessEventsFilters EventsFilters { get; set; }
        public List<ProcessSelectedRsAward> Awards { get; set; }

        [Transaction]
        public ISaveAwardsProcessingResult ProcessRestrictedAwards(IEventRepository eventRepository, int companyId, int userId)
        {
            return eventRepository.ProcessRestrictedAwards(companyId, userId, this);
        }

        [Transaction]
        public ISaveAwardsProcessingResult ProcessPIUAwards(IEventRepository eventRepository, int companyId, int userId)
        {
            return eventRepository.ProcessRestrictedAwards(companyId, userId, this, true);
        }

    }
}