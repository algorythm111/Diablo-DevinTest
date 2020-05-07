using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessPerfAwardFilters : BaseAwardFilters
    {
        public PerformanceEventType PerformanceEventType { get; set; }

    }

    //TODO: Keeping this class in the same file. I will have to decide whether i need it later or not. Based on that I will move to a new file or delete it.
    public class ProcessPiuAwardFilters : BaseAwardFilters
    {
        public PiuEventType PiuEventType { get; set; }


        //TODO: I an not sure whether this is needed right now. This might change
        public ProcessPerfAwardFilters ToProcessPerfAwardFilters() 
        {
            var awardFilters = new ProcessPerfAwardFilters
            {
                PerformanceModel = PerformanceModel,
                PerformanceFactor = PerformanceFactor,
                GrantTypes = GrantTypes,
                VestBeginDate = VestBeginDate,
                VestEndDate = VestEndDate,
                BeginDate = BeginDate,
                EndDate = EndDate,
                PerfGrantNumber = PerfGrantNumber,
            };
            switch (PiuEventType)
            {
                case PiuEventType.PIUBanking:
                    awardFilters.PerformanceEventType = PerformanceEventType.PerformanceBanking;
                    break;
                case PiuEventType.PIUCashDistribution:
                    awardFilters.PerformanceEventType = PerformanceEventType.VestWithRelease;
                    break;
                case PiuEventType.PIUStockDistribution:
                    awardFilters.PerformanceEventType = PerformanceEventType.CpsuPayoutWithRelease;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return awardFilters;
        }

        //TODO: Not used yet. Will remove later
        public ProcessEventsFilters ToProcessEventsFilters()
        {
            var awardFilters = new ProcessEventsFilters();
            awardFilters.TaxEventTypeCode = "NV";
            awardFilters.IsUnsuspended = IsUnsuspended;
            awardFilters.GrantNumber = PerfGrantNumber;
            awardFilters.VestDateStart = VestBeginDate;
            awardFilters.VestDateEnd = VestEndDate;
            awardFilters.GrantDateStart = GrantDateStart;
            awardFilters.GrantDateEnd = GrantDateEnd;
            return awardFilters;
        }
    }

    //TODO: Not decided whether we need this for now keeping it. later i will move it to a new file or delete it.
    public class BaseAwardFilters
    {
        public PerformanceAwardType? PerformanceModel { get; set; }
        public decimal? PerformanceFactor { get; set; }
        public List<AwardType> GrantTypes { get; set; }
        public DateTime VestBeginDate { get; set; }
        public DateTime VestEndDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string PerfGrantNumber { get; set; }
        public bool IsUnsuspended { get; set; }
        public DateTime? GrantDateStart { get; set; }
        public DateTime? GrantDateEnd { get; set; }

        public BaseAwardFilters()
        {
            GrantTypes = new List<AwardType>();
        }
    }
}
