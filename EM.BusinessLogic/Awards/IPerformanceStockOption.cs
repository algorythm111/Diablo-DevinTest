using System;

namespace EM.BusinessLogic.Awards
{
    public interface IPerformanceStockOption : IStockOption, IPerformanceAward
    {
        decimal ExercisableSharesVested { get; set; } 

        //these properties are only for pnq and is used only for pnq vesting tab under administration -> transaction -> pnq vesting events
        DateTime? VestDate { get; set; }
        decimal? PerformanceCancelledShares { get; set; }
        decimal? PerformanceIncrementalShares { get; set; }
    }
}
