using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public interface IPerformanceAward
    {
        /// <summary>
        /// If performance type is market based, expense cannot be reversed
        /// </summary>
        PerformanceAwardType PerformanceAwardType { get; set; } // banking vs multiplier
        PerformanceTreatmentType PerformanceTreatmentType { get; set; } // market vs performance (performance treatment)
        int PerformanceScheduleId { get; set; }
        string PerformanceSchedule { get; set; }
        decimal? MinimumPerformanceFactor { get; set; }
        decimal? MaximumPerformanceFactor { get; set; }
        decimal MinimumPerformanceFactorForCreationOfPerformanceSchedule { get; set; }
        decimal MaximumPerformanceFactorForCreationOfPerformanceSchedule { get; set; }
        
        decimal TargetSharesGranted { get; set; } // used for pool planning (see how this is calculated, does it include grant shares?)
        decimal SharesScheduledToVest { get; } // needs research vs shares targeted
        decimal SharesCancelledDueToPerformance { get; }
        //decimal IncrementalShares { get; set; } // should this be target shares? or maybe DEUs?
        decimal IncrementalShares { get; } // should this be target shares? or maybe DEUs?
        decimal SharesWithheldForTaxes { get; set; }
        decimal ActualSharesEarned { get; }
        decimal NetSharesIssued { get; }
        bool IsHybridModel { get; set; }
        List<PerformanceCycleSegment> PerformanceCycleSegments { get; set; }
    }
}
