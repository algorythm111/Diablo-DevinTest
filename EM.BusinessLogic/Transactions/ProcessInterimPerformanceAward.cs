using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Enums;
using Datadog.Trace.Annotations;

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


        [Trace]
        public ISavePerformanceEventsProcessingResult ProcessPerformanceEvents(
            IEventRepository eventRepository, int companyId, int userId,
            PerformanceEventType performanceEventType, PerformanceAwardType? performanceAwardType,
            decimal? performanceFactor, DateTime? cancellationDate )
        {
            return eventRepository.ProcessPerformanceEvents(this, performanceEventType, performanceAwardType,
                companyId, userId, performanceFactor, cancellationDate);
        }

        [Trace]
        public ISavePerformanceEventsProcessingResult ProcessPerformancePiuEvents(IEventRepository eventRepository,
            int companyId, int userId, PiuEventType performanceEventType, PerformanceAwardType? performanceAwardType,
            decimal? performanceFactor)
        {
            PerformanceEventType eventType;

            switch (performanceEventType)
            {
                case PiuEventType.PIUBanking:
                    eventType = PerformanceEventType.PerformanceBanking;
                    break;
                case PiuEventType.PIUPerformanceCash:
                    eventType = PerformanceEventType.CpsuPayoutWithRelease;
                    break;
                case PiuEventType.PIUPerformanceStock:
                    eventType = PerformanceEventType.VestWithRelease;
                    break;
                case PiuEventType.PIUPerformanceTrueup:
                    eventType = PerformanceEventType.PIUPerfTrueUp;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(performanceEventType), performanceEventType, null);
            }

            return eventRepository.ProcessPerformanceEvents(this, eventType, performanceAwardType, companyId, userId,
                performanceFactor);
        }

    }
}