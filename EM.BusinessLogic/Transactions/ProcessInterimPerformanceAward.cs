using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessInterimPerformanceAward : ProcessOverride
    {
        public ProcessInterimPerformanceAward()
        {
            Awards = new List<InterimPerformanceAward>();
            AwardsOutsideRange = new List<InterimPerformanceAward>();
        }

        public List<InterimPerformanceAward> Awards { get; set; }
        public List<InterimPerformanceAward> AwardsOutsideRange { get; set; }

        //public string AwardsOutsideRangeErrorMessage => AwardsOutsideRange.Count > 0
        //    ? "There are few awards where ther Performance factor is outside the range of Min & Max Performance Factor"
        //    : string.Empty;

        public bool AwardsOutsideRangeFlag => AwardsOutsideRange.Count > 0;


        public ISavePerformanceEventsProcessingResult ProcessPerformanceEvents(
            IEventRepository eventRepository, int companyId, int userId,
            PerformanceEventType performanceEventType, PerformanceAwardType? performanceAwardType,
            decimal? performanceFactor)
        {
            return eventRepository.ProcessPerformanceEvents(this, performanceEventType, performanceAwardType,
                companyId, userId, performanceFactor);
        }

    }
}