using System;

namespace EM.BusinessLogic.Awards
{
    public interface IPerformanceProfitInterest : IPerformanceAward
    {
        DateTime? PiuPerformanceTrueUpProcessedDate { get; set; }
    }
}
