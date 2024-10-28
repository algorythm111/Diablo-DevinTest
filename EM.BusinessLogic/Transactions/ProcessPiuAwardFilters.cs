using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessPiuAwardFilters : BaseProcessPerfAwardFilters
    {
        public PiuEventType PerformanceEventType { get; set; }

        [Trace]
        public ProcessPerfAwardFilters ToProcessPerfAwardFilters() 
        {
            var awardFilters = new ProcessPerfAwardFilters
            {
                PerformanceModel = PerformanceModel,
                PerformanceFactor = PerformanceFactor,
                VestBeginDate = VestBeginDate,
                VestEndDate = VestEndDate,
                BeginDate = BeginDate,
                EndDate = EndDate,
                PerfGrantNumber = PerfGrantNumber,
                GrantTypes = new List<AwardType>{AwardType.PIU}
            };
            switch (PerformanceEventType)
            {
                case PiuEventType.PIUBanking:
                    awardFilters.PerformanceEventType = Enums.PerformanceEventType.PerformanceBanking;
                    break;
                case PiuEventType.PIUPerformanceCash:
                    awardFilters.PerformanceEventType = Enums.PerformanceEventType.CpsuPayoutWithRelease;
                    break;
                case PiuEventType.PIUPerformanceStock:
                    awardFilters.PerformanceEventType = Enums.PerformanceEventType.VestWithRelease;
                    break;
                case PiuEventType.PIUPerformanceTrueup:
                    awardFilters.PerformanceEventType = Enums.PerformanceEventType.PIUPerfTrueUp;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return awardFilters;
        }
    }
}
